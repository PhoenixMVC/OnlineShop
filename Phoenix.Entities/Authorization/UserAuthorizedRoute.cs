using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Phoenix.Entities;

namespace Phoenix.Entities
{
    public class UserAuthorizedRoute :IEntity
    {
        public int UserId { get; set; }
        public virtual User User { get; set; }
        public int RouteId { get; set; }
        public virtual AllRoute AllRoute { get; set; }
        public bool Allow { get; set; }

    }

    public class UserAuthorizedRouteConfiguration : IEntityTypeConfiguration<UserAuthorizedRoute>
    {
        public void Configure(EntityTypeBuilder<UserAuthorizedRoute> builder)
        {
            builder.HasKey(x => new { x.UserId, x.RouteId });

            builder
                    .HasOne(bc => bc.User)
                    .WithMany(b => b.UserAuthorizedRoutes)
                    .HasForeignKey(bc => bc.UserId);

            builder
              .HasOne(bc => bc.AllRoute)
              .WithMany(c => c.UserAuthorizedRoutes)
              .HasForeignKey(bc => bc.RouteId);

        }
    }
}


