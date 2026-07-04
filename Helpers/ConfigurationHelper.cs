using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;


namespace DatabaseLearning.ConsoleApp.Helpers
{
    internal class ConfigurationHelper
    {
        public static IConfiguration Configuration { get; }

        static ConfigurationHelper()
        {
            Configuration = new ConfigurationBuilder()
                .SetBasePath(AppContext.BaseDirectory)
                .AddJsonFile("appsettings.json")
                .Build();
        }

        public static string ConnectionString =>
            Configuration.GetConnectionString("BikeStoreDB")!;
    }
}

