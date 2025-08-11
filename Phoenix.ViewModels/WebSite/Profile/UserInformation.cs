using Microsoft.AspNetCore.Mvc;
using Phoenix.ViewModels.WebSite.Account;
using System.ComponentModel.DataAnnotations;

namespace Phoenix.ViewModels.WebSite.Profile
{
    public class UserInformation
    {
        [Required(ErrorMessage ="لطفا نام را وارد نمایید")]
        [Display(Name = "نام")]
        [StringLength(20, ErrorMessage = "حداقل تعداد کاراکتر نام سه حرف می باشد ", MinimumLength = 3)]
        [RegularExpression(@"^[\u0600-\u06FF,\u0590-\u05FF\s]*$", ErrorMessage = "لطفا تنها از حروف فارسی استفاده نمائید")]
        public string? FirstName { get; set; }

        [Required(ErrorMessage = "لطفا نام خانوادگی را وارد نمایید")]
        [Display(Name = "نام خانوادگی")]
        [StringLength(20, ErrorMessage = "حداقل تعداد کاراکتر نام خانوادگی سه حرف می باشد ", MinimumLength = 3)]
        [RegularExpression(@"^[\u0600-\u06FF,\u0590-\u05FF\s]*$", ErrorMessage = "لطفا تنها از حروف فارسی استفاده نمائید")]
        public string? LastName { get; set; }

        [Display(Name = "شماره همراه")]
        public string? PhoneNumber { get; set; }


        [Display(Name = "تلفن")]
        [RegularExpression(@"^(0|٠|۰)[0-9٠١٢٣٤٥٦٧٨٩۰۱۲۳۴۵۶۷۸۹]{2,}[0-9٠١٢٣٤٥٦٧٨٩۰۱۲۳۴۵۶۷۸۹]{7,}$", ErrorMessage = "لطفا از یک شماره تلفن معتبر استفاده نمائید")]
        public string? Telephone { get; set; }


        [Required(ErrorMessage = "لطفا شماره شبا را وارد نمایید(بدون IR)")]
        [Display(Name = "شماره شبا")]
        [RegularExpression(@"[0-9٠١٢٣٤٥٦٧٨٩۰۱۲۳۴۵۶۷۸۹]{24}", ErrorMessage = "لطفا از یک شماره شبا معتبر استفاده نمائید")]
        [Remote("IsValidShebaNumber", "Profile", AdditionalFields = nameof(ShebaNumber) + "," +
         ViewModelConstants.AntiForgeryToken, HttpMethod = "POST")]
        public string? ShebaNumber { get; set; }

        [Display(Name = "شهر")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "لطفا شهر را وارد نمایید")]
        public int? CityId { get; set; }
        public string? CityName { get; set; }

        [Display(Name = "استان")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "لطفا استان را وارد نمایید")]
        public int? ProvinceId { get; set; }
        public string? ProvinceName { get; set; }

        [Required(ErrorMessage = "لطفا شماره کارت بانکی را وارد نمایید")]
        [Display(Name = "شماره کارت بانکی")]
        [RegularExpression(@"[0-9٠١٢٣٤٥٦٧٨٩۰۱۲۳۴۵۶۷۸۹]{16}", ErrorMessage = "لطفا از یک شماره کارت معتبر استفاده نمائید")]
        public string? CardNumber { get; set; }
    }
}
