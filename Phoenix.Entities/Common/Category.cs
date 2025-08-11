using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Phoenix.Entities
{
    public class Category : BaseEntity<int>
    {
        public string? Name { get; set; }       
        public string? MetaDescription { get; set; }
        public string? MetaTitle { get; set; }
        public string? ImageName { get; set; }
        public string? Slug { get; set; }
        public int Sort { get; set; }
        public int ItemLevel { get; set; }
        public bool IsDeleted { get; set; }
        public int? ParentCategoryId { get; set; }
        public DateTime CreateDate { get; set; }
        public DateTime UpadteDate { get; set; }
        public virtual Category ParentCategory { get; set; }
        public virtual ICollection<Category> SubCategories { get; set; } = new HashSet<Category>();
        public virtual ICollection<Product> Products { get; set; } = new HashSet<Product>();

    }

    public class CategoryConfiguration : IEntityTypeConfiguration<Category>
    {
        public void Configure(EntityTypeBuilder<Category> builder)
        {
            builder.Property(p => p.Name).IsRequired().HasMaxLength(200);
            builder.Property(p => p.Slug).IsRequired().HasMaxLength(100);
            builder.HasOne(p => p.ParentCategory).WithMany(c => c.SubCategories).HasForeignKey(p => p.ParentCategoryId);
        }
    }
}
