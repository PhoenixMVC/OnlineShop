using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Phoenix.Entities;

namespace Phoenix.Entities
{
    public class RoleAuthorizedRoute : IEntity
    {
        public int RoleId { get; set; }
        public virtual Role Role { get; set; }
        public int RouteId { get; set; }
        public virtual AllRoute AllRoute { get; set; }
        public bool Allow { get; set; }

    }

    public class RoleAuthorizedRouteConfiguration : IEntityTypeConfiguration<RoleAuthorizedRoute>
    {
        public void Configure(EntityTypeBuilder<RoleAuthorizedRoute> builder)
        {
            builder.HasKey(x => new { x.RoleId, x.RouteId });

            builder
                    .HasOne(bc => bc.Role)
                    .WithMany(b => b.RoleAuthorizedRoutes)
                    .HasForeignKey(bc => bc.RoleId);

            builder
              .HasOne(bc => bc.AllRoute)
              .WithMany(c => c.RoleAuthorizedRoutes)
              .HasForeignKey(bc => bc.RouteId);

        }
    }
}

