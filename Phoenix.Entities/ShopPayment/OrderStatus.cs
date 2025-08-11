using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using System;

namespace Phoenix.Entities
{
    public class OrderStatus : BaseEntity<long>
    {
        public int StatusId { get; set; }
        public virtual Status Status { get; set; }
      
        public long OrderId { get; set; }
        public virtual Order Order { get; set; }
    }

    public class OrderStatusConfiguration : IEntityTypeConfiguration<OrderStatus>
    {
        public void Configure(EntityTypeBuilder<OrderStatus> builder)
        {
            builder.HasKey(x => new { x.OrderId, x.StatusId });

            builder
                    .HasOne(bc => bc.Order)
                    .WithMany(b => b.OrderStatuses)
                    .HasForeignKey(bc => bc.OrderId);

            builder
              .HasOne(bc => bc.Status)
              .WithMany(c => c.OrderStates)
              .HasForeignKey(bc => bc.StatusId);
        }
    }
}