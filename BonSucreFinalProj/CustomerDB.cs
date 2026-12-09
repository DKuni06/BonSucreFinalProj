using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Text;

namespace BonSucreFinalProj
{
    public static class CustomerDB
    {
        /// <summary>
        /// Adds a customer to the database
        /// </summary>
        /// <param name="customer">Name of customer that is added</param>
        public static void AddCustomer(Customer cstmr)
        {
            SqlConnection con = 
                new SqlConnection("Data Source=localhost;Initial Catalog=BonSucre;Integrated Security=True;Connect Timeout=30;Encrypt=True;Trust Server Certificate=True;Application Intent=ReadWrite;Multi Subnet Failover=False;Command Timeout=30");
            
            SqlCommand insCustomer = new SqlCommand();
            insCustomer.Connection = con;
            insCustomer.CommandText = "INSERT INTO Customers(Name, Email, DateOfBirth)" +
                "VALUES (@name, @email, @dateOfBirth)";

            insCustomer.Parameters.AddWithValue("@name", cstmr.Name);
            insCustomer.Parameters.AddWithValue("@email", cstmr.Email);
            insCustomer.Parameters.AddWithValue("@dateOfBirth", cstmr.DateOfBirth);
            
            con.Open();
            insCustomer.ExecuteNonQuery();
            con.Close();
        }

        public static List<Customer> GetAllCustomers()
        {
            // Code to retrieve all customers from the database
            return new List<Customer>();
        }
    }
}
