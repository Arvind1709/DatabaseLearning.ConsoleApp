using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using DatabaseLearning.ConsoleApp.Helpers;

namespace DatabaseLearning.ConsoleApp.ADO.NET
{
    public class SelectExamples
    {
        public static void GetAllBrands()
        {
            using SqlConnection connection =
                new(ConfigurationHelper.ConnectionString);

            connection.Open();

            string query = @"SELECT brand_id, brand_name
                         FROM production.brands";

            using SqlCommand command = new(query, connection);

            using SqlDataReader reader = command.ExecuteReader();

            while (reader.Read())
            {
                Console.WriteLine($"{reader["brand_id"]} - {reader["brand_name"]}");
            }
        }
    }
}
