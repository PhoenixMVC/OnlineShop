using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;


namespace Phoenix.ViewModels.WebSite.Account
{
    public class Register
    {
        [StringLength(11)]
        [Display(Name = "شماره همراه ( بطور مثال 09123456789)")]
        [RegularExpression(@"(0|٠|۰)(9|٩|۹)[0-9٠١٢٣٤٥٦٧٨٩۰۱۲۳۴۵۶۷۸۹]{9}", ErrorMessage = "لطفا از یک شماره همراه معتبر استفاده نمائید")]
        [Remote("CheckMobile", "Account", AdditionalFields = nameof(PhoneNumber) + "," +
           ViewModelConstants.AntiForgeryToken, HttpMethod = "POST")]
        public string PhoneNumber { get; set; }

        [Required(ErrorMessage = "این فیلد نمی تواند خالی باشد")]
        [StringLength(20, ErrorMessage = "حداقل تعداد کاراکتر رمز ورود هشت حرف می باشد ", MinimumLength = 8)]
        [RegularExpression(@"^(?=.*[A-Za-z])(?=.*\d)(?=.*[@$!% *#?&])[A-Za-z\d@$!%*#?&]{8,}$", 
            ErrorMessage = "حداقل تعداد حروف ۸ می باشد..لطفا صفحه کلید خود را در حالت انگلیسی قرار دهید . برای قرار دادن یک رمزعبور مناسب از حروف و اعداد و یک حرف خارج از الفبای انگلیسی استفاده کنید")]
        [DataType(DataType.Password)]
        [Display(Name = "کلمه عبور")]
        public string Password { get; set; }

        [Required(ErrorMessage = "این فیلد نمی تواند خالی باشد")]
        [DataType(DataType.Password)]
        [Display(Name = "تکرار کلمه عبور")]
        [System.ComponentModel.DataAnnotations.Compare("Password", ErrorMessage = "کلمات عبور وارد شده با هم تطابق ندارند")]
        public string ConfirmPassword { get; set; }

        [Display(Name = "نام")]
        [StringLength(20, ErrorMessage = "حداقل تعداد کاراکتر نام سه حرف می باشد ", MinimumLength = 3)]
        [RegularExpression(@"^[\u0600-\u06FF,\u0590-\u05FF\s]*$", ErrorMessage = "لطفا تنها از حروف فارسی استفاده نمائید")]
        public string FirstName { get; set; }

        [Display(Name = "نام خانوادگی")]
        [StringLength(20, ErrorMessage = "حداقل تعداد کاراکتر نام خانوادگی سه حرف می باشد ", MinimumLength = 3)]
        [RegularExpression(@"^[\u0600-\u06FF,\u0590-\u05FF\s]*$", ErrorMessage = "لطفا تنها از حروف فارسی استفاده نمائید")]
        public string LastName { get; set; }
    }
}
