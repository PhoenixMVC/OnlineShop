using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using Phoenix.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Phoenix.Entities
{
  public  class Brand : BaseEntity<int>
    {
        public string? PersianName { get; set; }
        public string? EnglishName { get; set; }
        public string? Description { get; set; }
        public string? ImageName { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime? CreateDate { get; set; }
        public DateTime? UpdateDate { get; set; }

        public virtual ICollection<Product> Products { get; set; } = new HashSet<Product>();

    }

    public class BrandConfiguration : IEntityTypeConfiguration<Brand>
    {
        public void Configure(EntityTypeBuilder<Brand> builder)
        {

        }
    }
}
