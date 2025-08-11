
using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace Phoenix.ViewModels.AdminPanel.Price
{
    public class Create
    {
        public int PurchasePrice { get; set; }
        public int SalesPrice { get; set; }
        public int InitialInventory { get; set; }
        public int ProductId { get; set; }
        public int OptionValueId { get; set; }

    }

}
