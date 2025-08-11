namespace Phoenix.ViewModels.AdminPanel.DiscountList
{
    public class GetAllDiscount
    {
        public int Id { get; set; }

        public string? Title { get; set; }

        //میزان تخفیف چقدر باشه مثلا اگه سیستم درصدی رو انتخاب کردیم مینویسیم 20 که میشه 20درصد 
        public int Value { get; set; }

        public bool IsDeleted { get; set; }

        public string? StartDateToShamsi { get; set; }

        public string? EndDateToShamsi { get; set; }

    }
}
