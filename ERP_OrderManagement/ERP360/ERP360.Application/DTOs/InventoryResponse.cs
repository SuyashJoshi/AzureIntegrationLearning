using System;
using System.Collections.Generic;
using System.Text;

namespace ERP360.Application.DTOs
{
    public class InventoryResponse
    {
        public int Id { get; set; }

        public int ProductId { get; set; }

        public string ProductName { get; set; } = string.Empty;

        public int AvailableQuantity { get; set; }
    }
}
