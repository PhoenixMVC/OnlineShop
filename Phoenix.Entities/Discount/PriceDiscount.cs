using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;

namespace Phoenix.Entities
{
    public class PriceDiscount : IEntity
    {
        public int PriceId { get; set; }
        public virtual Price? Price { get; set; }

        public int DiscountId { get; set; }
        public virtual Discount? Discount { get; set; }

        public bool IsDeleted { get; set; }

        public string? Description { get; set; }
    }

    public class ProductDiscountConfiguration : IEntityTypeConfiguration<PriceDiscount>
    {
        public void Configure(EntityTypeBuilder<PriceDiscount> builder)
        {
            builder.HasKey(x => new { x.PriceId, x.DiscountId });

            builder
                    .HasOne(bc => bc.Price)
                    .WithMany(b => b.PriceDiscounts)
                    .HasForeignKey(bc => bc.PriceId);

            builder
              .HasOne(bc => bc.Discount)
              .WithMany(c => c.PriceDiscounts)
              .HasForeignKey(bc => bc.DiscountId);
        }
    }
}
