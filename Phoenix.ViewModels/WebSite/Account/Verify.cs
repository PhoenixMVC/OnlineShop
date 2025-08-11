
using System;
using System.ComponentModel.DataAnnotations;

namespace Phoenix.ViewModels.WebSite.Account
{
    public class Verify
    {
        public Guid Token { get; set; }

        [StringLength(6)]
        [Required(ErrorMessage = "این فیلد نمی تواند خالی باشد")]
        [RegularExpression(@"[0-9٠١٢٣٤٥٦٧٨٩۰۱۲۳۴۵۶۷۸۹]+", ErrorMessage = "فقط مجاز به وارد کردن عدد هستید")]
        public string Code { get; set; }


        public string? Url { get; set; }

    }
}
