using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Phoenix.Entities
{
    public class OptionValue : BaseEntity<int>
    {
        public string? Value { get; set; }
        public string? Description { get; set; }
        public DateTime CreateDate { get; set; }
        public DateTime UpdateDate { get; set; }
        public bool IsDeleted { get; set; }
        public int OptionId { get; set; }
        public virtual Option? Option { get; set; }

        public virtual ICollection<Price> Prices { get; set; } = new HashSet<Price>();

    }
  
    public class OptionValueConfiguration : IEntityTypeConfiguration<OptionValue>
    {
        public void Configure(EntityTypeBuilder<OptionValue> builder)
        {

        }
    }
}