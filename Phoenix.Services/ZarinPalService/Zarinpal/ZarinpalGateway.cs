using Microsoft.Extensions.Options;
using Phoenix.Services.ZarinPalService;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Phoenix.Services.ZarinPalService
{
    public class ZarinpalGateway : IPaymentGateway
    {
        private readonly ZarinpalClient _client;

        public ZarinpalGateway(ZarinpalClient client)
        {
            _client = client;
        }

        public async Task<PaymentRequestResult> RequestPaymentAsync(int amount, string description, string callbackUrl, string mobile, string email)
        {
            var (status, authority, error) = await _client.RequestPaymentAsync(amount, description, callbackUrl,mobile,email);

            return new PaymentRequestResult
            {
                IsSuccess = status == 100,
                Authority = authority,
                RedirectUrl = authority != null ? $"https://sandbox.zarinpal.com/pg/StartPay/{authority}" : null,
                ErrorMessage = error
            };
        }

        public async Task<PaymentVerificationResult> VerifyPaymentAsync(string authority, int amount)
        {
            var (status, refId, error) = await _client.VerifyPaymentAsync(authority, amount);

            return new PaymentVerificationResult
            {
                IsSuccess = status == 100,
                RefId = refId,
                ErrorMessage = error
            };
        }
  
    }


}
