using Microsoft.Data.SqlClient;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DatabaseLearning.ConsoleApp.Helpers
{
    public static class SqlServerDbHelper_Test_Learning
    {
        public static SqlConnection GetOpenConnection()
        {
            SqlConnection connection = new SqlConnection(ConfigurationHelper.ConnectionString);

            connection.Open();

            return connection;
        }
        public static SqlCommand CreateCommand(string query, SqlConnection connection)
        {
            return new SqlCommand(query, connection);
        }
        public static T ExecuteScalar<T>(string query)
        {
            using SqlConnection connection = GetOpenConnection();
            using SqlCommand command = CreateCommand(query, connection);
            object? result = command.ExecuteScalar();
            if (result == null || result == DBNull.Value)
            {
                return default!;
            }

            return (T)result!;
        }
        public static int ExecuteNonQuery(string query)
        {
            using SqlConnection connection = GetOpenConnection();
            using SqlCommand command = CreateCommand(query, connection);

            return command.ExecuteNonQuery();
        }

        public static int ExecuteNonQuery(string query, Dictionary<string, object> parameters)
        {
            using SqlConnection connection = GetOpenConnection();
            using SqlCommand command = CreateCommand(query, connection);

            foreach (var parameter in parameters)
            {
                command.Parameters.AddWithValue(parameter.Key, parameter.Value);
            }


            return command.ExecuteNonQuery();
        }

        public static void GetAllEmployees()
        {
            using SqlConnection connection = SqlServerDbHelper_Test_Learning.GetOpenConnection();

            using SqlCommand command = SqlServerDbHelper_Test_Learning.CreateCommand(
                "SELECT * FROM dbo.EmployeePractice",
                connection);

            using SqlDataReader reader = command.ExecuteReader();

            while (reader.Read())
            {
                int employeeId = reader.GetInt32(0);
                string employeeName = reader.GetString(1);
                decimal salary = reader.GetDecimal(2);

                Console.WriteLine("Reading one row...");
                Console.WriteLine($"{reader["EmployeeId"]} - " + $"{reader["EmployeeName"]} - " + $"{reader["Salary"]}");
                Console.WriteLine($"{employeeId} - {employeeName} - {salary}");
            }
        }

        public static void DataTableExample()
        {
            //using SqlConnection connection = SqlServerDbHelper.GetOpenConnection();
            //using SqlCommand command = SqlServerDbHelper.CreateCommand(
            //    "SELECT * FROM dbo.EmployeePractice",
            //    connection);
            //using SqlDataReader reader = command.ExecuteReader();
            //var dataTable = new System.Data.DataTable();
            //dataTable.Load(reader);
            //foreach (System.Data.DataRow row in dataTable.Rows)
            //{
            //    int employeeId = (int)row["EmployeeId"];
            //    string employeeName = (string)row["EmployeeName"];
            //    decimal salary = (decimal)row["Salary"];
            //    Console.WriteLine($"{employeeId} - {employeeName} - {salary}");
            //}

            DataTable table = new DataTable("Employees");

            // Add columns
            table.Columns.Add("EmployeeId", typeof(int));
            table.Columns.Add("EmployeeName", typeof(string));
            table.Columns.Add("Salary", typeof(decimal));

            // Add rows
            table.Rows.Add(1, "Arvind", 50000m);
            table.Rows.Add(2, "Rahul", 80000m);
            table.Rows.Add(3, "Amit", 70000m);

            // Read rows
            foreach (DataRow row in table.Rows)
            {
                Console.WriteLine($"{row["EmployeeId"]} - {row["EmployeeName"]} - {row["Salary"]}");
            }

        }
    }
}
