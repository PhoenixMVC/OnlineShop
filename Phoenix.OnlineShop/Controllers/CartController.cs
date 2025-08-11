using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using Phoenix.Common.Utilities;
using Phoenix.Data.Repositories;
using Phoenix.Entities;
using Phoenix.OnlineShop.Services;
using Phoenix.ViewModels.WebSite.Cart;
using System.Data;
using System.Security.Claims;

namespace Phoenix.OnlineShop.Controllers
{
    [AllowAnonymous]
    public class CartController : Controller
    {
        private readonly IRepository<Product> _productRepository;
        private readonly IRepository<PriceDiscount> _priceDiscountRepository;
        private readonly IRepository<Order> _orderRepository;
        private readonly IRepository<OrderItem> _orderItemRepository;
        private readonly IRepository<Price> _priceRepository;
        private readonly ICartService _cartService;
        public CartController(IRepository<Product> productRepository,
                              IRepository<PriceDiscount> priceDiscountRepository,
                              IRepository<Order> orderRepository,
                              IRepository<OrderItem> orderItemRepository,
                              IRepository<Price> priceRepository,
                              ICartService cartService)
        {
            _productRepository = productRepository;
            _priceDiscountRepository = priceDiscountRepository;
            _orderRepository = orderRepository;
            _orderItemRepository = orderItemRepository;
            _priceRepository = priceRepository;
            _cartService = cartService;
        }

        public IActionResult Index()
        {
            var userId = HttpContext.User.FindFirstValue(ClaimTypes.NameIdentifier);
            var claimGuid = Request.Cookies["WallMartCart"];
            var model = _cartService.GetCart(userId, claimGuid, true);
            return View(model);
        }
  
        [HttpPost]
        public IActionResult AddCount(long cartItemId)
        {
            if (cartItemId <= 0)
                return BadRequest();

            var userId = HttpContext.User.FindFirstValue(ClaimTypes.NameIdentifier);
            string claimGuid = Request.Cookies["WallMartCart"];

            OrderItem shoppingItem = null;

            if (string.IsNullOrEmpty(userId))
            {
                if (string.IsNullOrEmpty(claimGuid))
                    return NotFound();

                Guid guid = Guid.Parse(claimGuid);

                shoppingItem = _orderItemRepository.Table
                    .Include(o => o.Product)
                    .Include(o => o.Order)
                    .FirstOrDefault(o => o.Id == cartItemId &&
                                         o.Order.ClaimGuid == guid &&
                                         !o.IsDeleted &&
                                         !o.Order.IsCompleted);
            }
            else
            {
                int parsedUserId = Convert.ToInt32(userId);

                shoppingItem = _orderItemRepository.Table
                    .Include(o => o.Product)
                    .Include(o => o.Order)
                    .FirstOrDefault(o => o.Id == cartItemId &&
                                         o.Order.UserId == parsedUserId &&
                                         !o.IsDeleted &&
                                         !o.Order.IsCompleted);
            }

            if (shoppingItem == null)
                return NotFound();

            var hasInventory = _priceRepository.TableNoTracking.Any(p =>
                p.ProductId == shoppingItem.ProductId &&
                p.OptionValueId == shoppingItem.OptionValueId &&
                !p.IsDeleted &&
                p.InitialInventory > shoppingItem.Count);

            if (!hasInventory)
            {
                Response.StatusCode = 400;
                return Json(new { message = "موجودی کالا کافی نیست" });
            }

            shoppingItem.Count++;
            _orderItemRepository.Update(shoppingItem);

            // 🔁 جایگزینی با متد سرویس GetCart
            var updatedCart = _cartService.GetCart(userId, claimGuid, true);

            return PartialView("_CartPartial", updatedCart);
        }

