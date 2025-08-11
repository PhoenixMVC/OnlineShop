
using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace Phoenix.ViewModels.AdminPanel.DiscountList
{
    public class Edit
    {
        public int Id { get; set; }
        //عنوانی که میخاییم نمایش بدیم به کاربر
        public string? Title { get; set; }

        //میزان تخفیف چقدر باشه مثلا اگه سیستم درصدی رو انتخاب کردیم مینویسیم 20 که میشه 20درصد 
        public int Value { get; set; }
        public string? StartDate { get; set; }
        public string? EndDate { get; set; }

    }

}
