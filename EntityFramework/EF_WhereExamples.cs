using DatabaseLearning.ConsoleApp.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Reflection.PortableExecutable;
using System.Text;
using System.Threading.Tasks;

namespace DatabaseLearning.ConsoleApp.EntityFramework
{
    public static class EF_WhereExamples
    {
        public static void GetBrandUsingWhere(BikeStoreContext context, int id)
        {
            var brands = context.Brands;
            var brandsList = brands
                .Where(b => b.BrandId == id)
                .ToList();
            foreach (var brand in brandsList)
            {
                Console.WriteLine($"{brand.BrandId} - {brand.BrandName}");
            }
        }

        public static void GetBrandUsingFirst(BikeStoreContext context, int id)
        {
            var brands = context.Brands;
            var brand = brands
                .First(b => b.BrandId == id);
            Console.WriteLine($"{brand.BrandId} - {brand.BrandName}");

            //What happens if

            //id = 100;

            //?

            //Answer:

            //InvalidOperationException

            //Sequence contains no matching element
        }
        public static void GetBrandUsingFirstOrDefault(BikeStoreContext context, int id)
        {
            var brands = context.Brands;
            var brand = brands
                .FirstOrDefault(b => b.BrandId == id);
            if (brand != null)
            {
                Console.WriteLine($"{brand.BrandId} - {brand.BrandName}");
            }
            else
            {
                Console.WriteLine($"Brand with ID {id} not found.");
            }
        }

        public static void GetBrandUsingSingle(BikeStoreContext context, int id)
        {
            var brands = context.Brands;
            var brand = brands
                .Single(b => b.BrandId == id);
            Console.WriteLine($"{brand.BrandId} - {brand.BrandName}");
        }

        public static void GetBrandUsingSingleOrDefault(BikeStoreContext context, int id)
        {
            var brands = context.Brands;
            var brand = brands
                .SingleOrDefault(b => b.BrandId == id);
            if (brand != null)
            {
                Console.WriteLine($"{brand.BrandId} - {brand.BrandName}");
            }
            else
            {
                Console.WriteLine($"Brand with ID {id} not found.");
            }
        }
        public static void GetBrandUsingFind(BikeStoreContext context, int id)
        {
            var brand = context.Brands.Find(id);

            Console.WriteLine($"{brand?.BrandId} - {brand?.BrandName}");
        }
    }
}

