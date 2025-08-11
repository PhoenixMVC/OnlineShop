using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using System;

namespace Phoenix.Entities
{
    public class UserLastLogin : BaseEntity<int>
    {
        public virtual User User { get; set; }
        public int UserId { get; set; }

        public string? IPAddress { get; set; }
      public DateTime LoginTime { get; set; }
    }

    public class UserLastLoginConfiguration : IEntityTypeConfiguration<UserLastLogin>
    {
        public void Configure(EntityTypeBuilder<UserLastLogin> builder)
        {
            builder.HasOne(p => p.User).WithMany(c => c.UserLastLogins).HasForeignKey(p => p.UserId);
        }
    }
}