using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Phoenix.Entities
{
    public class ProductComment : BaseEntity<int>
    {
        public string? Title { get; set; }
        public string? Text { get; set; }
        public string? IP { get; set; }
        public DateTime SendDate { get; set; }
        public bool Approved { get; set; }
        public bool Seen { get; set; }
        public int UserId { get; set; }
        public virtual User? User { get; set; }

        public int ProductId { get; set; }
        public virtual Product? Product { get; set; }

        public string? RoleComment { get; set; }

    }

    public class ProductCommentConfiguration : IEntityTypeConfiguration<ProductComment>
    {
        public void Configure(EntityTypeBuilder<ProductComment> builder)
        {
            builder.HasOne(p => p.Product).WithMany(c => c.ProductComments).HasForeignKey(p => p.ProductId);
            builder.HasOne(p => p.User).WithMany(c => c.ProductComments).HasForeignKey(p => p.UserId);
        }
    }
}
