using DatabaseLearning.ConsoleApp.Data;
using DatabaseLearning.ConsoleApp.ModelsDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DatabaseLearning.ConsoleApp.EntityFramework
{
    internal class EF_SortingExamples
    {
        public static void GetBrandsOrderByName(BikeStoreContext context)
        {
            var brands = context.Brands
                                .OrderBy(b => b.BrandName)
                                .ToList();

            foreach (var brand in brands)
            {
                Console.WriteLine($"{brand.BrandId} - {brand.BrandName}");
            }
        }
        public static void GetProductsByPriceDescending(BikeStoreContext context)
        {
            var products = context.Products
                                  .OrderByDescending(p => p.ListPrice)
                                  .Take(10)
                                  .ToList();

            foreach (var product in products)
            {
                Console.WriteLine($"{product.ProductName} - {product.ListPrice}");
            }
        }

        public static void GetProductsOrderByBrandThenPrice(BikeStoreContext context)
        {
            var products = context.Products
                                  .OrderBy(p => p.BrandId)
                                  .ThenBy(p => p.ListPrice)
                                  .ToList();

            foreach (var product in products)
            {
                Console.WriteLine(
                    $"{product.BrandId} - " +
                    $"{product.ProductName} - " +
                    $"{product.ListPrice}");
            }
        }
        public static void GetProductsOrderByBrandThenPriceDesc(BikeStoreContext context)
        {
            var products = context.Products
                                  .OrderBy(p => p.BrandId)
                                  .ThenByDescending(p => p.ListPrice)
                                  .ToList();

            foreach (var product in products)
            {
                Console.WriteLine(
                    $"{product.BrandId} - " +
                    $"{product.ProductName} - " +
                    $"{product.ListPrice}");
            }
        }

        public static void GetTop5Brands(BikeStoreContext context)
        {
            var brands = context.Brands
                                .Take(5)
                                .ToList();

            foreach (var brand in brands)
            {
                Console.WriteLine($"{brand.BrandId} - {brand.BrandName}");
            }
        }

        public static void GetTop5ExpensiveProducts(BikeStoreContext context)
        {
            var products = context.Products
                                  .OrderByDescending(p => p.ListPrice)
                                  .Take(5)
                                  .ToList();

            foreach (var product in products)
            {
                Console.WriteLine($"{product.ProductName} - {product.ListPrice}");
            }
        }

        public static void GetTop10Products(BikeStoreContext context)
        {
            var products = context.Products
                                  .Take(10)
                                  .ToList();

            foreach (var product in products)
            {
                Console.WriteLine($"{product.ProductId} - {product.ProductName}");
            }
        }

        public static void GetTop10ProductsByPrice(BikeStoreContext context)
        {
            var products = context.Products
                                  .OrderByDescending(p => p.ListPrice)
                                  .Take(10)
                                  .ToList();

            foreach (var product in products)
            {
                Console.WriteLine($"{product.ProductName} - {product.ListPrice}");
            }
        }

        public static void GetProductsByPage(
        BikeStoreContext context,
    int pageNumber,
    int pageSize)
        {
            var products = context.Products
                                  .OrderBy(p => p.ProductId)
                                  .Skip((pageNumber - 1) * pageSize)
                                  .Take(pageSize)
                                  .Select(p => new ProductDto
                                  {
                                      ProductId = p.ProductId,
                                      ProductName = p.ProductName
                                  })
                                  .ToList();

            foreach (var product in products)
            {
                Console.WriteLine($"{product.ProductId} - {product.ProductName}");
            }
        }
    }
}
