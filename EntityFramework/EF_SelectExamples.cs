using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DatabaseLearning.ConsoleApp.Data;
using DatabaseLearning.ConsoleApp.ModelsDTO;

namespace DatabaseLearning.ConsoleApp.EntityFramework
{
    public static class EF_SelectExamples
    {
        public static void GetAllBrands(BikeStoreContext context)
        {
            // var brands = context.Brands.ToList();
            var brands = context.Brands
                   .Where(b => b.BrandId == 1)
                   .ToList();

            foreach (var brand in brands)
            {
                Console.WriteLine($"{brand.BrandId} - {brand.BrandName}");
            }
        }

        public static void GetAllProducts(BikeStoreContext context)
        {
            var products = context.Products.ToList();
            foreach (var product in products)
            {
                Console.WriteLine($"{product.ProductId} - {product.ProductName} - {product.ListPrice}");
            }
        }
        public static void GetProductNames(BikeStoreContext context)
        {
            var productNames = context.Products
                .Select(p => p.ProductName)
                .ToList();
            foreach (var productName in productNames)
            {
                Console.WriteLine(productName);
            }
        }

        public static void GetProductNameAndPrice(BikeStoreContext context)
        {
            //var products = context.Products.Select(p => p.ProductName && p.ListPrice).ToList();
            var products = context.Products
                .Select(p => new { p.ProductName, p.ListPrice })
                .ToList();
            foreach (var product in products)
            {
                Console.WriteLine($"{product.ProductName} - {product.ListPrice}");
            }
        }

        public static void GetProductsUsingDto(BikeStoreContext context)
        {
            //var products = context.Products
            //    .Select(p => new ProductDto
            //    {
            //        ProductId = p.ProductId,
            //        ProductName = p.ProductName,
            //        ListPrice = p.ListPrice
            //    });
            var products = context.Products
                .Select(p => new ProductDto
                {
                    ProductId = p.ProductId,
                    ProductName = p.ProductName,
                    ListPrice = p.ListPrice
                }).ToList();
            foreach (var product in products)
            {
                Console.WriteLine($"{product.ProductId} - {product.ProductName} - {product.ListPrice}");
            }
        }

    }
}
