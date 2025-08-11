using System.ComponentModel.DataAnnotations;

namespace Phoenix.ViewModels.WebSite.Product
{
    public class ProductList
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? Code { get; set; }
        public int CategoryId { get; set; }
        public string? Category { get; set; }
        public int? ParentCategoryId { get; set; }
        public bool IsExist { get; set; }
        public int SaleCount { get; set; }
        public int Sort { get; set; }
        public int LastVisitCount { get; set; }
        public int DiscountValue { get; set; }
        public int SalePrice { get; set; }
      //  public int DiscountPrice { get { return SalePrice * DiscountType / 100; } }
     
         public int DiscountPrice { get { return (100 - DiscountValue) * SalePrice / 100; } }

        public string DiscountTitle { get; set; }
        public string? ImageName { get; set; }
        public int BrandId { get; set; }
        public string? BrandName { get; set; }
        public DateTime CreateDate { get; set; }

    }
   
    }
