using Microsoft.EntityFrameworkCore;
using Phoenix.Data.Repositories;
using Phoenix.Entities;
using Phoenix.OnlineShop.Services;
using Phoenix.ViewModels.WebSite.Cart;


namespace Phoenix.Services.CartService
{
    public class CartService:ICartService
    {
        private readonly IRepository<Order> _orderRepository;
        private readonly IRepository<OrderItem> _orderItemRepository;

        public CartService(IRepository<Order> orderRepo, IRepository<OrderItem> orderItemRepo)
        {
            _orderRepository = orderRepo;
            _orderItemRepository = orderItemRepo;
        }

        public ShowCart GetCart(string userId, string claimGuid, bool updatePrices = false)
        {
            var dateNow = DateTime.Now;

            var orderQuery = _orderRepository.Table
                .Include(o => o.OrderItems).ThenInclude(oi => oi.Product).ThenInclude(p => p.ProductMedias)
                .Include(o => o.OrderItems).ThenInclude(oi => oi.Product).ThenInclude(p => p.Prices).ThenInclude(pr => pr.OptionValue.Option)
                .Include(o => o.OrderItems).ThenInclude(oi => oi.Product).ThenInclude(p => p.Prices).ThenInclude(pr => pr.PriceDiscounts).ThenInclude(pd => pd.Discount);

            Order cart = null;

            if (!string.IsNullOrEmpty(userId))
            {
                cart = orderQuery.FirstOrDefault(o => o.UserId == Convert.ToInt32(userId) && !o.IsCompleted);
            }
            else if (!string.IsNullOrEmpty(claimGuid))
            {
                cart = orderQuery.FirstOrDefault(o => o.ClaimGuid == Guid.Parse(claimGuid) && !o.IsCompleted);
            }

            if (cart == null) return new ShowCart();

            var shoppingItems = new List<ShoppingItem>();

            foreach (var item in cart.OrderItems.Where(i => !i.IsDeleted))
            {
                var price = item.Product.Prices.FirstOrDefault(p => p.OptionValueId == item.OptionValueId && !p.IsDeleted);
                if (price == null || price.InitialInventory < item.Count) continue;

                var activeDiscount = price.PriceDiscounts.FirstOrDefault(pd =>
                    pd.Discount.StartDate <= dateNow &&
                    pd.Discount.EndDate >= dateNow &&
                    !pd.Discount.IsDeleted);

                int priceProduct = price.SalesPrice;
                int discountPrice = 0;

                if (activeDiscount != null)
                {
                    var discountValue = activeDiscount.Discount.Value;
                    discountPrice = ((100 - discountValue) * priceProduct) / 100;
                }

                if (updatePrices && (item.PriceProduct != priceProduct || item.DiscountPrice != discountPrice))
                {
                    item.PriceProduct = priceProduct;
                    item.DiscountPrice = discountPrice;
                    item.DiscountName = activeDiscount?.Discount.Title;
                    _orderItemRepository.Update(item);
                }

                var product = item.Product;
                var image = product.ProductMedias.FirstOrDefault(p => p.IsDefault) ?? product.ProductMedias.FirstOrDefault();

                shoppingItems.Add(new ShoppingItem
                {
                    Id = item.Id,
                    Count = item.Count,
                    Weight = product.Weight,
                    PriceProduct = priceProduct,
                    PriceWithDiscount = discountPrice > 0 ? discountPrice : priceProduct,
                    ProductName = product.PersianName,
                    ProductModel = product.Model,
                    ProductCode = product.Code,
                    ProductId = product.Id,
                    PriceOption = price.OptionValue.Option.Name,
                    PriceOptionValue = price.OptionValue.Value,
                    PriceOptionDescription = price.OptionValue.Description,
                    ImageName = image?.MediaName
                });
            }

            return new ShowCart
            {
                ShoppingItems = shoppingItems,
                UserAddressId = cart?.UserAddressId ?? 0,
                ProductCount = shoppingItems.Sum(i => i.Count),
                TotalAmount = shoppingItems.Sum(i => i.PriceProduct * i.Count),
                TotalDiscount = shoppingItems.Sum(i => (i.PriceProduct - i.PriceWithDiscount) * i.Count),
                TotalAmountWithOff = shoppingItems.Sum(i => i.PriceWithDiscount * i.Count)
            };
        }
    }

}
