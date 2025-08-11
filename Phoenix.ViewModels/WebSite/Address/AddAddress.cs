using System.ComponentModel.DataAnnotations;

namespace Phoenix.ViewModels.WebSite.Address
{
   public class AddAddress
    {

        [Display(Name = "نام")]
        [StringLength(20, ErrorMessage = "حداقل تعداد کاراکتر نام سه حرف می باشد ", MinimumLength = 3)]
        [RegularExpression(@"^[\u0600-\u06FF,\u0590-\u05FF\s]*$", ErrorMessage = "لطفا تنها از حروف فارسی استفاده نمائید")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "لطفا نام را وارد نمایید")]
        public string? FirstName { get; set; }

        [Display(Name = "نام خانوادگی")]
        [StringLength(20, ErrorMessage = "حداقل تعداد کاراکتر نام خانوادگی سه حرف می باشد ", MinimumLength = 3)]
        [RegularExpression(@"^[\u0600-\u06FF,\u0590-\u05FF\s]*$", ErrorMessage = "لطفا تنها از حروف فارسی استفاده نمائید")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "لطفا نام خانوادگی را وارد نمایید")]
        public string? LastName { get; set; }

        [Display(Name = "شهر")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "لطفا شهر را وارد نمایید")]
        public int CityId { get; set; }

        [Display(Name = "استان")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "لطفا استان را وارد نمایید")]
        public int ProvinceId { get; set; }

        [Display(Name = "آدرس")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "لطفا آدرس را وارد نمایید")]
        public string? CountiuedAddress { get; set; }

        [Display(Name = "کدپستی")]
        [DataType(DataType.PostalCode)]
        [RegularExpression(@"\b(?!(\d)\1{3})[13-9]{4}[1346-9][013-9]{5}\b", ErrorMessage = "کدپستی شما نادرست می‌باشد")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "لطفا کدپستی را وارد نمایید")]
        public string? ZipCode { get; set; }

        [StringLength(11)]
        [Display(Name = "شماره همراه(مثال 09123456789)")]
        [RegularExpression(@"(0|٠|۰)(9|٩|۹)[0-9٠١٢٣٤٥٦٧٨٩۰۱۲۳۴۵۶۷۸۹]{9}", ErrorMessage = "لطفا از یک شماره همراه معتبر استفاده نمایید")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "لطفا شماره همراه را وارد نمایید")]
        public string? Mobile { get; set; }
        
    }
}
