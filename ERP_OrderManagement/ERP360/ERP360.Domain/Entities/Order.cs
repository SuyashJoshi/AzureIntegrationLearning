using ERP360.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace ERP360.Domain.Entities
{

    public class Order
    {
        public int Id { get; set; }

        public int CustomerId { get; set; }

        public decimal TotalAmount { get; set; }

        public OrderStatus Status { get; set; }

        public DateTime OrderDate { get; set; }

        public Customer Customer { get; set; } = null!;

        public ICollection<OrderItem> OrderItems { get; set; }
            = new List<OrderItem>();
    }

}
