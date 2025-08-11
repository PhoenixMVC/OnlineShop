using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Reflection.Emit;

namespace Phoenix.Entities
{
    public class UserRole : IdentityUserRole<int>,IEntity
    { 
      //public int UserId { get; set; }
      //  public virtual User User { get; set; }
      //  public int RoleId { get; set; }
      //  public virtual Role Role { get; set; }
    }

    public class UserRoleConfiguration : IEntityTypeConfiguration<UserRole>
    {
        public void Configure(EntityTypeBuilder<UserRole> builder)
        {
            builder.ToTable("UserRoles");
            //builder.HasKey(x => new { x.UserId, x.RoleId });

            //builder
            //        .HasOne(bc => bc.User)
            //        .WithMany(b => b.UserRoles)
            //        .HasForeignKey(bc => bc.UserId);

            //builder
            //  .HasOne(bc => bc.Role)
            //  .WithMany(c => c.UserRoles)
            //  .HasForeignKey(bc => bc.RoleId);

        }
    }
}
