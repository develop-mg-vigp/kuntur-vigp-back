using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using WSPlataforma.Util.Nas;

namespace WSPlataforma.Util
{
    public class SharedMethods
    {
        public List<string> StringToList(string message)
        {
            Boolean isFirst = true;
            List<string> responseList = new List<string>();

            if (message != null && message.ToString().Trim() != "")
            {
                if (message.IndexOf("-") == -1)  //si el texto no contiene ningun guión "-"
                {
                    responseList.Add(message);
                }
                else
                {
                    while (message.IndexOf("-") != -1)
                    {
                        if (isFirst == true)
                        {
                            isFirst = false;
                            message = message.Substring(message.IndexOf("-") + 1);
                        }
                        else
                        {
                            responseList.Add(message.Substring(0, message.IndexOf("-")));
                            message = message.Substring(message.IndexOf("-") + 1);
                        }
                    }
                }
            }

            return responseList;
        }

        public List<string> GetFilePathList(string folderPath)
        {
            List<string> filePathList = new List<string>();

            if (!string.IsNullOrWhiteSpace(folderPath))
            {
                try
                {
                    string basePath = ELog.obtainConfig("pathMainNAS");
                    string safePath = Path.GetFullPath(Path.Combine(basePath, folderPath ?? string.Empty));

                    if (!folderPath.StartsWith(basePath, StringComparison.OrdinalIgnoreCase))
                    {
                        folderPath = safePath;
                    }

                    if (Path.IsPathRooted(folderPath))
                    {
                        NetworkConnectionManager manager = NetworkConnectionManager.Instance;
                        using (IDisposable conn = manager.Connect(@"\\Prtsrvnasapp\PRD", ELog.obtainConfig("usrNAS"), ELog.obtainConfig("pwdNAS")))
                        {
                            if (Directory.Exists(folderPath))
                            {
                                filePathList = Directory
                                    .GetFiles(folderPath, "*", SearchOption.TopDirectoryOnly)
                                    .OrderBy(d => new FileInfo(d).CreationTime)
                                    .Select(e => e.Replace(basePath, string.Empty, StringComparison.OrdinalIgnoreCase))
                                    .ToList();
                            }
                            else
                            {
                                LogControl.save("GetFilePathList", $"Carpeta no encontrada: {folderPath}", "3");
                            }
                        }
                    }
                    else
                    {
                        LogControl.save("GetFilePathList", $"Ruta no es absoluta. Ruta recibida: {folderPath}", "3");
                    }
                }
                catch (UnauthorizedAccessException uex)
                {
                    LogControl.save("GetFilePathList", $"Acceso denegado a la carpeta: {folderPath}. Error: {uex.Message}", "3");
                    filePathList = new List<string>();
                }
                catch (IOException ioex)
                {
                    LogControl.save("GetFilePathList", $"Error de E/S al acceder a la carpeta: {folderPath}. Posible bloqueo del NAS. Error: {ioex.Message}", "3");
                    filePathList = new List<string>();
                }
                catch (Exception ex)
                {
                    LogControl.save("GetFilePathList", $"Error inesperado al acceder a {folderPath}. Error: {ex.Message}", "3");
                    filePathList = new List<string>();
                }
            }
            else
            {
                LogControl.save("GetFilePathList", "No se proporcionó ninguna ruta de carpeta.", "2");
            }

            return filePathList;
        }

        public List<string> GetFilePathListSCTR(string folderPath)
        {
            List<string> filePathList = new List<string>();

            if (!string.IsNullOrWhiteSpace(folderPath))
            {
                try
                {
                    string usrNAS = ELog.obtainConfig("usrNAS");
                    string pwdNAS = ELog.obtainConfig("pwdNAS");
                    string domain = Environment.UserDomainName; // Detecta dominio o nombre del equipo

                    ImpersonationHelper.RunAsUser(usrNAS, pwdNAS, domain, () =>
                    {
                        if (Directory.Exists(folderPath))
                        {
                            string[] localFilePathList = Directory
                                .GetFiles(folderPath, "*", SearchOption.TopDirectoryOnly)
                                .OrderBy(d => new FileInfo(d).CreationTime)
                                .ToArray();

                            filePathList.AddRange(localFilePathList);
                        }
                        else
                        {
                            LogControl.save("GetFilePathList", $"Carpeta no encontrada: {folderPath}", "3");
                        }
                    });
                }
                catch (Exception ex)
                {
                    LogControl.save("GetFilePathList", $"folderPath: {folderPath}\nError: {ex}", "3");
                    filePathList = new List<string>();
                }
            }

            return filePathList;
        }

        public static class ImpersonationHelper
        {
            [DllImport("advapi32.dll", SetLastError = true, CharSet = CharSet.Auto)]
            private static extern bool LogonUser(string username, string domain, string password,
                int logonType, int logonProvider, out IntPtr token);

            [DllImport("advapi32.dll", SetLastError = true)]
            private static extern bool ImpersonateLoggedOnUser(IntPtr hToken);

            [DllImport("advapi32.dll", SetLastError = true)]
            private static extern bool RevertToSelf();

            [DllImport("kernel32.dll", CharSet = CharSet.Auto)]
            private static extern bool CloseHandle(IntPtr handle);

            public static void RunAsUser(string username, string password, string domain, Action action)
            {
                IntPtr token = IntPtr.Zero;
                const int LOGON32_LOGON_NEW_CREDENTIALS = 9;
                const int LOGON32_PROVIDER_DEFAULT = 0;

                try
                {
                    if (!LogonUser(username, domain, password, LOGON32_LOGON_NEW_CREDENTIALS,
                        LOGON32_PROVIDER_DEFAULT, out token))
                    {
                        int errorCode = Marshal.GetLastWin32Error();
                        throw new System.ComponentModel.Win32Exception(errorCode);
                    }

                    if (ImpersonateLoggedOnUser(token))
                    {
                        try
                        {
                            action();
                        }
                        finally
                        {
                            RevertToSelf();
                        }
                    }
                    else
                    {
                        int errorCode = Marshal.GetLastWin32Error();
                        throw new System.ComponentModel.Win32Exception(errorCode);
                    }
                }
                catch (Exception ex)
                {
                    LogControl.save("GetFilePathList", $"Error al impersonar usuario: {ex}", "3");
                    throw;
                }
                finally
                {
                    if (token != IntPtr.Zero)
                        CloseHandle(token);
                }
            }
        }

        public T ValidatePath<T>(T obj, string folderPath, List<IFormFile> files) where T : new()
        {
            dynamic response = obj;
            foreach (var fileValidation in files)
            {
                var lenpathvalidation = String.Format(ELog.obtainConfig("pathPrincipal"), folderPath) + fileValidation.FileName;
                var longitud = lenpathvalidation.Length;
                if (longitud >= 260)
                {
                    response = new T();

                    response.P_MESSAGE = "El nombre del o los archivos adjuntos supera la longitud permitida, renombrelos.";
                    response.P_COD_ERR = 1;
                    return (T)response;
                }
            }
            return (T)response;
        }

        public void DeleteFiles(string sruta)
        {
            try
            {
                Directory.Delete(sruta, true);
            }
            catch (Exception)
            {

            }
        }
    }
}