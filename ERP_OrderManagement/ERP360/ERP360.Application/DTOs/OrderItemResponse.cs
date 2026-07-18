using System;
using System.Collections.Generic;
using System.Text;

namespace ERP360.Application.DTOs
{
    public class OrderItemResponse
    {
        public int ProductId { get; set; }

        public string ProductName { get; set; } = string.Empty;

        public int Quantity { get; set; }

        public decimal UnitPrice { get; set; }
    }
}
