using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Text;

namespace BonSucreFinalProj
{
    public class ReviewDB
    {
        /// <summary>
        /// Opens connection to DB and adds required data into the Reviews table
        /// </summary>
        /// <param name="review">The individual review</param>
        public static void AddReview(Review review)
        {
            SqlConnection con =
                new SqlConnection("Data Source=localhost;Initial Catalog=BonSucre;Integrated Security=True;Connect Timeout=30;Encrypt=True;Trust Server Certificate=True;Application Intent=ReadWrite;Multi Subnet Failover=False;Command Timeout=30");

            SqlCommand insReview = new SqlCommand();
            insReview.Connection = con;
            insReview.CommandText = "INSERT INTO Reviews(CustomerId, DessertId,Score, Date)" +
                "VALUES (@customerId, @dessertId, @score, @date)";

            insReview.Parameters.AddWithValue("@customerId", review.CustomerID);
            insReview.Parameters.AddWithValue("@dessertId", review.DessertID);
            insReview.Parameters.AddWithValue("@score", review.Score);
            insReview.Parameters.AddWithValue("@date", DateTime.Now);

            con.Open();
            insReview.ExecuteNonQuery();
            con.Close();
        }
    }
}
