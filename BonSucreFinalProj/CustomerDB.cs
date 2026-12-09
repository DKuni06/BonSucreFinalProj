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
        /// <summary>
        /// Grabs all data from the Customers table. Used to populate the Customers comboBox in main form
        /// </summary>
        /// <returns>Returns a list of all Customer data</returns>
        public static List<Customer> GetAllCustomers()
        {
            SqlConnection con =
                new SqlConnection("Data Source=localhost;Initial Catalog=BonSucre;Integrated Security=True;Connect Timeout=30;Encrypt=True;Trust Server Certificate=True;Application Intent=ReadWrite;Multi Subnet Failover=False;Command Timeout=30");

            SqlCommand insCustomer = new SqlCommand();
            insCustomer.Connection = con;
            insCustomer.CommandText = "SELECT * FROM Customers";

            con.Open();
            SqlDataReader reader = insCustomer.ExecuteReader();
            List<Customer> customers = new List<Customer>();
            while (reader.Read())
            {
                Customer cstmr = new Customer();
                cstmr.CustomerID = Convert.ToInt32(reader["CustomerId"]);
                cstmr.Name = reader["Name"].ToString();
                cstmr.Email = reader["Email"].ToString();
                cstmr.DateOfBirth = Convert.ToDateTime(reader["DateOfBirth"]);
                customers.Add(cstmr);
            }
            reader.Close();
            con.Close();
            return customers;
        }
    }
}
