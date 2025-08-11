
using System.ComponentModel.DataAnnotations;

namespace Phoenix.ViewModels.WebSite.Account
{
    public class SendCode
    {
        [Display(Name = "شماره همراه")]
        [Required]
        [StringLength(11)]
        [RegularExpression(@"(0|٠|۰)(9|٩|۹)[0-9٠١٢٣٤٥٦٧٨٩۰۱۲۳۴۵۶۷۸۹]{9}", ErrorMessage = "لطفا از یک شماره همراه معتبر استفاده نمائید")]
        public string PhoneNumber { get; set; }
    }
}
