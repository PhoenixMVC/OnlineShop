
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Phoenix.Entities
{
    public class Order : BaseEntity<long>
    {

        [MaxLength(20)]
        public string? Code { get; set; }
        public DateTime InsertDate { get; set; }
        public DateTime? DeleteDate { get; set; }

        public bool IsDeleted { get; set; }
        public DateTime? LastUpdateDate { get; set; }
        public bool IsCompleted { get; set; }
        public double ShippingAmount { get; set; }
        public double TotalAmount { get; set; }
        public double TotalAmountWithOff { get; set; }
        public double TotalDiscount { get; set; }

        public bool IsTax { get; set; }
        public Guid ClaimGuid { get; set; }
        public int? UserId { get; set; }
        public virtual User User { get; set; }
        public int? UserAddressId { get; set; }
        public virtual UserAddress UserAddress { get; set; }

        public virtual ICollection<OrderItem> OrderItems { get; set; } = new HashSet<OrderItem>();
        public virtual ICollection<OrderStatus> OrderStatuses { get; set; } = new HashSet<OrderStatus>();
        public virtual ICollection<ShopPayment> ShopPayments { get; set; } = new HashSet<ShopPayment>();

    }

    public class OrderConfiguration : IEntityTypeConfiguration<Order>
    {
        public void Configure(EntityTypeBuilder<Order> builder)
        {

        }
    }

}
