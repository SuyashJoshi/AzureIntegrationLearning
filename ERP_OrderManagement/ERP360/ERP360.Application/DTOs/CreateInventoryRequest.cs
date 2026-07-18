using System;
using System.Collections.Generic;
using System.Text;

namespace ERP360.Application.DTOs
{
    public class CreateInventoryRequest
    {
        public int ProductId { get; set; }

        public int AvailableQuantity { get; set; }
    }
}
