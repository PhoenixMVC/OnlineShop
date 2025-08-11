using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Phoenix.Services.ZarinPalService
{
    public class ZarinpalOptions
    {
        public string MerchantId { get; set; }
        public bool UseSandbox { get; set; }

        public string PaymentRequestUrl => UseSandbox
        ? "https://sandbox.zarinpal.com/pg/v4/payment/request.json"
        : "https://payment.zarinpal.com/pg/v4/payment/request.json";

        public string PaymentVerifyUrl => UseSandbox
            ? "https://sandbox.zarinpal.com/pg/v4/payment/verify.json"
            : "https://payment.zarinpal.com/pg/v4/payment/verify.json";
    }

}
