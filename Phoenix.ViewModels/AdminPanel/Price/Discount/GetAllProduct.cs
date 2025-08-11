using System.ComponentModel.DataAnnotations;

namespace Phoenix.ViewModels.AdminPanel.Discount
{
    public class GetAllProduct
    {
        public int Id { get; set; }
        public int RowNumber { get; set; }
        public string? PersianName { get; set; }
        public string? PriceOption { get; set; }
        public string? Code { get; set; }
        public int SaleCount { get; set; }

    }
}
