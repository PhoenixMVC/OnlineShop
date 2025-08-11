using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using System;

namespace Phoenix.Entities
{
    public class LoginHistory : BaseEntity<int>
    {
        public int UserId { get; set; }
        public string? IP { get; set; }
        public DateTimeOffset LoginDate { get; set; }
        public bool Successed { get; set; }

    }
    public class LoginHistoryConfiguration : IEntityTypeConfiguration<LoginHistory>
    {
        public void Configure(EntityTypeBuilder<LoginHistory> builder)
        {

        }
    }
}