using System.Data.SqlClient;
using DatabaseLearning.ConsoleApp.Helpers;
using Microsoft.Data.SqlClient;

// See https://aka.ms/new-console-template for more information
//Console.WriteLine("Hello, World!");


//internal class Program
//{
//    private static void Main(string[] args)
//    {
//        Console.WriteLine("Hello, World!");


//        string connectionString = ConfigurationHelper.ConnectionString;

//        using SqlConnection connection = new(connectionString);

//        connection.Open();

//        Console.WriteLine("Connection Successful!");

//        connection.Close();
//    }
//}

using DatabaseLearning.ConsoleApp.ADO.NET;

Console.WriteLine("===== BikeStore Database Learning =====");

SelectExamples.GetAllBrands();