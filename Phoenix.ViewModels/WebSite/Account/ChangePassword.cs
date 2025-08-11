using System;
using System.ComponentModel.DataAnnotations;

namespace Phoenix.ViewModels.WebSite.Account
{
    public class ChangePassword
    {
        public Guid Token  { get; set; }

        public string Code { get; set; }

        [Required(ErrorMessage = "این فیلد نمی تواند خالی باشد")]
        [StringLength(20, ErrorMessage = "{0} باید حداقل {2} و حداکثر {1} حرف باشند.", MinimumLength = 6)]    
        [DataType(DataType.Password)]
        [Display(Name = "کلمه‌ی عبور جدید")]
        public string NewPassword { get; set; }

        [Required(ErrorMessage = "این فیلد نمی تواند خالی باشد")]
        [DataType(DataType.Password)]
        [Display(Name = "تکرار کلمه‌ی عبور جدید")]
        [Compare(nameof(NewPassword), ErrorMessage = "کلمات عبور وارد شده با هم تطابق ندارند")]
        public string ConfirmPassword { get; set; }

    }
}
