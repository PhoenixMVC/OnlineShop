using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Phoenix.Entities
{
    public class LastBox : BaseEntity<int>
    {
        public DateTime CreateDate { get; set; }

        public int ProductId { get; set; }
        public virtual Product? Product { get; set; }

        public bool IsDeleted { get; set; }
        public DateTime? DeleteTime { get; set; }


    }

    public class LastBoxConfiguration : IEntityTypeConfiguration<LastBox>
    {
        public void Configure(EntityTypeBuilder<LastBox> builder)
        {

        }
    }
}
