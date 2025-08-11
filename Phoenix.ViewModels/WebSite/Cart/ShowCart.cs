using System;
using System.Collections.Generic;
using System.Text;

namespace Phoenix.ViewModels.WebSite.Cart 
{
    public class ShowCart
    {
        public int ProductCount { get; set; }
        public double TotalAmount { get; set; }
        public double TotalAmountWithOff { get; set; }
        public double TotalDiscount { get; set; }
        public double ShippingAmount { get; set; }
        public int? UserAddressId { get; set; }

        public IList<ShoppingItem> ShoppingItems { get; set; }
    }

    public class ShoppingItem
    {
        public long Id { get; set; }
        public long OrderId { get; set; }
        public string ImageName { get; set; }
        public string PriceOption { get; set; }
        public string PriceOptionValue { get; set; }
        public string PriceOptionDescription { get; set; }
        public string ProductName { get; set; }
        public string ProductModel { get; set; }
        public string ProductCode { get; set; }
        public int ProductId { get; set; }
        public int PriceProduct { get; set; }
        public double PriceWithDiscount { get; set; }
        public string DiscountName { get; set; }
        public int Count { get; set; }
        public decimal Weight { get; set; }

    }
}
