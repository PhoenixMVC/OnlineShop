using System.ComponentModel.DataAnnotations;

namespace Phoenix.ViewModels.AdminPanel.Product
{
    public class GetAllProduct
    {
        public int Id { get; set; }
        public int RowNumber { get; set; }
        public string? PersianName { get; set; }
        public string? Code { get; set; }
        public string? CategoryName { get; set; }
        public int CategoryId { get; set; }

    }
}
