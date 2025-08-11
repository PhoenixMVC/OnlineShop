using Phoenix.Entities;
using System.Net.Http;
using System.Threading.Tasks;

namespace Phoenix.OnlineShop.Services
{
    public interface IVerificationService
    {
        bool IsWithinTimeLimit(DateTime verifyCodeTime, DateTime? forgetPasswordCodeTime);
        bool IsValidVerifyCodeTime(DateTime verifyCodeTime, int addMinutes);
        bool IsCounterCodeLimit(User user);
    }

}
