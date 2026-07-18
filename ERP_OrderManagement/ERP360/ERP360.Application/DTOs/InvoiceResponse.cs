using System;
using System.Collections.Generic;
using System.Text;

namespace ERP360.Application.DTOs
{
    public class InvoiceResponse
    {
        public int Id { get; set; }

        public int OrderId { get; set; }

        public string InvoiceNumber { get; set; } = string.Empty;

        public decimal Amount { get; set; }

        public DateTime InvoiceDate { get; set; }
    }
}
