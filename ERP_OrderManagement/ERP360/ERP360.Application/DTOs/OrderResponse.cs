using System;
using System.Collections.Generic;
using System.Text;

namespace ERP360.Application.DTOs
{
    public class OrderResponse
    {
        public int Id { get; set; }

        public int CustomerId { get; set; }

        public decimal TotalAmount { get; set; }

        public string Status { get; set; } = string.Empty;

        public DateTime OrderDate { get; set; }

        public List<OrderItemResponse> Items { get; set; }
            = new();
    }
}
