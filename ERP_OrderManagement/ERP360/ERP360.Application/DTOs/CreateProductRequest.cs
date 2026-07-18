using System;
using System.Collections.Generic;
using System.Text;

namespace ERP360.Application.DTOs
{

    public class CreateProductRequest
    {
        public string ProductCode { get; set; } = string.Empty;

        public string Name { get; set; } = string.Empty;

        public decimal Price { get; set; }
    }

}
