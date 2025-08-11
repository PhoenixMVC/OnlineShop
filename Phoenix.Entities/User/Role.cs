using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;

namespace Phoenix.Entities
{
    public class Role  : IdentityRole<int> , IEntity
    {
        public string Description { get; set; }
        public virtual ICollection<RoleAuthorizedRoute> RoleAuthorizedRoutes { get; set; }
            = new HashSet<RoleAuthorizedRoute>();
    }

    public class RoleConfiguration : IEntityTypeConfiguration<Role>
    {
        public void Configure(EntityTypeBuilder<Role> builder)
        {
            builder.ToTable("Roles");
        }
    }
}
