
using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace Phoenix.ViewModels.AdminPanel.Product
{
    public class Edit
    {
        public int Id { get; set; }
        public string? PersianName { get; set; }
        public string? EnglishName { get; set; }
        public string? Description { get; set; }
        public string? SeoName { get; set; }
        public string? Code { get; set; }
        public string? BarCode { get; set; }
        public decimal Weight { get; set; }
        public int Sort { get; set; }
        public string? Model { get; set; }
        public int LastVisitCount { get; set; }
        public string? MetaKeywords { get; set; }
        public string? MetaDescription { get; set; }
        public string? MetaTitle { get; set; }
        public int CategoryId { get; set; }
        public int BrandId { get; set; }
        public int WarrantyId { get; set; }
        public bool IsExist { get; set; }
        public int PriceOption { get; set; }
    }

}
