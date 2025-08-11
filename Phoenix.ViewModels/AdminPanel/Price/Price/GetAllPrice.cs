namespace Phoenix.ViewModels.AdminPanel.Price
{
    public class GetAllPrice
    {
        public int PurchasePrice { get; set; }

        public int SalesPrice { get; set; }

        public int SaleCount { get; set; }

        public int InitialInventory { get; set; }

        public DateTime CreateDate { get; set; }
        public string? OptionValueName { get; set; }

        public bool IsDeleted { get; set; }
       
        public DateTime? DeleteTime { get; set; }
    }
}
