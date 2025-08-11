
using System.ComponentModel.DataAnnotations;

namespace Phoenix.ViewModels.WebSite.Account
{
    public class VerifySendCode
    {
        [StringLength(11)]
        [RegularExpression(@"(0|٠|۰)(9|٩|۹)[0-9٠١٢٣٤٥٦٧٨٩۰۱۲۳۴۵۶۷۸۹]{9}", ErrorMessage = "لطفا از یک شماره همراه معتبر استفاده نمائید")]
        public string PhoneNumber { get; set; }

        //[StringLength(1)]
        //[Required(ErrorMessage = "این فیلد نمی تواند خالی باشد")]
        //[RegularExpression(@"[0-9٠١٢٣٤٥٦٧٨٩۰۱۲۳۴۵۶۷۸۹]+", ErrorMessage = "فقط مجاز به وارد کردن عدد هستید")]
        //public string OneDigit { get; set; }

        //[StringLength(1)]
        //[Required(ErrorMessage = "این فیلد نمی تواند خالی باشد")]
        //[RegularExpression(@"[0-9٠١٢٣٤٥٦٧٨٩۰۱۲۳۴۵۶۷۸۹]+", ErrorMessage = "فقط مجاز به وارد کردن عدد هستید")]
        //public string TowDigit { get; set; }

        //[StringLength(1)]
        //[Required(ErrorMessage = "این فیلد نمی تواند خالی باشد")]
        //[RegularExpression(@"[0-9٠١٢٣٤٥٦٧٨٩۰۱۲۳۴۵۶۷۸۹]+", ErrorMessage = "فقط مجاز به وارد کردن عدد هستید")]
        //public string ThreeDigit { get; set; }

        //[StringLength(1)]
        //[Required(ErrorMessage = "این فیلد نمی تواند خالی باشد")]
        //[RegularExpression(@"[0-9٠١٢٣٤٥٦٧٨٩۰۱۲۳۴۵۶۷۸۹]+", ErrorMessage = "فقط مجاز به وارد کردن عدد هستید")]
        //public string FourDigit { get; set; }

        //[StringLength(1)]
        //[Required(ErrorMessage = "این فیلد نمی تواند خالی باشد")]
        //[RegularExpression(@"[0-9٠١٢٣٤٥٦٧٨٩۰۱۲۳۴۵۶۷۸۹]+", ErrorMessage = "فقط مجاز به وارد کردن عدد هستید")]
        //public string FiveDigit { get; set; }

        //[StringLength(1)]
        //[Required(ErrorMessage = "این فیلد نمی تواند خالی باشد")]
        //[RegularExpression(@"[0-9٠١٢٣٤٥٦٧٨٩۰۱۲۳۴۵۶۷۸۹]+", ErrorMessage = "فقط مجاز به وارد کردن عدد هستید")]
        //public string SixDigit { get; set; }

        [StringLength(6)]
        [Required(ErrorMessage = "این فیلد نمی تواند خالی باشد")]
        [RegularExpression(@"[0-9٠١٢٣٤٥٦٧٨٩۰۱۲۳۴۵۶۷۸۹]+", ErrorMessage = "فقط مجاز به وارد کردن عدد هستید")]
        public string Code { get; set; }
    }
}
