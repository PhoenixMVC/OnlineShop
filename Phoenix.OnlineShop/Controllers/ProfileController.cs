using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Phoenix.Common.Utilities;
using Phoenix.Data.Repositories;
using Phoenix.Entities;
using Phoenix.ViewModels.WebSite.Address;
using Phoenix.ViewModels.WebSite.Profile;
using System.Linq.Dynamic.Core;
using System.Security.Claims;
using System.Text.RegularExpressions;

namespace Phoenix.OnlineShop.Controllers
{

    public class ProfileController : Controller
    {
        private readonly IRepository<Product> _productRepository;
        private readonly IRepository<Province> _provinceRepository;
        private readonly IRepository<User> _userRepository;
        private readonly IRepository<City> _cityRepository;
        private readonly IRepository<UserAddress> _userAddressRepository;
        private readonly UserManager<User> _userManager;
        public ProfileController(IRepository<Product> productRepository,
                                 IRepository<Province> provinceRepository,
                                 IRepository<User> userRepository,
                                 IRepository<City> cityRepository,
                                 IRepository<UserAddress> userAddressRepository,
                                 UserManager<User> userManager)
        {
            _productRepository = productRepository;
            _provinceRepository = provinceRepository;
            _userRepository = userRepository;
            _cityRepository = cityRepository;
            _userAddressRepository = userAddressRepository;
            _userManager = userManager;
        }

        #region اطلاعات کاربری
        [HttpGet]
        public async Task<IActionResult> UserInformation()
        {
            // بارگذاری استان‌ها
            ViewBag.ListOfProvince = await _provinceRepository.TableNoTracking
                                                        .Select(p => new { p.Id, p.Name }) // فقط اطلاعات مورد نیاز
                                                        .ToListAsync();

            // استخراج UserId از Claim
            var userIdClaim = HttpContext.User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(userIdClaim, out int userId))
            {
                return RedirectToAction("Login", "Account");
            }

            var user = await _userRepository.TableNoTracking
                                            .Where(u => u.Id == Convert.ToInt32(userIdClaim))
                                            .Select(x => new UserInformation()
                                            {
                                                FirstName = x.FirstName,
                                                CardNumber = x.CardNumber,
                                                LastName = x.LastName,
                                                PhoneNumber = x.PhoneNumber,
                                                ShebaNumber = x.ShebaNumber,
                                                Telephone = x.Telephone,
                                                CityId = x.CityId,
                                                ProvinceId = x.ProvinceId,

                                            })
                                            .FirstOrDefaultAsync();

            if (user == null)
                return RedirectToAction("Login", "Account");

            // گرفتن نام شهر فقط برای CityId کاربر
            var city = await _cityRepository.TableNoTracking
                                            .Where(c => c.Id == user.CityId)
                                            .Select(c => c.Name)
                                            .FirstOrDefaultAsync();

            user.CityName = city;
            return View(user);
        }

        [HttpPost]
        public async Task<IActionResult> UserInformation(UserInformation model, CancellationToken cancellationToken)
        {

            if (!ModelState.IsValid)
            {
                ViewBag.ListOfProvince = await _provinceRepository.TableNoTracking
                                                            .Select(p => new { p.Id, p.Name })
                                                            .ToListAsync();
                return View(model);
            }

            var UserId = HttpContext.User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (UserId == null)
            {
                return RedirectToAction("Login", "Account");
            }
            var user = await _userRepository.TableNoTracking
                                     .Where(u => u.Id == Convert.ToInt32(UserId))
                                     .FirstOrDefaultAsync();

            if (user == null)
                return RedirectToAction("Login", "Account");

            if (user.PhoneNumber != model.PhoneNumber || user.UserName != model.PhoneNumber)
            {
                return NotFound();
            }

            var cityid = _cityRepository.TableNoTracking.FirstOrDefault(c => c.Id == model.CityId);
            if (cityid != null)
            {
                user.CityId = model.CityId;
            }
            var provinceid = _provinceRepository.TableNoTracking.FirstOrDefault(c => c.Id == model.ProvinceId);
            if (provinceid != null)
            {
                user.ProvinceId = model.ProvinceId;

            }
            user.CardNumber = model.CardNumber;
            user.FirstName = model.FirstName;
            user.LastName = model.LastName;
            user.ShebaNumber = model.ShebaNumber;
            user.Telephone = model.Telephone;

            await _userRepository.UpdateAsync(user, cancellationToken);

            TempData.SetSuccess("اطلاعات شما بروزرسانی شد");

            return RedirectToAction("UserInformation", "Profile");
        }

