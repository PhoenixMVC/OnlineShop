using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;

namespace Phoenix.Entities
{
    public class UserFavorite 
    {
        public virtual User User { get; set; }
        public int UserId { get; set; }

        public virtual Product Product { get; set; }
        public int ProductId { get; set; }
    }

    public class UserFavoriteConfiguration : IEntityTypeConfiguration<UserFavorite>
    {
        public void Configure(EntityTypeBuilder<UserFavorite> builder)
        {
            builder.HasKey(x => new { x.ProductId, x.UserId });

            builder
                    .HasOne(bc => bc.Product)
                    .WithMany(b => b.UserFavorites)
                    .HasForeignKey(bc => bc.ProductId);

            builder
              .HasOne(bc => bc.User)
              .WithMany(c => c.UserFavorites)
              .HasForeignKey(bc => bc.UserId);
        }
    }
}
