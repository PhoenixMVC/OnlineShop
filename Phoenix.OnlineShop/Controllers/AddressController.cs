using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Phoenix.Common.Utilities;
using Phoenix.Data.Repositories;
using Phoenix.Entities;
using Phoenix.OnlineShop.Services;
using Phoenix.ViewModels.WebSite.Address;
using Phoenix.ViewModels.WebSite.Cart;
using Phoenix.ViewModels.WebSite.Profile;
using System.Linq.Dynamic.Core;
using System.Security.Claims;
using System.Text.RegularExpressions;

namespace Phoenix.OnlineShop.Controllers
{
    public class AddressController : Controller
    {
        private readonly IRepository<Province> _provinceRepository;
        private readonly IRepository<User> _userRepository;
        private readonly IRepository<UserAddress> _userAddressRepository;
        private readonly IRepository<Order> _orderRepository;
        private readonly IRepository<Shipping> _shippingRepository;
        private readonly ICartService _cartService;
        public AddressController(IRepository<Province> provinceRepository,
                                 IRepository<User> userRepository,
                                 IRepository<UserAddress> userAddressRepository,
                                 IRepository<Order> orderRepository,
                                 IRepository<Shipping> shippingRepository,
                                 ICartService cartService)
        {
            _provinceRepository = provinceRepository;
            _userRepository = userRepository;
            _userAddressRepository = userAddressRepository;
            _shippingRepository = shippingRepository;
            _orderRepository = orderRepository;
            _cartService = cartService;
        }

        #region Address
        public async Task<IActionResult> ChooseAddress()
        {
            var userId = HttpContext.User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null) return RedirectToAction("Login", "Account");

            var model = await UserAddressHelper.GetUserAddressesAsync(_userAddressRepository, Convert.ToInt32(userId));
            return View(model);
        }

        public async Task<IActionResult> AddAddress()
        {
            ViewBag.ListOfProvince = await UserAddressHelper.GetProvincesAsync(_provinceRepository);
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> AddAddress(AddAddress model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.ListOfProvince = await UserAddressHelper.GetProvincesAsync(_provinceRepository);
                return View(model);
            }

            var userId = HttpContext.User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null)
                return RedirectToAction("Login", "Account");

            var address = model.ToEntity(Convert.ToInt32(userId));
            _userAddressRepository.Add(address);

            return RedirectToAction("UserAddress", "Profile");
        }

        #endregion

        public async Task<IActionResult> VerifyAddress(string id)
        {
            var userId = HttpContext.User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null)
            {
                TempData["Style"] = "alert alert-warning text-center";
                TempData["Message"] = "برای ادامه فرایند خرید لطفا وارد شوید";
                return RedirectToAction("Login", "Account");
            }

            int parsedUserId = Convert.ToInt32(userId);

            var userInfo = _userRepository.TableNoTracking
                .Include(u => u.UserAddresses)
                .ThenInclude(c => c.City)
                .ThenInclude(p => p.Province)
                .FirstOrDefault(u => u.Id == parsedUserId);

            if (userInfo == null || !userInfo.IsActive)
            {
                return RedirectToAction("Login", "Account");
            }

            if (!userInfo.PhoneNumberConfirmed)
            {
                TempData["Style"] = "alert alert-warning text-center";
                TempData["Message"] = "شماره همراه خود را تایید نکرده‌اید";
                return RedirectToAction("Login", "Account");
            }

            if (string.IsNullOrEmpty(userInfo.FirstName) ||
                string.IsNullOrEmpty(userInfo.LastName))
            {
                TempData["Style"] = "alert alert-warning text-center";
                TempData["Message"] = "لطفاً اطلاعات کاربری خود را تکمیل نمایید";
                return RedirectToAction("UserInformation", "Profile");
            }

            var cartData = _cartService.GetCart(userId, null, true);  // از سرویس سبد خرید
            var model = new VerifyAddress
            {
                ShoppingItems = cartData.ShoppingItems,
                ProductCount = cartData.ProductCount,
                TotalAmount = cartData.TotalAmount,
                TotalDiscount = cartData.TotalDiscount,
                TotalAmountWithOff = cartData.TotalAmountWithOff
            };

            int addressId = id.ToInt();
            if (addressId <= 0)
            {
                return RedirectToAction("ChooseAddress");
            }

            var addr = userInfo.UserAddresses.FirstOrDefault(u => u.Id == addressId);
            if (addr == null)
            {
                TempData["Style"] = "alert alert-warning text-center";
                TempData["Message"] = "آدرس انتخاب‌شده معتبر نیست";
                return RedirectToAction("ChooseAddress");
            }

            model.FullName = addr.FirstName + " " + addr.LastName;
            model.CountiuedAddress = $"{addr.City.Province.Name}, {addr.City.Name}, {addr.CountiuedAddress}";
            model.Mobile = addr.Mobile;

            var shipping = _shippingRepository.Table.FirstOrDefault(u => u.IsDeleted == false);
            model.ShippingAmount = model.TotalDiscount > shipping.MaxAmountForFreeShipping ? 0 : shipping.Amount;
            model.TotalAmountWithOff += model.ShippingAmount;

            // گرفتن سبد خرید برای ثبت آدرس انتخاب‌شده
            var cart = _orderRepository.Table.FirstOrDefault(o => o.UserId == parsedUserId && !o.IsCompleted);
            if (cart != null)
            {
                cart.UserAddressId = addressId;
                _orderRepository.Update(cart);
            }

            return View(model);
        }


    }

}