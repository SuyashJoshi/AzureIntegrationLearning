using System;
using System.Collections.Generic;
using System.Text;

namespace ERP360.Application.DTOs
{

    public class CreateOrderRequest
    {
        public int CustomerId { get; set; }

        public List<OrderItemRequest> Items { get; set; }
            = new();
    }

}
