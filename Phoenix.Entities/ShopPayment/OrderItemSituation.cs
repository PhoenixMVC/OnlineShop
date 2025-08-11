using System.Collections.Generic;

namespace Phoenix.Entities
{
    public class OrderItemSituation : BaseEntity<int>
    {
        public string? Description { get; set; }

        public virtual ICollection<OrderItem> OrderItems { get; set; } = new HashSet<OrderItem>();

    }
}