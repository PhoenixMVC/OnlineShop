using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Phoenix.Common.Utilities;
using Phoenix.Data.Repositories;
using Phoenix.Entities;
using Phoenix.OnlineShop.Services;
using Phoenix.Services.ZarinPalService;
using Phoenix.ViewModels.WebSite.Address;
using System.Linq.Dynamic.Core;
using System.Security.Claims;
using System.Text;
using System.Text.Json;

namespace Phoenix.OnlineShop.Controllers
{
    public class ShopPaymentController : Controller
    {
        private readonly IRepository<User> _userRepository;
        private readonly IRepository<Order> _orderRepository;
        private readonly IRepository<Shipping> _shippingRepository;
        private readonly IRepository<ShopPayment> _shopPaymentRepository;
        private readonly ICartService _cartService;
        private readonly IPaymentGateway _paymentGateway;

        public ShopPaymentController(IRepository<User> userRepository,
                                 IRepository<UserAddress> userAddressRepository,
                                 IRepository<Order> orderRepository,
                                 IRepository<Shipping> shippingRepository,
                                 IRepository<ShopPayment> shopPaymentRepository,
                                 ICartService cartService, IPaymentGateway paymentGateway)
        {
            _userRepository = userRepository;
            _paymentGateway = paymentGateway;
            _shippingRepository = shippingRepository;
            _orderRepository = orderRepository;
            _shopPaymentRepository = shopPaymentRepository;
            _cartService = cartService;
        }

        public async Task<IActionResult> PayRequest()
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

            int? addressId = cartData.UserAddressId;
            if (addressId <= 0)
            {
                return RedirectToAction("ChooseAddress", "Address");

            }

            var addr = userInfo.UserAddresses.FirstOrDefault(u => u.Id == addressId);
            if (addr == null)
            {
                TempData["Style"] = "alert alert-warning text-center";
                TempData["Message"] = "آدرس انتخاب‌شده معتبر نیست";
                return RedirectToAction("ChooseAddress", "Address");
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

            var shopPayment = new ShopPayment()
            {
                Amount = model.TotalAmountWithOff,
                OrderId = cart.Id,
                RequestDate = DateTimeOffset.Now,
                StatusCode = -1050,
                PayDate = null,
                RequestId = null,
                TransactionId = null,
                Completed = false
            };

            _shopPaymentRepository.Add(shopPayment);

            var callbackUrl = Url.Action("PayResult", "ShopPayment", null, Request.Scheme);
            var description ="پرداخت با شماره سفارش" + cart.Code ;
            var amount =Convert.ToInt32(model.TotalAmountWithOff * 10);
            var result = await _paymentGateway.RequestPaymentAsync(amount, description, callbackUrl,model.Mobile,"");

            shopPayment.RequestId = result.Authority;
            _shopPaymentRepository.Update(shopPayment);

            if (result.IsSuccess)
                return Redirect(result.RedirectUrl);

            return Content("❌ خطا در شروع پرداخت: " + result.ErrorMessage);

        }

        public async Task<IActionResult> PayResult(string authority, string status)
        {
            // اگر کاربر پرداخت را لغو کرده باشد یا چیزی اشتباه باشد
            if (string.IsNullOrWhiteSpace(authority) || status != "OK")
            {
                ViewBag.Message = "❌ پرداخت توسط کاربر لغو شد یا اطلاعات ناقص بود.";
                return View();
            }

            // مبلغ را از دیتابیس یا سشن بخوان، فعلاً به صورت نمونه 100000 گذاشتیم
            int amount = 110300000;

            var verificationResult = await _paymentGateway.VerifyPaymentAsync(authority, amount);

            if (verificationResult.IsSuccess)
            {
                ViewBag.Message = $"✅ پرداخت با موفقیت انجام شد. کد پیگیری: {verificationResult.RefId}";
                // اینجا می‌تونی سفارش را در دیتابیس ثبت نهایی کنی
            }
            else
            {
                ViewBag.Message = $"❌ خطا در تایید پرداخت: {verificationResult.ErrorMessage}";
            }

            return View();
        }

    }
}