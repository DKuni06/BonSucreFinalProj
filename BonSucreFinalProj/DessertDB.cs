using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Text;

namespace BonSucreFinalProj
{
    public class DessertDB
    {
        /// <summary>
        /// Adds a Dessert to the database
        /// </summary>
        /// <param name="dssrt">the name of the dessert</param>
        public static void AddDessert(Dessert dssrt)
        {
            /*
            To my understanding this method is useless.
            The user will choose from the desserts already in the database, therefore this method should not exist.
            */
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
        /// <summary>
        /// Grabs all data from the desserts table. Used to populate the desserts comboBox in main form
        /// </summary>
        /// <returns>Returns a list of all Dessert data</returns>
        public static List<Dessert> GetAllDesserts()
        {
            SqlConnection con =
                new SqlConnection("Data Source=localhost;Initial Catalog=BonSucre;Integrated Security=True;Connect Timeout=30;Encrypt=True;Trust Server Certificate=True;Application Intent=ReadWrite;Multi Subnet Failover=False;Command Timeout=30");

            SqlCommand insDessert = new SqlCommand();
            insDessert.Connection = con;
            insDessert.CommandText = "SELECT * FROM Desserts";

            con.Open();
            SqlDataReader reader = insDessert.ExecuteReader();
            List<Dessert> desserts = new List<Dessert>();
            while (reader.Read())
            {
                Dessert dssrt = new Dessert();
                dssrt.DessertID = Convert.ToInt32(reader["DessertId"]);
                dssrt.Name = reader["Name"].ToString();
                dssrt.Price = Convert.ToDouble(reader["Price"]);
                dssrt.Category = reader["Category"].ToString();
                desserts.Add(dssrt);
            }
            reader.Close();
            con.Close();
            return desserts;
        }
    }
}
