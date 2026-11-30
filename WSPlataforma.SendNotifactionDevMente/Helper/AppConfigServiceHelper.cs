using Microsoft.Extensions.Configuration;
using System;

namespace WSPlataforma.SendNotifactionDevMente.Helper
{
    public static class AppConfigServiceHelper
    {
        private static IConfiguration _configuration;

        // A diferencia del Web API, aquí construimos la configuración manualmente
        // porque los servicios tradicionales no siempre tienen un "builder" nativo.
        public static IConfiguration Configuration
        {
            get
            {
                if (_configuration == null)
                {
                    var builder = new ConfigurationBuilder()
                        .SetBasePath(AppContext.BaseDirectory)
                        .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);

                    _configuration = builder.Build();
                }
                return _configuration;
            }
        }

        public static string GetConnectionString(string name)
        {
            return Configuration.GetConnectionString(name);
        }

        public static string GetAppSetting(string key)
        {
            return Configuration.GetSection("AppSettings")[key];
        }
    }
}