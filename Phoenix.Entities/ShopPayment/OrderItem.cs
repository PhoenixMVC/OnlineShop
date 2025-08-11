using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;

namespace Phoenix.Entities
{
    public  class OrderItem : BaseEntity<long>
    {
        public long OrderId { get; set; }
        public virtual Order Order { get; set; }
        public int ProductId { get; set; }
        public virtual Product Product { get; set; }

        public int OptionValueId { get; set; }

        public string? PriceOption { get; set; }
        public string? OptionValueName { get; set; }
        public int PriceProduct { get; set; }
        public double DiscountPrice { get; set; }
        public string? DiscountName { get; set; }
        public int Count { get; set; }
        public DateTime InsertDate { get; set; }

        public bool IsDeleted { get; set; }
        public int OrderItemSituationId { get; set; }

        public virtual OrderItemSituation OrderItemSituations { get; set; }
    }

    public class OrderItemConfiguration : IEntityTypeConfiguration<OrderItem>
    {
        public void Configure(EntityTypeBuilder<OrderItem> builder)
        {

        }
    }
}
