using System;
using System.Collections.Generic;
using System.Text;

namespace ERP360.Application.DTOs
{

    public class OrderItemRequest
    {
        public int ProductId { get; set; }

        public int Quantity { get; set; }
    }

}
