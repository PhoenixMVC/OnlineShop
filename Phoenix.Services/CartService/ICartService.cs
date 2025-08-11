using Phoenix.ViewModels.WebSite.Cart;
using System.Net.Http;
using System.Threading.Tasks;

namespace Phoenix.OnlineShop.Services
{
    public interface ICartService
    {
        /// <summary>
        /// دریافت اطلاعات کامل سبد خرید برای کاربر لاگین‌شده یا مهمان.
        /// </summary>
        /// <param name="userId">شناسه کاربر (در صورت ورود)</param>
        /// <param name="claimGuid">شناسه کوکی سبد خرید (برای کاربران مهمان)</param>
        /// <param name="updatePrices">در صورت true بودن، قیمت‌های آیتم‌ها به‌روزرسانی می‌شوند</param>
        /// <returns>مدل نمایش سبد خرید</returns>
        ShowCart GetCart(string userId, string claimGuid, bool updatePrices = false);
    }
}
