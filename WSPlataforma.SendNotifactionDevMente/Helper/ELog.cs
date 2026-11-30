using System;
using System.Configuration;
using System.Diagnostics;
using System.IO;
namespace WSPlataforma.SendNotifactionDevMente.Helper
{
    public class ELog
    {
        public static void save(object obj, Exception error)
        {
            try
            {
                string fecha = System.DateTime.Now.ToString("yyyyMMdd");
                string hora = System.DateTime.Now.ToString("HH:mm:ss");
                //string path = HttpContext.Current.Request.MapPath("~/log/" + fecha + ".txt");
                string path = "D:/log/NotiDevMente/Exception/";
                if (!Directory.Exists(path))
                    Directory.CreateDirectory(path);
                string pathName = path + fecha + ".txt";
                StreamWriter sw = new StreamWriter(pathName, true);

                StackTrace stacktrace = new StackTrace();
                sw.WriteLine(obj.GetType().FullName + " " + hora);
                sw.WriteLine(stacktrace.GetFrame(1).GetMethod().Name + " - " + error.ToString());
                sw.WriteLine("");
                sw.Flush();
                sw.Close();
            }
            catch (Exception)
            {
                //throw ex;
            }
        }

        public static void save(object obj, string msj)
        {
            try
            {
                string fecha = System.DateTime.Now.ToString("yyyyMMdd");
                string hora = System.DateTime.Now.ToString("HH:mm:ss");
                //string path =   HttpContext.Current.Request.MapPath("~/log/" + fecha + ".txt");
                string path = "D:/log/NotiDevMente/Mensaje/";
                if (!Directory.Exists(path))
                    Directory.CreateDirectory(path);
                string pathName = path + fecha + ".txt";
                StreamWriter sw = new StreamWriter(pathName, true);

                StackTrace stacktrace = new StackTrace();
                sw.WriteLine(obj.GetType().FullName + " " + hora);
                sw.WriteLine(stacktrace.GetFrame(1).GetMethod().Name + " - " + msj);
                sw.WriteLine("");

                sw.Flush();
                sw.Close();
            }
            catch (Exception)
            {
                //throw ex;
            }
        }

        public static void save(string msj)
        {
            try
            {
                string fecha = System.DateTime.Now.ToString("yyyyMMdd");
                string hora = System.DateTime.Now.ToString("HH:mm:ss");
                //string path =   HttpContext.Current.Request.MapPath("~/log/" + fecha + ".txt");
                string path = "D:/log/NotiDevMente/Mensaje/";
                if (!Directory.Exists(path))
                    Directory.CreateDirectory(path);
                string pathName = path + "Error_" + fecha + ".txt";
                StreamWriter sw = new StreamWriter(pathName, true);

                StackTrace stacktrace = new StackTrace();
                sw.WriteLine(" " + hora);
                sw.WriteLine(stacktrace.GetFrame(1).GetMethod().Name + " - " + msj);
                sw.WriteLine("");

                sw.Flush();
                sw.Close();
            }
            catch (Exception)
            {
                //throw ex;
            }

        }

        public static void saveDocumentos(object obj, Exception error)
        {
            try
            {
                string fecha = System.DateTime.Now.ToString("yyyyMMdd");
                string hora = System.DateTime.Now.ToString("HH:mm:ss");
                //string path = HttpContext.Current.Request.MapPath("~/log/" + fecha + ".txt");
                string path = ELog.obtainConfig("pathMain");
                if (!Directory.Exists(path))
                    Directory.CreateDirectory(path);
                string pathName = path + "Documentos_" + fecha + ".txt";
                StreamWriter sw = new StreamWriter(pathName, true);

                StackTrace stacktrace = new StackTrace();
                sw.WriteLine(obj.GetType().FullName + " " + hora);
                sw.WriteLine(stacktrace.GetFrame(1).GetMethod().Name + " - " + error.ToString());
                sw.WriteLine("");
                sw.Flush();
                sw.Close();
            }
            catch (Exception)
            {
                //throw ex;
            }
        }

        public static string obtainConfig(string value)
        {
            ExeConfigurationFileMap customConfigFileMap = new ExeConfigurationFileMap();
            customConfigFileMap.ExeConfigFilename = AppDomain.CurrentDomain.BaseDirectory + "appConfig.xml";
            Configuration customConfig = ConfigurationManager.OpenMappedExeConfiguration(customConfigFileMap, ConfigurationUserLevel.None);
            AppSettingsSection appSettings = (customConfig.GetSection("appSettings") as AppSettingsSection);
            return appSettings.Settings[value].Value;
        }
    }

    public class ELogWS
    {
        public static void save(string msj)
        {
            try
            {
                string fecha = System.DateTime.Now.ToString("yyyyMMdd");
                string hora = System.DateTime.Now.ToString("HH:mm:ss");
                //string path =   HttpContext.Current.Request.MapPath("~/log/" + fecha + ".txt");
                string path = "D:/log/NotiDevMente/Mensaje/";
                if (!Directory.Exists(path))
                    Directory.CreateDirectory(path);
                string pathName = path + "Trace_" + fecha + ".txt";
                StreamWriter sw = new StreamWriter(pathName, true);

                StackTrace stacktrace = new StackTrace();
                sw.WriteLine(" " + hora);
                sw.WriteLine(stacktrace.GetFrame(1).GetMethod().Name + " - " + msj);
                sw.WriteLine("");

                sw.Flush();
                sw.Close();
            }
            catch (Exception)
            {
                //throw ex;
            }

        }
    }
}
