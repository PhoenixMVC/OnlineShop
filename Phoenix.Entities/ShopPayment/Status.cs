using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
namespace Phoenix.Entities
{
    public class Status : BaseEntity<int>
    {
        public string? Description { get; set; }

        public virtual ICollection<OrderStatus> OrderStates { get; set; } = new HashSet<OrderStatus>();

    }

    public class StatusConfiguration : IEntityTypeConfiguration<Status>
    {
        public void Configure(EntityTypeBuilder<Status> builder)
        {

        }
    }
}