using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;

namespace Phoenix.Entities
{
    public class UserAddress : BaseEntity<int>
    {
        public virtual User User { get; set; }
        public int UserId { get; set; }

        public virtual City City { get; set; }
        public int CityId { get; set; }

        public string? CountiuedAddress { get; set; }

        public string? ZipCode { get; set; }

        public string? Phone { get; set; }

        public string? Mobile { get; set; }

        public string? FirstName{get;set;}

        public string? LastName { get; set; }

        public string? HomeNumber { get; set; }

        public string? HomeUnit { get; set; }

    }

    public class UserAddressConfiguration : IEntityTypeConfiguration<UserAddress>
    {
        public void Configure(EntityTypeBuilder<UserAddress> builder)
        {
            builder.HasOne(p => p.City).WithMany(c => c.UserAddresses).HasForeignKey(p => p.CityId);
            builder.HasOne(p => p.User).WithMany(c => c.UserAddresses).HasForeignKey(p => p.UserId);
        }
    }
}
