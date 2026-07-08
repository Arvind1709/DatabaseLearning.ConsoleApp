using System.Data.SqlClient;
using DatabaseLearning.ConsoleApp.Helpers;
using Microsoft.Data.SqlClient;
using DatabaseLearning.ConsoleApp.Data;
using DatabaseLearning.ConsoleApp.Helpers;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

using DatabaseLearning.ConsoleApp.ADO.NET; //it is used to call ado.net
using DatabaseLearning.ConsoleApp.EntityFramework; //it is used to call entity framework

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

//ADO_SelectExamples.GetAllBrands();

//EF_SelectExamples.GetAllBrands(context);

//EF_WhereExamples.GetBrandUsingWhere(context,4);
//EF_WhereExamples.GetBrandUsingFirst(context, 4);
//EF_WhereExamples.GetBrandUsingFirstOrDefault(context, 4);
//EF_WhereExamples.GetBrandUsingSingle(context, 4);
//EF_WhereExamples.GetBrandUsingSingleOrDefault(context, 4);
//EF_WhereExamples.GetBrandUsingFind(context, 4);

DeferredExecutionExamples.Demo(context);