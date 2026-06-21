using EmployeeManagement.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Runtime;
using System.Text;

namespace EmployeeManagement.Domain.Entities
{
    public class Address
    {
        // Core fields
        public required string AddressLine1 { get; set; }   // House number + street
        public string? AddressLine2 { get; set; }   // Apartment, suite, unit (optional)
        public required string City { get; set; }
        public required string County { get; set; }          // State/Province/County depending on country
        public required string PostalCode { get; set; }      // Zip/Postcode
        public required string Country { get; set; }

        // Optional but common
        public string? Region { get; set; }          // District or area
        public bool IsPrimary { get; set; }         // If user has multiple addresses
        public AddressType Type { get; set; }
    }
}
