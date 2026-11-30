namespace WSPlataforma.Util
{
    // Clase estatica, obtiene activacion de encriptado
    public static class AppEnvironment
    {
        public static string Current => AppConfigHelper.GetAppSetting("Environment") ?? "DEV";

        public static bool ShouldEncrypt => Current != "DEV";
    }
}
