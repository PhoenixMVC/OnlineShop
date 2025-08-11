using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;
using System;

namespace Phoenix.Entities
{
    public class ShopPayment : BaseEntity<long>
    {
        public long OrderId { get; set; }
        public virtual Order Order { get; set; }
        public DateTimeOffset RequestDate { get; set; }

        public DateTimeOffset? PayDate { get; set; }

        public bool Completed { get; set; }

        /// <summary>
        /// مبلغ واریزی به ریال
        /// </summary>
        public double Amount { get; set; }

        /// <summary>
        /// شناسه درخواست پرداخت که از طرف بانک به ما داده میشود، در مرحله اول برای درخواست پرداخت صادر میشود
        /// </summary>
        public string? RequestId { get; set; }

        /// <summary>
        /// شناسه تراکنش که بعد از پرداخت بانک به ما میدهد، با کمک این پارامتر و شناسه درخواست میتوانیم صحت تراکنش را بررسی کنیم
        /// </summary>
        public long? TransactionId { get; set; }

        public int StatusCode { get; set; }

    }
    public class ShopPaymentConfiguration : IEntityTypeConfiguration<ShopPayment>
    {
        public void Configure(EntityTypeBuilder<ShopPayment> builder)
        {

        }
    }
}