        [HttpPost]
        public IActionResult MinusCount(long cartItemId)
        {
            if (cartItemId <= 0)
                return BadRequest();

            var userId = HttpContext.User.FindFirstValue(ClaimTypes.NameIdentifier);
            string claimGuid = Request.Cookies["WallMartCart"];

            OrderItem shoppingItem = null;

            if (string.IsNullOrEmpty(userId))
            {
                if (string.IsNullOrEmpty(claimGuid))
                    return NotFound();

                Guid guid = Guid.Parse(claimGuid);

                shoppingItem = _orderItemRepository.Table
                    .Include(o => o.Product)
                    .Include(o => o.Order)
                    .FirstOrDefault(o => o.Id == cartItemId &&
                                         o.Order.ClaimGuid == guid &&
                                         !o.IsDeleted &&
                                         !o.Order.IsCompleted);
            }
            else
            {
                int parsedUserId = Convert.ToInt32(userId);

                shoppingItem = _orderItemRepository.Table
                    .Include(o => o.Product)
                    .Include(o => o.Order)
                    .FirstOrDefault(o => o.Id == cartItemId &&
                                         o.Order.UserId == parsedUserId &&
                                         !o.IsDeleted &&
                                         !o.Order.IsCompleted);
            }

            if (shoppingItem == null)
                return NotFound();

            if (shoppingItem.Count <= 1)
            {
                Response.StatusCode = 400;
                return Json(new { message = "حداقل تعداد کالا ۱ است" });
            }

            shoppingItem.Count--;
            _orderItemRepository.Update(shoppingItem);

            // استفاده از CartService برای ساخت مدل
            var updatedCart = _cartService.GetCart(userId, claimGuid, true);

            return PartialView("_CartPartial", updatedCart);
        }

        [HttpPost]
        public IActionResult Remove(long cartItemId)
        {
            if (cartItemId <= 0)
                return BadRequest();

            var userId = HttpContext.User.FindFirstValue(ClaimTypes.NameIdentifier);
            string claimGuid = Request.Cookies["WallMartCart"];

            OrderItem item = null;

            if (string.IsNullOrEmpty(userId))
            {
                if (string.IsNullOrEmpty(claimGuid))
                    return NotFound();

                Guid guid = Guid.Parse(claimGuid);

                item = _orderItemRepository.Table
                    .FirstOrDefault(o => o.Id == cartItemId &&
                                         o.Order.ClaimGuid == guid &&
                                         !o.IsDeleted &&
                                         !o.Order.IsCompleted);
            }
            else
            {
                int parsedUserId = Convert.ToInt32(userId);

                item = _orderItemRepository.Table
                    .FirstOrDefault(o => o.Id == cartItemId &&
                                         o.Order.UserId == parsedUserId &&
                                         !o.IsDeleted &&
                                         !o.Order.IsCompleted);
            }

            if (item == null)
                return NotFound();

            _orderItemRepository.Delete(item);

            var updatedCart = _cartService.GetCart(userId, claimGuid, true);
            return PartialView("_CartPartial", updatedCart);
        }



        #region اضافه کردن به کارت
        public async Task<IActionResult> AddToCart([FromBody] AddToCart model)
        {
            var userId = HttpContext.User.FindFirstValue(ClaimTypes.NameIdentifier);
            var claimGuid = GetClaimGuid();

            var product = GetProductWithPrice(model.ProductId, model.PriceOptionValueId);
            if (product == null)
                return NotFound("محصول یا قیمت یافت نشد");

            var selectedPrice = product.Prices.First(p => p.OptionValueId == model.PriceOptionValueId);

            var order = userId != null
                ? GetOrCreateUserOrder(int.Parse(userId), claimGuid)
                : GetOrCreateGuestOrder(claimGuid);

            if (order == null)
                return BadRequest("خطا در ایجاد سبد خرید");

            if (ExceedsItemLimit(order.Id))
                return BadRequest("حداکثر ۵۰ کالا قابل افزودن است");

            AddOrUpdateOrderItem(order.Id, product, selectedPrice);

            return Ok(new { id = 1, text = "محصول با موفقیت به سبد خرید افزوده شد" });
        }

        private Product GetProductWithPrice(int productId, int optionValueId)
        {
            var product = _productRepository.Table
                .Include(p => p.Prices)
                    .ThenInclude(pr => pr.OptionValue)
                        .ThenInclude(ov => ov.Option)
                .FirstOrDefault(p => p.Id == productId && !p.IsDeleted);

            if (product == null)
                return null;

            var hasValidPrice = product.Prices.Any(p => p.OptionValueId == optionValueId && !p.IsDeleted && p.InitialInventory > 0);
            return hasValidPrice ? product : null;
        }

