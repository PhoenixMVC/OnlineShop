using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;

namespace Phoenix.Entities
{
    public class ProductAttribute :IEntity
    {
        public int ProductId { get; set; }
        public virtual Product? Product { get; set; }

        public int AttributeId { get; set; }
        public virtual Attribute? Attribute { get; set; }
     
        public string? Value { get; set; }

        public bool? IsDeleted { get; set; }    
    }

    public class ProductAttributeConfiguration : IEntityTypeConfiguration<ProductAttribute>
    {
        public void Configure(EntityTypeBuilder<ProductAttribute> builder)
        {
            builder.HasKey(x => new { x.ProductId, x.AttributeId });

            builder
                    .HasOne(bc => bc.Product)
                    .WithMany(b => b.ProductAttributes)
                    .HasForeignKey(bc => bc.ProductId);

            builder
              .HasOne(bc => bc.Attribute)
              .WithMany(c => c.ProductAttributes)
              .HasForeignKey(bc => bc.AttributeId);
        }
    }
}
