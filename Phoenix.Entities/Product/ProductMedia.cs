using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Phoenix.Entities
{
    public class ProductMedia : BaseEntity<int>
    { 
        public string? MediaName { get; set; }
        public string? Description { get; set; }

        public bool IsDefault { get; set; }
        public bool IsImage { get; set; }
        public bool IsVideo { get; set; }
        public DateTime CreateDate { get; set; }

        public int ProductId { get; set; }
        public virtual Product? Product { get; set; }

        public bool IsDeleted { get; set; }
    }
 
    public class ProductMediaConfiguration : IEntityTypeConfiguration<ProductMedia>
    {
        public void Configure(EntityTypeBuilder<ProductMedia> builder)
        {
            builder.HasOne(p => p.Product).WithMany(c => c.ProductMedias).HasForeignKey(p => p.ProductId);

        }
    }
}
