using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Phoenix.Entities
{
    public class FirstBox : BaseEntity<int>
    {
        public DateTime CreateDate { get; set; }

        public int ProductId { get; set; }
        public virtual Product? Product { get; set; }

        public bool IsDeleted { get; set; }
        public DateTime? DeleteTime { get; set; }


    }

    public class FirstBoxConfiguration : IEntityTypeConfiguration<FirstBox>
    {
        public void Configure(EntityTypeBuilder<FirstBox> builder)
        {

        }
    }
}
