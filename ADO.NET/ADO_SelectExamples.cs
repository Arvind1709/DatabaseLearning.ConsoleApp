using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using DatabaseLearning.ConsoleApp.Helpers;

namespace DatabaseLearning.ConsoleApp.ADO.NET
{
    //"Server=.;Database=BikeStoreSampleDataBase;Trusted_Connection=True;TrustServerCertificate=True;"
    //Microsoft.EntityFrameworkCore.SqlServer
    public class ADO_SelectExamples
    {
        public static void GetAllBrands()
        {
            using SqlConnection connection = new(ConfigurationHelper.ConnectionString);

            connection.Open();

            //string query = @"SELECT brand_id, brand_name
            //             FROM production.brands";

            string query = @"SELECT
                            brand_id,
                            brand_name
                            FROM production.brands
                            WHERE brand_id = 1;";
            using SqlCommand command = new(query, connection);

            using SqlDataReader reader = command.ExecuteReader();

            while (reader.Read())
            {
                Console.WriteLine($"{reader["brand_id"]} - {reader["brand_name"]}");
                int id = reader.GetInt32(0);
                string name = reader.GetString(1);

                Console.WriteLine($"{id} - {name}");
            }
        }

        public static void GetBrandById(int brandId)
        {
            using SqlConnection connection =
                new(ConfigurationHelper.ConnectionString);

            connection.Open();

            string query = @"
            SELECT
            brand_id,
            brand_name
            FROM production.brands
            WHERE brand_id = @BrandId";

            using SqlCommand command = new(query, connection);

            command.Parameters.AddWithValue("@BrandId", brandId);

            using SqlDataReader reader = command.ExecuteReader();

            while (reader.Read())
            {
                Console.WriteLine(
                    $"{reader.GetInt32(0)} - {reader.GetString(1)}");
            }
        }
    }
}
