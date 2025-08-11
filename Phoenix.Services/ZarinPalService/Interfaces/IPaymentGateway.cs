using Phoenix.Services.ZarinPalService;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Phoenix.Services.ZarinPalService
{
    public interface IPaymentGateway
    {
        Task<PaymentRequestResult> RequestPaymentAsync(int amount, string description, string callbackUrl, string mobile, string email);
        Task<PaymentVerificationResult> VerifyPaymentAsync(string authority, int amount);
    }


}
