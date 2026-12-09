using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Text;

namespace BonSucreFinalProj
{
    public class DessertDB
    {
        public static void AddDessert(Dessert dssrt)
        {
            SqlConnection con =
                new SqlConnection("Data Source=localhost;Initial Catalog=BonSucre;Integrated Security=True;Connect Timeout=30;Encrypt=True;Trust Server Certificate=True;Application Intent=ReadWrite;Multi Subnet Failover=False;Command Timeout=30");

            SqlCommand insDessert = new SqlCommand();
            insDessert.Connection = con;
            insDessert.CommandText = "INSERT INTO Desserts(DessertId, Name, Price, Category)" +
                "VALUES (@dessertId, @name, @price, @category)";

            insDessert.Parameters.AddWithValue("@dessertId", dssrt.DessertID);
            insDessert.Parameters.AddWithValue("@name", dssrt.Name);
            insDessert.Parameters.AddWithValue("@price", dssrt.Price);
            insDessert.Parameters.AddWithValue("@category", dssrt.Category);

            con.Open();
            insDessert.ExecuteNonQuery();
            con.Close();
        }

        public static List<Dessert> GetAllDesserts()
        {
            // Code to retrieve all desserts from the database
            return new List<Dessert>();
        }
    }
}
