using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using System;

namespace Phoenix.Entities
{
    public class UserLastVisit : BaseEntity<int>
    {
        public virtual User User { get; set; }
        public int UserId { get; set; }

        public Product Product { get; set; }
        public int ProductId { get; set; }

        public DateTime LastVisitDate { get; set; }
    }
    public class UserLastVisitConfiguration : IEntityTypeConfiguration<UserLastVisit>
    {
        public void Configure(EntityTypeBuilder<UserLastVisit> builder)
        {
            builder.HasKey(x => new { x.ProductId, x.UserId });

            builder
                    .HasOne(bc => bc.Product)
                    .WithMany(b => b.UserLastVisits)
                    .HasForeignKey(bc => bc.ProductId);

            builder
              .HasOne(bc => bc.User)
              .WithMany(c => c.UserLastVisits)
              .HasForeignKey(bc => bc.UserId);
        }
    }
}
