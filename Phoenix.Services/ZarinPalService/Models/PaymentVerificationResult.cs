using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Phoenix.Services.ZarinPalService
{
    public class PaymentVerificationResult
    {
        public bool IsSuccess { get; set; }
        public string RefId { get; set; }
        public string ErrorMessage { get; set; }
    }


}
