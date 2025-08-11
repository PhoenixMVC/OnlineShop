namespace Phoenix.ViewModels.AdminPanel.Discount
{
    public class GetAllDiscountAndPrice
    {
        public int Id { get; set; }
        public int PurchasePrice { get; set; }

        public int SalesPrice { get; set; }

        public int SaleCount { get; set; }

        public int InitialInventory { get; set; }

        public string? OptionValueName { get; set; }
        public string? DiscountName { get; set; }
        public string? DiscountPercent { get; set; }
        public DateTime? StartDate { get; set; }

        public DateTime? EndDate { get; set; }

    }
}
