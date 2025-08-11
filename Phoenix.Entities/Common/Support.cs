using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using System;


namespace Phoenix.Entities
{
    public class Support : BaseEntity<int>
    {
        public string? Name { get; set; }

        public string? Body { get; set; }

        public string? Email { get; set; }

        public string? Mobile { get; set; }

        public string? Subject { get; set; }

        public string? NumberOrder { get; set; }

        public bool IsSeen { get; set; }

        public bool IsAnswerd { get; set; }

        public DateTime SendDate { get; set; }

        public string? Answer { get; set; }
    }

    public class SupportConfiguration : IEntityTypeConfiguration<Support>
    {
        public void Configure(EntityTypeBuilder<Support> builder)
        {

        }
    }
}
