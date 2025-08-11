using System.Net.Http;
using System.Threading.Tasks;

namespace Phoenix.OnlineShop.Services
{
    public interface IMessageService
    {
        // Task SendEmailAsync(string email, string subject, string message);


        #region BaseClass

        Task SendEmailAsync(string email, string subject, string message);

        #endregion

        #region CustomMethods

        //Task SendEmailAsync<T>(string email, string subject, string viewNameOrPath, T model);

        #endregion


        Task<HttpResponseMessage> SendLookupAsync(string template, string number, string token);
        Task<Kavenegar.Core.Models.SendResult> SendMultiMessageAsync(string numbers, string messages);
    }
}
