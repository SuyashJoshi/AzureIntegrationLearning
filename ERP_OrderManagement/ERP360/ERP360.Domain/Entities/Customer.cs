using System;
using System.Collections.Generic;
using System.Text;

namespace ERP360.Domain.Entities
{

    public class Customer
    {
        public int Id { get; set; }

        public string CustomerCode { get; set; } = string.Empty;

        public string FirstName { get; set; } = string.Empty;

        public string LastName { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string PhoneNumber { get; set; } = string.Empty;

        public DateTime CreatedDate { get; set; }
    }

}
