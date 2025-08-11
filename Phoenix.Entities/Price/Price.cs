using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Phoenix.Entities
{
    public class Price : BaseEntity<int>
    {
        public int PurchasePrice { get; set; }

        public int SalesPrice { get; set; }

        public int SaleCount { get; set; }
        public int InitialInventory { get; set; }

        public DateTime CreateDate { get; set; }

        public int ProductId { get; set; }
        public virtual Product? Product { get; set; }

        public int OptionValueId { get; set; }
        public virtual OptionValue? OptionValue { get; set; }

        public bool IsDeleted { get; set; }
        public DateTime? DeleteTime { get; set; }

        public virtual ICollection<PriceDiscount> PriceDiscounts { get; set; } = new HashSet<PriceDiscount>();


    }

    public class PriceConfiguration : IEntityTypeConfiguration<Price>
    {
        public void Configure(EntityTypeBuilder<Price> builder)
        {

        }
    }
}
