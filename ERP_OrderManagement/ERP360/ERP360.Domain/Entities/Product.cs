using System;
using System.Collections.Generic;
using System.Text;

namespace ERP360.Domain.Entities
{

    public class Product
    {
        public int Id { get; set; }

        public string ProductCode { get; set; } = string.Empty;

        public string Name { get; set; } = string.Empty;

        public decimal Price { get; set; }

        public bool IsActive { get; set; }
    }

}
