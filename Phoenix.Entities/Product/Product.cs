using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;

namespace Phoenix.Entities
{
    public class Product : BaseEntity<int>
    {
        public string? PersianName { get; set; }
        public string? EnglishName { get; set; }
        public string? Description { get; set; }

        public string? SeoName { get; set; }

        public string? Code { get; set; }

        public decimal Weight { get; set; }

        public int Sort { get; set; }
        public string? Model { get; set; }
        public string? BarCode { get; set; }

        public int LastVisitCount { get; set; }

        public string? MetaKeywords { get; set; }

        public string? MetaDescription { get; set; }

        public string? MetaTitle { get; set; }

        public int CategoryId { get; set; }
        public virtual Category Category { get; set; }

        public int BrandId { get; set; }
        public virtual Brand Brand { get; set; }

        public virtual Warranty Warranty { get; set; }
        public int WarrantyId { get; set; }

        public bool IsDeleted { get; set; }

        public bool IsExist { get; set; }

        public int PriceOption { get; set; }
        public DateTime CreateDate { get; set; }
        public DateTime? UpdateDate { get; set; }

        public virtual ICollection<ProductAttribute> ProductAttributes { get; set; } = new HashSet<ProductAttribute>();
        public virtual ICollection<ProductMedia> ProductMedias { get; set; } = new HashSet<ProductMedia>();
        public virtual ICollection<Price> Prices { get; set; } = new HashSet<Price>();
        public virtual ICollection<FirstBox> FirstBoxes { get; set; } = new HashSet<FirstBox>();
        public virtual ICollection<ProductComment> ProductComments { get; set; } = new HashSet<ProductComment>();
        public virtual ICollection<UserFavorite> UserFavorites { get; set; } = new HashSet<UserFavorite>();
        public virtual ICollection<UserLastVisit> UserLastVisits { get; set; } = new HashSet<UserLastVisit>();

        // public virtual ICollection<OrderItem> OrderItems { get; set; } = new HashSet<OrderItem>();

    }

    public class ProductConfiguration : IEntityTypeConfiguration<Product>
    {
        public void Configure(EntityTypeBuilder<Product> builder)
        {
            builder.HasOne(p => p.Category).WithMany(c => c.Products).HasForeignKey(p => p.CategoryId);
            builder.HasOne(p => p.Brand).WithMany(c => c.Products).HasForeignKey(p => p.BrandId);
            builder.HasOne(p => p.Warranty).WithMany(c => c.Products).HasForeignKey(p => p.WarrantyId);
        }
    }
}