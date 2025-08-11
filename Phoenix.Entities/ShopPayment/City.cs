using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Phoenix.Entities
{
    public class City : BaseEntity<int>
    {
        public string? Name { get; set; }

        public string? Latitude { get; set; }

        public string? Longitude { get; set; }

        public int ProvinceId { get; set; }
        public virtual Province Province { get; set; }

        public virtual ICollection<UserAddress> UserAddresses { get; set; } = new HashSet<UserAddress>();
    }

    public class CityConfiguration : IEntityTypeConfiguration<City>
    {
        public void Configure(EntityTypeBuilder<City> builder)
        {
            builder.HasOne(p => p.Province).WithMany(c => c.Cities).HasForeignKey(p => p.ProvinceId);
        }
    }
}
