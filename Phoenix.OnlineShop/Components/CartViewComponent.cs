using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Phoenix.Data.Repositories;
using Phoenix.Entities;
using Phoenix.ViewModels.WebSite.Cart;
using System.Security.Claims;

namespace Phoenix.CakeYar.WebSite.Components
{
    public class CartViewComponent : ViewComponent
    {
        private readonly IRepository<Order> _orderRepository;
        public CartViewComponent(IRepository<Order> orderRepository)
        {
            _orderRepository = orderRepository;
        }
    
        public async Task<IViewComponentResult> InvokeAsync()
        {
            var userId = HttpContext.User.FindFirstValue(ClaimTypes.NameIdentifier);

            Order cart = new Order();
            if (userId == null)
            {
                cart = null;
                var guid = Request.Cookies["WallMartCart"];
                if (guid == null)
                {
                    var basketnull = new CountCart()
                    {
                        Count = 0
                    };
                    return await Task.FromResult((IViewComponentResult)View("Cart", basketnull));
                }

                Guid claimGuid = Guid.Parse(guid);
                cart = _orderRepository.TableNoTracking
                               .Include(o => o.OrderItems)
                               .Where(o => o.ClaimGuid == claimGuid && o.IsCompleted == false)
                               .FirstOrDefault();
            }
            else
            {
                cart = _orderRepository.TableNoTracking
                               .Include(o => o.OrderItems)
                               .Where(o => o.UserId == Convert.ToInt32(userId) && o.IsCompleted == false)
                               .FirstOrDefault();
            }

            if(cart== null || cart.OrderItems.Where(oi=>oi.IsDeleted==false).Count()==0)
            {
                var basketnull = new CountCart()
                {
                    Count = 0
                };
                return await Task.FromResult((IViewComponentResult)View("Cart", basketnull));
            }

            var basket = new CountCart()
            {
                Count = cart.OrderItems.Where(oi=>oi.IsDeleted==false).Count()
            };


            return View("Cart", basket);
        }
    }
}