
using System;
using System.ComponentModel.DataAnnotations;

namespace Phoenix.ViewModels.WebSite.Account
{
    public class VerifyForgot
    {

        [MaxLength(6, ErrorMessage = "کد تایید شش رقمی را وارد نمایید")]
        [MinLength(6, ErrorMessage = "کد تایید شش رقمی را وارد نمایید")]
        [Required(ErrorMessage = "این فیلد نمی تواند خالی باشد")]
        [RegularExpression(@"[0-9٠١٢٣٤٥٦٧٨٩۰۱۲۳۴۵۶۷۸۹]+", ErrorMessage = "فقط مجاز به وارد کردن عدد هستید")]
        public string Code { get; set; }

        public Guid Token { get; set; }
    }
}
