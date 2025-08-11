using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using System;


namespace Phoenix.Entities
{
    public class Contact
    {
        public int Id { get; set; }

        public string? Name { get; set; }

        public string? Body { get; set; }

        public string? Company { get; set; }

        public string? Email { get; set; }

        public string? Mobile { get; set; }
        public bool IsSeen { get; set; }

        public bool IsAnswerd { get; set; }

        public DateTime SendDate { get; set; }

        public string? Answer { get; set; }
    }

    public class ContactConfiguration : IEntityTypeConfiguration<Contact>
    {
        public void Configure(EntityTypeBuilder<Contact> builder)
        {

        }
    }
}