        private Order GetOrCreateUserOrder(int userId, Guid claimGuid)
        {
            var cart = _orderRepository.Table.FirstOrDefault(o => o.UserId == userId && !o.IsCompleted && !o.IsDeleted);
            if (cart != null)
                return cart;

            var guestOrder = _orderRepository.Table.FirstOrDefault(o => o.ClaimGuid == claimGuid);
            if (guestOrder != null)
            {
                guestOrder.UserId = userId;
                _orderRepository.Update(guestOrder);
                return guestOrder;
            }

            var newCart = CreateOrder(claimGuid, userId);
            _orderRepository.Add(newCart);
            return newCart;
        }

        private Order GetOrCreateGuestOrder(Guid claimGuid)
        {
            var cart = _orderRepository.Table.FirstOrDefault(o => o.ClaimGuid == claimGuid && !o.IsCompleted && !o.IsDeleted);
            if (cart != null)
                return cart;

            var newCart = CreateOrder(claimGuid);
            _orderRepository.Add(newCart);
            return newCart;
        }

        private Order CreateOrder(Guid claimGuid, int? userId = null)
        {
            var lastCode = _orderRepository.TableNoTracking.OrderByDescending(o => o.Id).FirstOrDefault()?.Code?.Substring(2);
            int nextCode = (int.TryParse(lastCode, out var parsed) ? parsed + 1 : 1);

            return new Order
            {
                ClaimGuid = claimGuid,
                UserId = userId,
                InsertDate = DateTime.Now,
                Code = "WM" + nextCode
            };
        }

        private bool ExceedsItemLimit(long orderId)
        {
            return _orderItemRepository.TableNoTracking.Count(i => i.OrderId == orderId) >= 50;
        }

        private void AddOrUpdateOrderItem(long orderId, Product product, Price price)
        {
            var now = DateTime.Now;
            var discountName = "";
            var discountPrice = 0;

            var discounts = _priceDiscountRepository.TableNoTracking
                                                    .Include(d => d.Discount)
                                                    .FirstOrDefault(pd => pd.PriceId == price.Id &&
                                                                          pd.Discount.StartDate <= now &&
                                                                          pd.Discount.EndDate >= now &&
                                                                          !pd.Discount.IsDeleted);
            if (discounts != null)
            {
                discountName = discounts.Discount.Title;
                var discountValue = discounts.Discount.Value;
                discountPrice = ((100 - discountValue) * price.SalesPrice) / 100;
            }

            var existingItem = _orderItemRepository.Table
                                                   .FirstOrDefault(i => i.OrderId == orderId &&
                                                                        i.ProductId == product.Id &&
                                                                        i.OptionValueId == price.OptionValueId);

            if (existingItem != null)
            {
                existingItem.Count += 1;
                existingItem.PriceProduct = price.SalesPrice;
                existingItem.PriceOption = price.OptionValue.Option.Name;
                existingItem.OptionValueName = price.OptionValue.Value;
                existingItem.DiscountName = discountName;
                existingItem.DiscountPrice = discountPrice;
                existingItem.InsertDate = now;

                _orderItemRepository.Update(existingItem);
            }
            else
            {
                var orderItem = new OrderItem
                {
                    OrderId = orderId,
                    ProductId = product.Id,
                    InsertDate = now,
                    OptionValueId = price.OptionValueId,
                    PriceProduct = price.SalesPrice,
                    PriceOption = price.OptionValue.Option.Name,
                    OptionValueName = price.OptionValue.Value,
                    OrderItemSituationId = 1,
                    IsDeleted = false,
                    DiscountName = discountName,
                    DiscountPrice = discountPrice,
                    Count = 1
                };

                _orderItemRepository.Add(orderItem);
            }
        }

        private Guid GetClaimGuid()
        {
            string cookieName = "WallMartCart";

            if (Request.Cookies.TryGetValue(cookieName, out string cookieValue) && Guid.TryParse(cookieValue, out Guid existingGuid))
            {
                return existingGuid;
            }

            // اگر کوکی نبود، گاید جدید بساز و در کوکی ذخیره کن
            Guid newGuid = Guid.NewGuid();

            // تنظیم کوکی در پاسخ
            Response.Cookies.Append(cookieName, newGuid.ToString(), new CookieOptions
            {
                //  HttpOnly = true,
                Expires = DateTimeOffset.UtcNow.AddYears(1),
                // IsEssential = true, // برای حفظ سبد خرید
                // Secure = true, // بسته به اینکه SSL فعال هست یا نه
                // SameSite = SameSiteMode.Lax
            });

            return newGuid;
        }

        #endregion

    }
}