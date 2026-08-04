using DatabaseLearning.ConsoleApp.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DatabaseLearning.ConsoleApp.EntityFramework
{
    public class EF_FilteringExamples
    {
        public static void GetAllBrands(BikeStoreContext context)
        {
            var brands = context.Brands.ToList();

            foreach (var brand in brands)
            {
                Console.WriteLine($"{brand.BrandId} - {brand.BrandName}");
            }
        }

        public static void GetBrandUsingWhere(BikeStoreContext context, int id)
        {
            var brands = context.Brands.Where(b => b.BrandId == id).ToList();

            foreach (var brand in brands)
            {
                Console.WriteLine($"{brand.BrandId} - {brand.BrandName}");
            }
        }
        public static void GetBrandUsingFirst(BikeStoreContext context, int id)
        {
            var brand = context.Brands.First(b => b.BrandId == id);

            Console.WriteLine($"{brand.BrandId} - {brand.BrandName}");
        }

        public static void GetBrandUsingFirstOrDefault(BikeStoreContext context, int id)
        {
            var brand = context.Brands.FirstOrDefault(b => b.BrandId == id);

            if (brand != null)
            {
                Console.WriteLine($"{brand.BrandId} - {brand.BrandName}");
            }
            else
            {
                Console.WriteLine($"Brand with Id {id} not found.");
            }
        }
        public static void GetBrandUsingSingle(BikeStoreContext context, int id)
        {
            var brand = context.Brands.Single(b => b.BrandId == id);

            Console.WriteLine($"{brand.BrandId} - {brand.BrandName}");
        }


        public static void GetBrandUsingSingleOrDefault(BikeStoreContext context, int id)
        {
            var brand = context.Brands
                               .SingleOrDefault(b => b.BrandId == id);

            if (brand != null)
            {
                Console.WriteLine($"{brand.BrandId} - {brand.BrandName}");
            }
            else
            {
                Console.WriteLine($"Brand with Id {id} was not found.");
            }
        }

        public static void GetBrandUsingSingleOrDefault1(BikeStoreContext context, int id)
        {
            try
            {
                var brand = context.Brands
                                   .SingleOrDefault(b => b.BrandId == id);

                if (brand != null)
                {
                    Console.WriteLine($"{brand.BrandId} - {brand.BrandName}");
                }
                else
                {
                    Console.WriteLine($"Brand with Id {id} was not found.");
                }
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

        public static void GetBrandUsingFind(BikeStoreContext context, int id)
        {
            var brand = context.Brands.Find(id);

            var brand1 = context.Brands.Find(3);

            var brand2 = context.Brands.Find(3);

            if (brand != null)
            {
                Console.WriteLine($"{brand.BrandId} - {brand.BrandName}");
            }
            else
            {
                Console.WriteLine($"Brand with Id {id} was not found.");
            }
        }
    }
}
