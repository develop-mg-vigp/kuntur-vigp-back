using System;
using System.Diagnostics;
using WSPlataforma.Entities.NetworkNas;
namespace WSPlataforma.Util
{
    public class NetworkManager
    {
        public static void ConnectionNas(int typeProceso)
        {
            NetworkIn obj = new NetworkIn();
            string networkPath = @"\\Prtsrvnasapp\QA";
            string usuario = ELog.obtainConfig("usrNAS");
            string password = ELog.obtainConfig("pwdNAS");
            obj.networkPath = networkPath;
            obj.user = usuario;
            obj.password = password;
            obj.typeProcess = typeProceso;
            RemoteNetworkConnection(obj);
        }

        public static NetworkNas RemoteNetworkConnection(NetworkIn obj, int tried = 0)
        {
            string arguments = string.Empty;
            NetworkNas result = new NetworkNas();


            if (obj.typeProcess.Equals(1)) // Abrir Conexión
            {
                obj.argument = obj.typeConnection == 1 ? $"/C net use {obj.networkPath}" : $"/C net use \"{obj.networkPath}\" /user:{obj.user} {obj.password}";

            }
            else if (obj.typeProcess.Equals(2)) // Cerrar Conexión 
            {
                obj.argument = $"/C net use {obj.networkPath} /delete /yes";
            }
            else
            {
                result.code = 1;
                result.message = "El tipo de conexión indicado no existe";
                throw new Exception("El tipo de conexión indicado no existe");
            }

            if (obj.argument != string.Empty || obj.argument.Length > 0) // Realizar proceso
            {
                obj.argument = obj.argument.Replace("@", null).Replace("\"", null).Replace("\"", "");
                LogControl.save("RemoteNetworkConnection", $"Argumento = {obj.argument}", "1");
                result = MapNetworkDrive(obj);

                foreach (var item in result.listResult)
                {
                    LogControl.save("RemoteNetworkConnection", item + $"// Intento {tried}", "1");
                }

                if (tried == 0 && result.code != 0)
                {
                    obj.typeConnection = 1;
                    RemoteNetworkConnection(obj, 1);
                }
            }
            else
            {
                result.code = 1;
                result.message = "No se encontraron los argumentos para crear los archivos de conexión al servidor remoto.";
                throw new Exception("No se encontraron los argumentos para crear los archivos de conexión al servidor remoto.");
            }


            return result;
        }


        public static NetworkNas MapNetworkDrive(NetworkIn obj)
        {
            LogControl.save("MapNetworkDrive", $"Entro Metodo Conexión. Argumento = {obj.argument}", "1");
            NetworkNas objRes = new NetworkNas();
            try
            {
                ProcessStartInfo psi = new ProcessStartInfo
                {
                    FileName = "cmd.exe",
                    Arguments = obj.argument,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    UseShellExecute = false,
                    CreateNoWindow = true
                };
                objRes.listResult.Add("Creación de Cmd Correcto");
                using (Process process = Process.Start(psi))
                {
                    objRes.listResult.Add("Ejecución en progreso");
                    string output = process.StandardOutput.ReadToEnd();
                    string errorOutput = process.StandardError.ReadToEnd();

                    process.WaitForExit();
                    objRes.listResult.Add($"Output Bash = {output}");

                    if (process.ExitCode != 0)
                    {
                        objRes.code = 2;
                        objRes.message = "Error";
                        objRes.listResult.Add("Se encontro un error realizando la operación solicitada en la conexión al servidor de almacenamiento remoto: " + errorOutput);
                    }
                    else
                    {
                        objRes.listResult.Add("Se realizo la operación satisfactoriamente.");
                    }
                }
            }
            catch (Exception ex)
            {
                objRes.code = 1;
                objRes.message = $"ERROR = {ex}";
                LogControl.save("MapNetworkDrive", $"Excepción: {ex.Message}", "1");
            }
            return objRes;
        }

    }

}
