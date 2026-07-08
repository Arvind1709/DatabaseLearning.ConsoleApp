using DatabaseLearning.ConsoleApp.Data;
using DatabaseLearning.ConsoleApp.Data;
using DatabaseLearning.ConsoleApp.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DatabaseLearning.ConsoleApp.EntityFramework
{
    public static class DeferredExecutionExamples
    {
        public static void Demo_with_error(BikeStoreContext context)
        {
            Console.WriteLine("Step 1");

            var query = context.Products;

            Console.WriteLine("Step 2");

            //query = query.Where(p => p.BrandId == 3);

            Console.WriteLine("Step 3");

            //query = query.OrderBy(p => p.ProductName);

            Console.WriteLine("Step 4");

            var products = query.ToList();

            Console.WriteLine("Step 5");

            foreach (var product in products)
            {
                Console.WriteLine(product.ProductName);
            }
        }

        public static void Demo(BikeStoreContext context)
        {
            Console.WriteLine("Step 1");

            IQueryable<Product> query = context.Products;

            Console.WriteLine("Step 2");

            query = query.Where(p => p.BrandId == 3);

            Console.WriteLine("Step 3");

            query = query.OrderBy(p => p.ProductName);

            Console.WriteLine("Step 4");

            var products = query.ToList();

            Console.WriteLine("Step 5");

            foreach (var product in products)
            {
                Console.WriteLine(product.ProductName);
            }
        }
    }
}
