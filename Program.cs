using System.Data.SqlClient;
using DatabaseLearning.ConsoleApp.Helpers;
using Microsoft.Data.SqlClient;
using DatabaseLearning.ConsoleApp.Data;
using DatabaseLearning.ConsoleApp.Helpers;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

using DatabaseLearning.ConsoleApp.ADO.NET; //it is used to call ado.net
using DatabaseLearning.ConsoleApp.EntityFramework; //it is used to call entity framework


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

Console.WriteLine("===== Dependency Injection  =====");
var services = new ServiceCollection();

//services.AddDbContext<BikeStoreContext>(options =>options.UseSqlServer(ConfigurationHelper.ConnectionString));

services.AddDbContext<BikeStoreContext>(options =>options
        .UseSqlServer(ConfigurationHelper.ConnectionString)
        .LogTo(Console.WriteLine)
        .EnableSensitiveDataLogging());

var serviceProvider = services.BuildServiceProvider();

var context = serviceProvider.GetRequiredService<BikeStoreContext>();

Console.WriteLine("===== EF Core SELECT Example =====");


Console.WriteLine("===== BikeStore Database Learning =====");



//using SqlConnection connection = SqlServerDbHelper.GetOpenConnection();

//Console.WriteLine($"State of connection is  {connection.State} ..");

//var connection =  SqlServerDbHelper.GetOpenConnection();

// var command = SqlServerDbHelper.CreateCommand( "SELECT COUNT(*) FROM production.products",connection);

//var result = command.ExecuteScalar();



//Console.WriteLine(command.CommandText);
//Console.WriteLine(command.Connection?.State);
//Console.WriteLine($"what it return by command.ExecuteScalar {result?.GetType().Name}..");
//Console.WriteLine($"Total Products Count is {result} ..");


//var result1 = SqlServerDbHelper.ExecuteScalar<int>("SELECT COUNT(*) FROM production.products");
//Console.WriteLine($"result 1 for ExecuteScalar : {result1}");


//var result2 =  SqlServerDbHelper.ExecuteScalar<decimal>("SELECT MAX(list_price) FROM production.products");
//Console.WriteLine($"result 2 for ExecuteScalar{result2}");

//var result3 =  SqlServerDbHelper.ExecuteScalar<string>("SELECT TOP 1 brand_name FROM production.brands");
//Console.WriteLine($"result 3 for ExecuteScalar : {result3}");

//var result = SqlServerDbHelper.ExecuteScalar<object>(
//    "SELECT NULL");

//Console.WriteLine($" result is : {result}..");
////Console.WriteLine($" result.GetType().FullName is : { result.GetType().FullName}..");


//var value1 = SqlServerDbHelper.ExecuteScalar<int>("SELECT NULL");
//Console.WriteLine($" result is : {value1}..");
////Console.WriteLine($" result.GetType().FullName is : {value1.GetType().FullName}..");

//var value2 = SqlServerDbHelper.ExecuteScalar<string>("SELECT NULL");
//Console.WriteLine($" result is : {value2}..");
////Console.WriteLine($" result.GetType().FullName is : {value2.GetType().FullName}..");

//string query = @"
//UPDATE dbo.EmployeePractice
//SET Salary = 65000
//WHERE EmployeeId = 2";

//int rowsAffected = SqlServerDbHelper.ExecuteNonQuery(query);

//Console.WriteLine($"Rows affected : {rowsAffected}");



//int employeeId = 2;
//decimal salary = 75000;

//string query = @"
//UPDATE dbo.EmployeePractice
//SET Salary = @Salary
//WHERE EmployeeId = @EmployeeId";
//var parameters = new Dictionary<string, object>
//{
//    { "@Salary", 80000 },
//    { "@EmployeeId", 2 }
//};
////int rowsAffected = SqlServerDbHelper.ExecuteNonQuery(query);
//int rowsAffected = SqlServerDbHelper.ExecuteNonQuery(query, parameters);

//Console.WriteLine($"Rows affected: {rowsAffected}");

//Console.WriteLine($"Rows Affected: {rowsAffected}");

// SqlServerDbHelper_Test_Learning.DataTableExample();

//EF_FilteringExamples.GetBrandUsingWhere(context, 3);

Console.WriteLine("----------------");

//EF_FilteringExamples.GetBrandUsingWhere(context, 100);
EF_ProjectionExamples.GetBrandsUsingDto(context);
