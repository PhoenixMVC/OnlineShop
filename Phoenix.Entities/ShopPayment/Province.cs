using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Phoenix.Entities
{
    public class Province : BaseEntity<int>
    {
        public string? Name { get; set; }

        public string? Latitude { get; set; }

        public string? Longitude { get; set; } 

        public short AreaCode { get; set; }

        public virtual ICollection<City> Cities { get; set; } = new HashSet<City>();
    }

    public class ProvinceConfiguration : IEntityTypeConfiguration<Province>
    {
        public void Configure(EntityTypeBuilder<Province> builder)
        {

        }
    }
}
