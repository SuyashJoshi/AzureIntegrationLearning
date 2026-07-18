using System;
using System.Collections.Generic;
using System.Text;

namespace ERP360.Domain.Entities
{

    public class Inventory
    {
        public int Id { get; set; }

        public int ProductId { get; set; }

        public int AvailableQuantity { get; set; }

        public Product Product { get; set; } = null!;
    }

}
