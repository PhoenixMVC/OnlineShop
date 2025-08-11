using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Phoenix.Entities
{
    public class Option : BaseEntity<int>
    {
        public string? Name { get; set; }
        public string? Description { get; set; }
        
        public DateTime CreateDate { get; set; }
        public DateTime UpdateDate { get; set; }
        public bool IsDeleted { get; set; }
        public virtual ICollection<OptionValue> OptionValues { get; set; } = new HashSet<OptionValue>();

    }
  
    public class OptionConfiguration : IEntityTypeConfiguration<Option>
    {
        public void Configure(EntityTypeBuilder<Option> builder)
        {

        }
    }
}
