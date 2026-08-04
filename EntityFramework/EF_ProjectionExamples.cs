using DatabaseLearning.ConsoleApp.Data;
using DatabaseLearning.ConsoleApp.ModelsDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DatabaseLearning.ConsoleApp.EntityFramework
{
    public static class EF_ProjectionExamples
    {
        public static void GetProductNames(BikeStoreContext context)
        {
            var productNames = context.Products
                                      .Select(p => p.ProductName)
                                      .ToList();

            var productNames1 = context.Products
                                      .Select(p => new ProductDto
                                      {
                                          ProductName = p.ProductName
                                      })
                                      .ToList();

            foreach (var name in productNames)
            {
                Console.WriteLine(name);
            }
        }

        public static void GetBrandsUsingDto(BikeStoreContext context)
        {
            var brands = context.Brands
                                .Select(b => new BrandDto
                                {
                                    BrandId = b.BrandId,
                                    BrandName = b.BrandName
                                })
                                .ToList();

            foreach (var brand in brands)
            {
                Console.WriteLine($"{brand.BrandId} - {brand.BrandName}");
            }
        }

        public static object GetProducts1(BikeStoreContext context)
        {
            return context.Products
                          .Select(p => new
                          {
                              p.ProductId,
                              p.ProductName
                          })
                          .ToList();
        }

        public static List<ProductDto> GetProducts(BikeStoreContext context)
        {
            return context.Products
                  .Select(p => new ProductDto
                  {
                      ProductId = p.ProductId,
                      ProductName = p.ProductName
                  })
                  .ToList();
        }
    }
}
