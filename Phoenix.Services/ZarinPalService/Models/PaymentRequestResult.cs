using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Phoenix.Services.ZarinPalService
{
    public class PaymentRequestResult
    {
        public bool IsSuccess { get; set; }
        public string Authority { get; set; }
        public string RedirectUrl { get; set; }
        public string ErrorMessage { get; set; }
    }


}
