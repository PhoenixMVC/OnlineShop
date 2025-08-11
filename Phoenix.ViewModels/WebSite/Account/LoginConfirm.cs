using System;
using System.ComponentModel.DataAnnotations;

namespace Phoenix.ViewModels.WebSite.Account
{
    public class LoginConfirm
    {
        public Guid Token { get; set; }

        public string Url { get; set; }

        [Display(Name = "کلمه‌ی عبور ")]
        [Required(ErrorMessage = "این فیلد نمی تواند خالی باشد")]
        [StringLength(20, ErrorMessage = "{0} باید حداقل {2} و حداکثر {1} حرف باشند.", MinimumLength = 6)]
     
        [DataType(DataType.Password)]
        public string Password { get; set; }

    }
}
