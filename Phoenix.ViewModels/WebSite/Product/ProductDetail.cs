using System;
using System.Collections.Generic;
using System.Text;

namespace Phoenix.ViewModels.WebSite.Product 
{ 
   public class ProductDetail
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? Code { get; set; }
        public int Weight { get; set; }
        public string? Model { get; set; }
        public int CategoryId { get; set; }
        public string? CategoryName { get; set; }
        public int BrandId { get; set; }
        public string? BrandName { get; set; }
        public string? WarrantyName { get; set; }
        public string? Description { get; set; }
        public string? DefaultImage { get; set; }

        public int DiscountValue { get; set; }

        public string? PriceList { get; set; }

        public bool IsFavorite { get; set; }

        public IList<ProductImageList> ProductImageLists { get; set; }
        public IList<OptionPriceList> OptionPriceLists { get; set; }
        public IList<ProductAttributeList> ProductAttributeLists { get; set; }
        public IList<ProductCommentList> ProductCommentLists { get; set; }

    }

    public class ProductImageList
    {
        public int Id { get; set; }
        public string? ImageName { get; set; }
        public bool IsDefault { get; set; }
    }

    public class OptionPriceList
    {
        public int Id { get; set; }

        public string? Name { get; set; }

        public string? OptionName { get; set; }

        public int SalePrice { get; set; }

        public double FinalPrice { get; set; }
        public int DiscountValue { get; set; }
    }

    public class ProductAttributeList
    {
        public string?  AttributeName { get; set; }

        public string? AttributeValue { get; set; }

        public int AttributeId { get; set; }
    }

    public class ProductCommentList
    {
        public int Id { get; set; }
        public string UserName { get; set; }

        public string SendDate { get; set; }

        public int Likes { get; set; }
        public int DisLikes { get; set; }

        public string RoleComment { get; set; }

        public string Title { get; set; }

        public string Text { get; set; }

        public bool IsVoted { get; set; }
    }
}
