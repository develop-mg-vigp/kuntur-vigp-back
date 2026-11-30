using Microsoft.Extensions.Configuration;

namespace WSPlataforma.Util
{
    public static class AppConfigHelper
    {
        // Esta variable guardará toda la configuración de appsettings.json
        public static IConfiguration Configuration { get; set; }

        // Método para reemplazar a ConfigurationManager.ConnectionStrings[...]
        public static string GetConnectionString(string name)
        {
            return Configuration.GetConnectionString(name);
        }

        // Método para reemplazar a ConfigurationManager.AppSettings[...]
        public static string GetAppSetting(string key)
        {
            return Configuration.GetSection("AppSettings")[key];
        }
    }
}