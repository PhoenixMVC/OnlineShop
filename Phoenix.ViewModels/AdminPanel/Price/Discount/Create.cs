
using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace Phoenix.ViewModels.AdminPanel.Discount
{
    public class Create
    {
        public int ProductId { get; set; }
        //عنوانی که میخاییم نمایش بدیم به کاربر
        public string? Title { get; set; }

        //میزان تخفیف چقدر باشه مثلا اگه سیستم درصدی رو انتخاب کردیم مینویسیم 20 که میشه 20درصد 
        public int Value { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }

    }

}
