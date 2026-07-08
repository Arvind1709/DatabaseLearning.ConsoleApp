using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DatabaseLearning.ConsoleApp.Data;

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
    }
}
