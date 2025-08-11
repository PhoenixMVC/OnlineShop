
using System.ComponentModel.DataAnnotations;
//using System.Web.Mvc;

namespace Phoenix.ViewModels.WebSite.Account
{
    public class Forgot
    {
        [Required(ErrorMessage = "این فیلد نمی تواند خالی باشد")]
        [RegularExpression(@"(0|٠|۰)(9|٩|۹)[0-9٠١٢٣٤٥٦٧٨٩۰۱۲۳۴۵۶۷۸۹]{9}", ErrorMessage = "لطفا از یک شماره همراه معتبر استفاده نمائید")]
       // [Remote("IsValidMobile", "Account", AdditionalFields = nameof(Mobile) + "," +
         //ViewModelConstants.AntiForgeryToken, HttpMethod = "POST")]
        public string Mobile { get; set; }
       
    }
}
