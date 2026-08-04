using DatabaseLearning.ConsoleApp.Helpers;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DatabaseLearning.ConsoleApp.EntityFramework
{
    public class SqlDataAdapterExamples
    {
        public static void GetEmployees()
        {
            using SqlConnection connection = SqlServerDbHelper_Test_Learning.GetOpenConnection();

            string query = "SELECT * FROM dbo.EmployeePractice";

            SqlDataAdapter adapter =new SqlDataAdapter(query, connection);

            DataTable table = new DataTable();

            adapter.Fill(table);
            // know now many rows and columns are there in the table
            Console.WriteLine($"Rows : {table.Rows.Count}");
            Console.WriteLine($"Columns : {table.Columns.Count}");

            // print the column names and data
            foreach (DataColumn column in table.Columns)
            {
                Console.WriteLine(column.ColumnName);
            }
            // print the data in the table
            foreach (DataRow row in table.Rows)
            {
                Console.WriteLine(
                    $"{row["EmployeeId"]} - " +
                    $"{row["EmployeeName"]} - " +
                    $"{row["Salary"]}");
            }
        }
    }
}
