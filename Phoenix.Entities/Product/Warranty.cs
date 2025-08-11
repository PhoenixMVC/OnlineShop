using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Phoenix.Entities;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Phoenix.Entities
{
    public class Warranty : BaseEntity<int>
    {
        public string? Name { get; set; }
        public string? Description { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime CreateDate { get; set; }
        public DateTime UpdateDate { get; set; }
        public virtual ICollection<Product> Products { get; set; } = new HashSet<Product>();
    }

    public class WarrantyConfiguration : IEntityTypeConfiguration<Warranty>
    {
        public void Configure(EntityTypeBuilder<Warranty> builder)
        {

        }
    }
}