using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.IO;
using Microsoft.Data.SqlClient;
using System.IO;
using Review4.Review4;

namespace Review4
{
    public class Program
    {
        public static void Main(string[] args)
        {
            string connectionString =
                "Server=localhost\\SQLEXPRESS;Database=UserDb;Trusted_Connection=True;TrustServerCertificate=True";

            
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                string insertQuery = @"INSERT INTO Users
                                       (FirstName, LastName, Email, Password)
                                       VALUES (@FirstName, @LastName, @Email, @Password)";

                using (SqlCommand cmd = new SqlCommand(insertQuery, conn))
                {
                    cmd.Parameters.AddWithValue("@FirstName", "Gaurav");
                    cmd.Parameters.AddWithValue("@LastName", "Mishra");
                    cmd.Parameters.AddWithValue("@Email", "gaurav@gmail.com");
                    cmd.Parameters.AddWithValue("@Password", "1234");

                    cmd.ExecuteNonQuery();
                }
            }

            
            List<User> users = new List<User>();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                string selectQuery = "SELECT Id, FirstName, LastName, Email FROM Users";

                using (SqlCommand cmd = new SqlCommand(selectQuery, conn))
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        users.Add(new User
                        {
                            Id = Convert.ToInt32(reader["Id"]),
                            FirstName = reader["FirstName"].ToString(),
                            LastName = reader["LastName"].ToString(),
                            Email = reader["Email"].ToString()
                        });
                    }
                }
            }

            
            string csvPath = @"D:\.Net_project\review4\users.csv";

            using (StreamWriter writer = new StreamWriter(csvPath))
            {
                writer.WriteLine("Id,FirstName,LastName,Email");

                foreach (User user in users)
                {
                    writer.WriteLine($"{user.Id},{user.FirstName},{user.LastName},{user.Email}");
                }
            }

            Console.WriteLine("CSV file generated successfully");

            
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                string updateQuery = @"UPDATE Users SET Email = @Email WHERE Id = @Id";

                using (SqlCommand cmd = new SqlCommand(updateQuery, conn))
                {
                    cmd.Parameters.AddWithValue("@Email", "updated@gmail.com");
                    cmd.Parameters.AddWithValue("@Id", 1);
                    cmd.ExecuteNonQuery();
                }
            }
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                new SqlCommand("DELETE FROM Users", conn).ExecuteNonQuery();
            }



        }
    }
}
