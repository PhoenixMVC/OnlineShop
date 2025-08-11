using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Phoenix.Entities
{
    public class Shipping : BaseEntity<int>
    {
        public string? Title { get; set; }
        public string? Description { get; set; }
        public int Amount { get; set; }
        public int MaxAmountForFreeShipping { get; set; }
        public bool IsDeleted { get; set; }
    }

    public class ShippingConfiguration : IEntityTypeConfiguration<Shipping>
    {
        public void Configure(EntityTypeBuilder<Shipping> builder)
        {

        }
    }
}
