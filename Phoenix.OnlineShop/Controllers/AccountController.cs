using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Phoenix.Common.Utilities;
using Phoenix.Data.Repositories;
using Phoenix.Entities;
using Phoenix.OnlineShop.Services;
using Phoenix.ViewModels.WebSite.Account;
using System.Text.RegularExpressions;

namespace Phoenix.OnlineShop.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<User> _userManager;
        private readonly RoleManager<Role> _roleManager;
        private readonly SignInManager<User> _signInManager;
        private readonly IMessageService _smsSender;
        private readonly IRepository<Order> _orderRepository;
        private readonly IRepository<User> _userRepository;
        private readonly IRepository<LoginHistory> _loginHistoryRepository;
        private readonly IVerificationService _verificationService;
        private readonly IWebHostEnvironment _hostingEnvironment;
        public AccountController(UserManager<User> userManager, RoleManager<Role> roleManager,
                                 IMessageService smsSender, SignInManager<User> signInManager,
                                 IWebHostEnvironment hostingEnvironment, IRepository<Order> orderRepository,
                                 IRepository<User> userRepository,
                                 IRepository<LoginHistory> loginHistoryRepository,
                                 IVerificationService verificationService)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _smsSender = smsSender;
            _signInManager = signInManager;
            _hostingEnvironment = hostingEnvironment;
            _orderRepository = orderRepository;
            _userRepository = userRepository;
            _loginHistoryRepository = loginHistoryRepository;
            _verificationService = verificationService;
        }

        #region Login
        [HttpGet]
        [AllowAnonymous]
        public IActionResult Login(string returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;
            return View();
        }

        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> Login(Login model, string returnUrl = null)
        {
            model.Mobile = model.Mobile;
            
            if (!ModelState.IsValid)
                return View(model);

            Response.Cookies.Delete("CounterTime");

            var user = await _userManager.FindByNameAsync(model.Mobile);

            if (user == null)
                return await HandleNewUser(model.Mobile, returnUrl);

            return await HandleExistingUser(user, returnUrl, model);
        }

        private async Task<IActionResult> HandleNewUser(string mobile, string returnUrl)
        {
            var newUser = new User
            {
                PhoneNumber = mobile,
                CreateDate = DateTime.Now,
                UserName = mobile,
                VerifyCodeTime = DateTime.Now,
                ForgetPasswordCodeTime = DateTime.Now,
                CounterCode = 1,
                IsActive = true,
                Token = Guid.NewGuid()
            };

            var result = await _userManager.CreateAsync(newUser);
            if (!result.Succeeded)
                return NotFound();

            await _userManager.AddToRoleAsync(newUser, "USER");

            await AttachCartToUserAsync(newUser.Id);

            await _smsSender.SendLookupAsync("verifyregister", newUser.PhoneNumber, "عضویت");

            return RedirectToAction("Verify", new { token = newUser.Token, url = returnUrl });
        }

        private async Task AttachCartToUserAsync(int userId)
        {
            var guid = Request.Cookies["OnlineShopCart"];
            if (guid == null || !Guid.TryParse(guid, out var claimGuid))
                return;

            var cart = await _orderRepository.TableNoTracking
                                             .FirstOrDefaultAsync(c => c.ClaimGuid == claimGuid && !c.IsCompleted);

            if (cart == null) return;

            cart.UserId = userId;
            _orderRepository.Update(cart);
        }

        private async Task<IActionResult> HandleExistingUser(User user, string returnUrl, Login model)
        {
            await _signInManager.SignOutAsync();

            if (!user.IsActive)
            {
                ModelState.AddModelError(string.Empty, "اکانت شما غیرفعال شده‌است.");
                return View(model);
            }

            user.Token = Guid.NewGuid();
            _userRepository.Update(user);

            if (_verificationService.IsWithinTimeLimit(user.VerifyCodeTime, user.ForgetPasswordCodeTime))
            {
                user.CounterCode = 1;
                _userRepository.Update(user);
            }

            if (!await _userManager.IsPhoneNumberConfirmedAsync(user) || user.PasswordHash == null)
            {
                if (user.CounterCode <= 5)
                {
                    user.VerifyCodeTime = DateTime.Now;
                    _userRepository.Update(user);
                    return RedirectToAction("Verify", new { token = user.Token, url = returnUrl });
                }

                else
                {
                    TempData.SetError("درخواست کد از طرف شما بیشتر از حد مجاز بوده.لطفا سی دقیقه دیگر تلاش نمایید");
                    return RedirectToAction("Login");
                }

            }
            else if (await _userManager.IsPhoneNumberConfirmedAsync(user) && user.PasswordHash != null)
            {
                return RedirectToAction("LoginConfirm", new { token = user.Token, url = returnUrl });
            }
            else
            {
                return NotFound();
            }
        }

        #endregion

        #region Verify
        [HttpGet]
        [AllowAnonymous]
        public async Task<ActionResult> Verify(Guid token, string? url)
        {
            if (token == Guid.Empty)
            {
                return NotFound();
            }

            var user = await _userRepository.TableNoTracking.FirstOrDefaultAsync(u => u.Token == token);
            if (user == null)
            {
                return NotFound();
            }

            if (!_verificationService.IsValidVerifyCodeTime(user.VerifyCodeTime, 3))
                return RedirectToAction("Login");

            var model = new Verify()
            {
                Token = token,
                Url = url
            };

            if (Request.Cookies["CounterTime"] != null)
                return View(model);

            user.CounterCode++;
            _userRepository.Update(user);

            if (user.CounterCode > 5)
            {
                TempData.SetError("درخواست کد از طرف شما بیشتر از حد مجاز بوده. لطفاً سی دقیقه دیگر تلاش نمایید");
                return RedirectToAction("Login");
            }

           var code = await _userManager.GenerateChangePhoneNumberTokenAsync(user, user.UserName);
            await _smsSender.SendLookupAsync("verify", user.PhoneNumber, code);

            Response.Cookies.Append("CounterTime",
                                    DateTime.Now.AddMinutes(3).ToString("dd-MM-yyyy h:mm:ss tt"),
                                    new CookieOptions
                                    {
                                        Expires = DateTime.Now.AddMinutes(3)
                                    });

            return View(model);
        }

        [HttpPost]
        [AllowAnonymous]
        public async Task<ActionResult> Verify(Verify model)
        {
            model.Code = model.Code.PersianToEnglish();

            if (!ModelState.IsValid)
                return View(model);

            var user = await _userManager.Users.FirstOrDefaultAsync(u => u.Token == model.Token);
            if (user == null)
            {
                return View(model);
            }

            if (!_verificationService.IsValidVerifyCodeTime(user.VerifyCodeTime, 3))
            {
                TempData.SetError("مدت زمان شما به اتمام رسیده است . لطفا از کد دیگری استفاده کنید");
               // ModelState.AddModelError(string.Empty, "مدت زمان شما به اتمام رسیده است . لطفا از کد دیگری استفاده کنید");
                model.Code = "";
                return View(model);
            }

            var result = await _userManager.ChangePhoneNumberAsync(user, user.PhoneNumber, model.Code);

            if (result.Succeeded)
            {
                LogLoginAttempt(user.Id, true);

                await _signInManager.SignInAsync(user, true, null);

                if (!string.IsNullOrEmpty(model.Url) && Url.IsLocalUrl(model.Url))
                {
                    return user.PhoneNumberConfirmed ? Redirect(model.Url)
                                                     : RedirectToAction(nameof(ProfileController.UserInformation), "Profile");
                }
                return RedirectToAction(nameof(HomeController.Index), "Home");
            }
            else
            {
                LogLoginAttempt(user.Id, false);

                TempData.SetError("کد وارد شده معتبر نیست");

                model.Code = "";
                return View(model);
            }

        }

        [AllowAnonymous]
        public async Task<ActionResult> ResendCode(Guid token, string url)
        {

            if (token.ToString() == null)
            {
                return NotFound();
            }

            var user = await _userRepository.TableNoTracking.FirstOrDefaultAsync(u => u.Token == token);
            if (user == null)
            {
                return NotFound();
            }

            if (user.CounterCode <= 5 && !_verificationService.IsValidVerifyCodeTime(user.VerifyCodeTime, 3))
            {
                user.VerifyCodeTime = DateTime.Now;
                _userRepository.Update(user);

                Response.Cookies.Delete("CounterTime");

            }

            return RedirectToAction("Verify", new { token = token, url = url });

        }
    
        private void LogLoginAttempt(int userId,bool succeeded)
        {
            var loginHistory = new LoginHistory
            {
                IP = HttpContext.Connection.RemoteIpAddress?.ToString(),
                LoginDate = DateTime.Now,
                UserId = userId,
                Successed = succeeded
            };
            _loginHistoryRepository.Add(loginHistory);
        }
        #endregion

        #region LoginConfirm
        [HttpGet]
        [AllowAnonymous]
        public async Task<ActionResult> LoginConfirm(Guid token, string url)
        {
            if (token.ToString() == null)
            {
                return NotFound();
            }

            var user = await _userRepository.TableNoTracking.FirstOrDefaultAsync(u => u.Token == token);
            if (user == null)
            {
                return NotFound();
            }

            var model = new LoginConfirm
            {
                Token = token,
                Url = url
            };
            return View(model);
        }


        [HttpPost]
        [AllowAnonymous]
        public async Task<ActionResult> LoginConfirm(LoginConfirm model)
        {
            if (ModelState.IsValid)
            {
                var user = await _userRepository.TableNoTracking.FirstOrDefaultAsync(u => u.Token == model.Token);
                if (user == null)
                {
                    return NotFound();
                }

                await _signInManager.SignOutAsync();

                LoginHistory loginHistory = new LoginHistory()
                {
                    IP = HttpContext.Connection.RemoteIpAddress.MapToIPv4().ToString(),
                    LoginDate = DateTime.Now,
                    UserId = user.Id,
                    Successed = false
                };
                _loginHistoryRepository.Add(loginHistory);

                if (!user.IsActive)
                {
                    ModelState.AddModelError(string.Empty, "اکانت شما غیرفعال شده‌است.");
                    return View(model);
                }

                if (user.IsSetPassword == false || user.PasswordHash == "")
                {
                    return NotFound();
                }

                if (!await _userManager.IsPhoneNumberConfirmedAsync(user))
                {
                    return NotFound();
                }

                if (user.PasswordHash == null || user.IsSetPassword == false)
                {
                    return NotFound();
                }
                var result = await _signInManager.PasswordSignInAsync(user, model.Password, true, true);
                if (result.Succeeded)
                {
                    loginHistory.Successed = true;
                    _loginHistoryRepository.Update(loginHistory);

                    //var guid = Request.Cookies["ShoppingCart"];
                    //if (guid != null)
                    //{
                    //    Guid claimGuid = Guid.Parse(guid);
                    //    await _userManager.AddClaimAsync(user, new Claim("ShoppingCart", guid));
                    //    var cart = await _context.DbSet<ShoppingCart>()
                    //                            .Where(c => c.ClaimGuid == claimGuid)
                    //                            .FirstOrDefaultAsync();
                    //    if (cart != null)
                    //    {
                    //        cart.UserId = user.Id;
                    //        _context.Update(cart);
                    //        _context.SaveChanges();
                    //    }

                    //}

                    //  _logger.LogInformation(1, $"{user.UserName} logged in.");
                    if (!string.IsNullOrEmpty(model.Url) && Url.IsLocalUrl(model.Url))
                    {
                        return Redirect(model.Url);
                    }
                    else
                    {
                        //log
                        return Redirect("/");
                    }


                    return RedirectToAction(nameof(HomeController.Index), "Home");

                }


                if (result.IsNotAllowed)
                {
                    ModelState.AddModelError(string.Empty, "عدم دسترسی ورود.");
                    return View(model);
                }

                ModelState.AddModelError(string.Empty, "نام کاربری و یا کلمه‌ی عبور وارد شده معتبر نیستند.");
                return View(model);
            }
            return View(model);
        }

        #endregion

        #region LogOff
        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> LogOff()
        {
            var user = User.Identity.IsAuthenticated ? await _userManager.FindByNameAsync(User.Identity.Name) : null;
            await _signInManager.SignOutAsync();
            if (user != null)
            {
                await _userManager.UpdateSecurityStampAsync(user);
            }

            return RedirectToAction(nameof(HomeController.Index), "Home");
        }

        #endregion

        #region Forgot
        [AllowAnonymous]
        public IActionResult Forgot()
        {
            return View();
        }


        [HttpPost]
        [AllowAnonymous]
        public IActionResult Forgot(Forgot model)
        {
            if (ModelState.IsValid)
            {
                var user = _userManager.FindByNameAsync(model.Mobile.PersianToEnglish()).Result;
                if (user == null)
                {
                    ModelState.AddModelError(string.Empty, "لطفا از شماره همراه معتبری استفاده نمایید");
                
                    return View(model);
                }

                if (user.PasswordHash == null || user.IsSetPassword == false)
                {
                    return NotFound();
                }

                if (!user.IsActive)
                {
                    ModelState.AddModelError(string.Empty, "اکانت شما غیرفعال شده‌است.");
                    return View(model);
                }

                if (user.PhoneNumberConfirmed == true)
                {
                    if (DateTime.Now.AddMinutes(30) > user.VerifyCodeTime)
                    {
                        user.CounterCode = 1;
                        _userRepository.Update(user);

                    }

                    if (user.CounterCode <= 5)
                    {
                        user.VerifyCodeTime = DateTime.Now;
                        user.Token = Guid.NewGuid();
                        _userRepository.Update(user);


                        return RedirectToAction(nameof(VerifyForgot), new { token = user.Token });
                    }

                    else
                    {
                        TempData.SetError("درخواست کد از طرف شما بیشتر از حد مجاز بوده.لطفا سی دقیقه دیگر تلاش نمایید");
                        return RedirectToAction("Login");
                    }

                }

                else
                {
                    return NotFound();
                }

            }
            return View(model);
        }


        [AllowAnonymous]
        public async Task<ActionResult> VerifyForgot(Guid token)
        {
            if (token == null)
            {
                TempData.SetError("خطایی رخ داده است مجدد تلاش نمایید");
                return RedirectToAction("Login");
            }

            var user = await _userRepository.TableNoTracking.FirstOrDefaultAsync(u => u.Token == token);

            if (user == null)
            {
                TempData.SetError("خطایی رخ داده است مجدد تلاش نمایید");
                return RedirectToAction("Login");
            }


            if (user.PhoneNumberConfirmed != true)
            {
                TempData.SetError("خطایی رخ داده است مجدد تلاش نمایید");
                return RedirectToAction("Login");
            }


            var model = new VerifyForgot()
            {
                Token = user.Token,
            };

            if (_verificationService.IsValidVerifyCodeTime(user.VerifyCodeTime, 3))
            {
                if (Request.Cookies["CounterForgetTime"] == null)
                {
                    user.CounterCode++;
                    _userRepository.Update(user);

                    if (user.CounterCode <= 5)
                    {

                        var code = await _userManager.GenerateChangePhoneNumberTokenAsync(user, user.UserName);

                        var t = await _smsSender.SendLookupAsync("verify", user.PhoneNumber.PersianToEnglish(), code);


                        Response.Cookies.Append("CounterForgetTime", DateTime.Now.AddMinutes(3).ToString("dd-MM-yyyy h:mm:ss tt")
                                      , new CookieOptions()
                                      {
                                          Expires = DateTime.Now.AddMinutes(3)
                                      }
                                      );

                    }
                    else
                    {
                        TempData.SetError("درخواست کد از طرف شما بیشتر از حد مجاز بوده.لطفا سی دقیقه دیگر تلاش نمایید");
                        return RedirectToAction("Login");
                    }

                }

            }
            else
            {
                return RedirectToAction("Login");
            }
            return View(model);
        }


        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> VerifyForgot(VerifyForgot model)
        {
            if (ModelState.IsValid)
            {
                var user = await _userRepository.TableNoTracking.FirstOrDefaultAsync(u => u.Token == model.Token);


                if (user == null)
                {
                    ModelState.AddModelError(string.Empty, "لطفا از شماره همراه معتبری استفاده نمایید");

                    return View(model);
                }

                if (user.PasswordHash == null || user.IsSetPassword == false)
                {
                    return NotFound();
                }

                if (!user.IsActive)
                {
                    ModelState.AddModelError(string.Empty, "اکانت شما غیرفعال شده‌است.");

                    return View(model);
                }

                if (user.PhoneNumberConfirmed == true)
                {
                    if (_verificationService.IsValidVerifyCodeTime(user.VerifyCodeTime, 3))
                    {
                        user.CounterCode = 1;
                        _userRepository.Update(user);

                    }

                    if (user.CounterCode <= 5)
                    {
                        user.VerifyCodeTime = DateTime.Now;
                        user.Token = Guid.NewGuid();
                        _userRepository.Update(user);
                        var result = await _userManager.ChangePhoneNumberAsync(user, user.PhoneNumber, model.Code);
                        if (result.Succeeded)
                        {
                            Random _random = new Random();
                            var randomCode = _random.Next(100000, 999999).ToString();

                            var t = await _smsSender.SendLookupAsync("passwordSend", user.PhoneNumber.PersianToEnglish(), randomCode);

                            await _userManager.RemovePasswordAsync(user);
                            var result2 = await _userManager.AddPasswordAsync(user, randomCode);
                            if (result2.Succeeded)
                            {
                                Response.Cookies.Append("CounterForgetTime", DateTime.Now.AddMinutes(3).ToString("dd-MM-yyyy h:mm:ss tt")
                                            , new CookieOptions()
                                            {
                                                Expires = DateTime.Now.AddMinutes(3)
                                            }
                                            );

                                return RedirectToAction(nameof(AccountController.LoginConfirm), new { token = user.Token });
                            }
                            else
                            {
                                return NotFound();
                            }

                        }
                    }

                    else
                    {
                        TempData.SetError("درخواست کد از طرف شما بیشتر از حد مجاز بوده.لطفا سی دقیقه دیگر تلاش نمایید");
                        return RedirectToAction("Login");
                    }

                }

                else
                {
                    return NotFound();
                }


            }
            return View(model);
        }

        #endregion

        [AllowAnonymous]
        [ValidateAntiForgeryToken, HttpPost]
        [ResponseCache(Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult IsValidMobile(string mobile)
        {
            Regex _matchIranianMobileNumber1 = new Regex(@"^(((98)|(\+98)|(0098)|0)(9){1}[0-9]{9})+$", options: RegexOptions.Compiled | RegexOptions.IgnoreCase, matchTimeout: TimeSpan.FromMinutes(1));
            Regex _matchIranianMobileNumber2 = new Regex(@"^(9){1}[0-9]{9}$", options: RegexOptions.Compiled | RegexOptions.IgnoreCase, matchTimeout: TimeSpan.FromMinutes(1));

            if (string.IsNullOrWhiteSpace(mobile))
            {
                return Json(data: "شماره همراه را بدرستی وارد نمایید");
            }

            mobile = mobile.PersianToEnglish();

            if (_matchIranianMobileNumber1.IsMatch(mobile) || _matchIranianMobileNumber2.IsMatch(mobile))
            {
                return Json(true);
            }
            else
            {
                return Json(data: "شماره همراه را بدرستی وارد نمایید");
            }
        }
    }

}