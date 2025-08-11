using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Phoenix.Entities
{
    public class Discount : BaseEntity<int>
    {

        //عنوانی که میخاییم نمایش بدیم به کاربر
        public string? Title { get; set; }

        //میزان تخفیف چقدر باشه مثلا اگه سیستم درصدی رو انتخاب کردیم مینویسیم 20 که میشه 20درصد 
        public int Value { get; set; }

        public bool IsDeleted { get; set; }

        public DateTime? StartDate { get; set; }

        public DateTime? EndDate { get; set; }

        public virtual ICollection<PriceDiscount> PriceDiscounts { get; set; } = new HashSet<PriceDiscount>();
    }

    public class DiscountConfiguration : IEntityTypeConfiguration<Discount>
    {
        public void Configure(EntityTypeBuilder<Discount> builder)
        {

            
        }
    }
}