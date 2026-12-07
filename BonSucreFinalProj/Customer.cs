using System;
using System.Collections.Generic;
using System.Text;

namespace BonSucreFinalProj
{
    public class Customer
    {
        /// <summary>
        /// The identifier assigned to the customer in the database
        /// </summary>
        public int CustomerID { get; set; }
        /// <summary>
        /// Name of the Customer, First and last
        /// </summary>
        public string? Name { get; set; }
        /// <summary>
        /// Email of the customer
        /// </summary>
        public string? Email { get; set; }
        /// <summary>
        /// Birth date of the customer
        /// </summary>
        public DateTime DateOfBirth { get; set; }
    }
}
