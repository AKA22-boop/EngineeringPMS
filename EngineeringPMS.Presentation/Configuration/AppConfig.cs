using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;

namespace EngineeringPMS.Presentation.Configuration
{
    public static class AppConfig
    {

        public static IConfiguration Build()
        {
            return new ConfigurationBuilder()
                  .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                  .AddUserSecrets<Program>()
                  .Build();
        }
    }
}
