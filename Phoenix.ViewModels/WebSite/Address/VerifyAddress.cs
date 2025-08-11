using Phoenix.ViewModels.WebSite.Cart;
using System;
using System.Collections.Generic;
using System.Text;

namespace Phoenix.ViewModels.WebSite.Address 
{
    public class VerifyAddress
    {
        public int ProductCount { get; set; }
        public double TotalAmount { get; set; }
        public double TotalAmountWithOff { get; set; }
        public double TotalDiscount { get; set; }
        public double ShippingAmount { get; set; }
        public string? FullName { get; set; }
        public string? CountiuedAddress { get; set; }
        public string? Mobile { get; set; }

        public IList<ShoppingItem> ShoppingItems { get; set; }
    }

}