        [ValidateAntiForgeryToken, HttpPost]
        [ResponseCache(Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult IsValidNationalCode(string nationalCode)
        {
            if (string.IsNullOrWhiteSpace(nationalCode))
            {
                return Json(data: "شماره ملی را بدرستی وارد نمایید");
            }

            nationalCode = nationalCode.PersianToEnglish();

            nationalCode = nationalCode.PadLeft(10, '0');

            const int nationalCodeLength = 10;
            if (nationalCode.Length != nationalCodeLength)
            {
                return Json(data: "شماره ملی را بدرستی وارد نمایید");
            }

            var j = nationalCodeLength;
            var sum = 0;
            for (var i = 0; i < nationalCode.Length - 1; i++)
            {
                sum += (int)char.GetNumericValue(nationalCode[i]) * j--;
            }

            var remainder = sum % 11;
            var controlNumber = (int)char.GetNumericValue(nationalCode[9]);
            if (remainder < 2 && controlNumber == remainder ||
                      remainder >= 2 && controlNumber == 11 - remainder)
            {
                return Json(true);
            }
            else
            {
                return Json(data: "شماره ملی را بدرستی وارد نمایید");
            }
        }

        [ValidateAntiForgeryToken, HttpPost]
        [ResponseCache(Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult IsValidShebaNumber(string ShebaNumber)
        {
            Regex _matchIranSheba = new Regex(@"IR[0-9]{24}", options: RegexOptions.Compiled | RegexOptions.IgnoreCase, matchTimeout: TimeSpan.FromMinutes(1));

            if (string.IsNullOrEmpty(ShebaNumber))
            {
                return Json(data: "شماره شبا را بدرستی وارد نمایید");
            }

            ShebaNumber = "IR" + ShebaNumber.PersianToEnglish();

            if (ShebaNumber.Length < 4 || ShebaNumber[0] == ' ' || ShebaNumber[1] == ' ' || ShebaNumber[2] == ' ' || ShebaNumber[3] == ' ')
            {
                return Json(data: "شماره شبا را بدرستی وارد نمایید");
            }

            if (ShebaNumber.Length != 26)
            {
                return Json(data: "شماره شبا را بدرستی وارد نمایید");
            }

            if (!_matchIranSheba.IsMatch(ShebaNumber))
            {
                return Json(data: "شماره شبا را بدرستی وارد نمایید");
            }

            var checksum = 0;
            var ibanLength = ShebaNumber.Length;
            for (int charIndex = 0; charIndex < ibanLength; charIndex++)
            {
                if (ShebaNumber[charIndex] == ' ')
                {
                    continue;
                }

                int value;
                var c = ShebaNumber[(charIndex + 4) % ibanLength];
                if ((c >= '0') && (c <= '9'))
                {
                    value = c - '0';
                }
                else if ((c >= 'A') && (c <= 'Z'))
                {
                    value = c - 'A';
                    checksum = (checksum * 10 + (value / 10 + 1)) % 97;
                    value %= 10;
                }
                else if ((c >= 'a') && (c <= 'z'))
                {
                    value = c - 'a';
                    checksum = (checksum * 10 + (value / 10 + 1)) % 97;
                    value %= 10;
                }
                else
                {
                    return Json(data: "شماره شبا را بدرستی وارد نمایید");
                }

                checksum = (checksum * 10 + value) % 97;
            }
            if (checksum == 1)
            {
                return Json(true);
            }
            else
            {
                return Json(data: "شماره شبا را بدرستی وارد نمایید");
            }
        }

        #endregion

        #region UserAddress
        public async Task<IActionResult> UserAddress()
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

        #region ویرایش رمز ورود
        public async Task<IActionResult> UserPassword()
        {

            var UserId = HttpContext.User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (UserId == null)
            {
                return RedirectToAction("Login", "Account");
            }

            return View();

        }

        [HttpPost]
        public async Task<IActionResult> UserPassword(UserPassword model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var userId = HttpContext.User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (userId == null)
            {
                return RedirectToAction("Login", "Account");
            }

            // بدون NoTracking بارگذاری شود
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
            {
                TempData.SetError("کاربر یافت نشد");
                return View(model);
            }

            // حذف رمز قبلی
            var removeResult = await _userManager.RemovePasswordAsync(user);
            if (!removeResult.Succeeded)
            {
                TempData.SetError("خطا در حذف کلمه عبور قبلی");
                return View(model);
            }

            // افزودن رمز جدید
            var result = await _userManager.AddPasswordAsync(user, model.Password);
            if (result.Succeeded)
            {
                user.IsSetPassword = true;
                await _userManager.UpdateAsync(user); // به جای _userRepository.Update

                TempData.SetSuccess("کلمه عبور شما با موفقیت تنظیم شد");
                return View();
            }
            else
            {
                TempData.SetError("فرمت کلمه عبور اشتباه است");
                return View(model);
            }
        }


        #endregion

    }

}