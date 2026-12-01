using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using WSPlataforma.Entities.ReportModel.BindingModel;
using WSPlataforma.Util;

namespace WSPlataforma.DA.VidaInversion
{
    /// <summary>
    /// Envío por correo del PDF de la cotización VIGP al contratante y al asegurado.
    /// Origen: shared-kuntur-backend/WSPlataforma.DA/PDFGenerator/PDFGeneratorDA.cs (SendDocument y GetAdvisorAndSupervisorBcc).
    /// </summary>
    /// <remarks>
    /// Paridad con el legado: mismos SPs, parámetros, mensajes y códigos de P_ERROR (0 = OK, 3 = la cotización aún se está
    /// generando, otro = error). Cambia el ejecutor (<see cref="VidaInversionDABase.ExecuteVigp"/>, INSUDB@VISUALTIME7).
    /// El método legado no tenía ramas por producto: P_NBRANCH no se usa (el front siempre manda 71).
    /// Los documentos se leen del NAS: carpeta {pathRutaDocumentosVIGP}{cotización}\{subcarpeta}\*.pdf.
    /// </remarks>
    public class VigpDocumentSendDA : VidaInversionDABase
    {
        // Paridad: el legado conecta siempre al recurso de producción del NAS, sin importar el ambiente
        // (pathRutaDocumentosVIGP puede apuntar a \\Prtsrvnasapp\QA\...).
        private const string NasSharePath = @"\\Prtsrvnasapp\PRD";

        /// <summary>
        /// Busca el PDF de la cotización en el NAS y lo envía al contratante y al asegurado (una sola vez si comparten correo).
        /// </summary>
        /// <remarks>SP: PKG_PV_SEND_MAIL.SP_GET_QUOTATION_CLIENTS y PKG_PV_SEND_MAIL.SP_GET_ASESOR_SUPERVISOR</remarks>
        public async Task<SendDocumentVM> SendDocument(SendDocumentBM data, VigpEmailService emailService)
        {
            string procedure = $"{ProcedureName.pkg_SendEmail}.SP_GET_QUOTATION_CLIENTS";

            OracleDataReader odr = null;

            var result = new SendDocumentVM();
            var contacts = new List<SendDocumentClientVM>();

            try
            {
                if (data == null)
                    return new SendDocumentVM { P_ERROR = 1, P_MESSAGE = "Datos de entrada inválidos" };

                if (string.IsNullOrEmpty(data.P_NID_COTIZACION))
                    return new SendDocumentVM { P_ERROR = 1, P_MESSAGE = "El número de cotización es requerido" };

                if (!long.TryParse(data.P_NID_COTIZACION, out var quotationId))
                    return new SendDocumentVM { P_ERROR = 1, P_MESSAGE = "Número de cotización inválido" };

                // ---------------------------------------------------------------- Contratante y asegurado
                var parameters = new List<OracleParameter>
                {
                    new OracleParameter("P_NID_COTIZACION", OracleDbType.Long, quotationId, ParameterDirection.Input),
                    new OracleParameter("C_TABLE", OracleDbType.RefCursor, ParameterDirection.Output),
                    new OracleParameter("P_ERROR", OracleDbType.Int32, ParameterDirection.Output) { Size = 4000 },
                    new OracleParameter("P_MESSAGE", OracleDbType.Varchar2, ParameterDirection.Output) { Size = 4000 }
                };

                try
                {
                    odr = (OracleDataReader)ExecuteVigp(procedure, parameters);

                    while (odr.Read())
                    {
                        var typeObj = odr["NTYPE_CLIENT"];
                        var sclientObj = odr["SCLIENT"];
                        var nombreObj = odr["NOMBRE"];
                        var correoObj = odr["CORREO"];

                        contacts.Add(new SendDocumentClientVM
                        {
                            P_NTYPE_CLIENT = typeObj == DBNull.Value ? 0 : Convert.ToInt32(typeObj),
                            P_SCLIENT = sclientObj == DBNull.Value ? null : sclientObj.ToString()?.Trim(),
                            P_SNOM = nombreObj == DBNull.Value ? null : nombreObj.ToString()?.Trim(),
                            P_SMAIL = correoObj == DBNull.Value ? null : correoObj.ToString()?.Trim()
                        });
                    }
                }
                catch (Exception ex)
                {
                    LogControl.save("SendDocument", $"Error al ejecutar SP_GET_QUOTATION_CLIENTS: {ex}", "3");
                    return new SendDocumentVM { P_ERROR = 1, P_MESSAGE = "Error al consultar datos de contratante/asegurado" };
                }
                finally
                {
                    ELog.CloseConnection(odr);
                    odr = null;
                }

                var pErrorParam = parameters.FirstOrDefault(p => p.ParameterName == "P_ERROR");
                var pMsgParam = parameters.FirstOrDefault(p => p.ParameterName == "P_MESSAGE");

                var error = Convert.ToInt32(pErrorParam?.Value?.ToString() ?? "1");
                var message = pMsgParam?.Value?.ToString();

                if (error != 0)
                    return new SendDocumentVM { P_ERROR = error, P_MESSAGE = message };

                contacts = contacts
                    .Where(x => !string.IsNullOrWhiteSpace(x.P_SMAIL))
                    .GroupBy(x => x.P_SMAIL.Trim().ToLowerInvariant())
                    .Select(g => g.First())
                    .ToList();

                if (contacts.Count == 0)
                    return new SendDocumentVM { P_ERROR = 1, P_MESSAGE = "No se encontraron correos para enviar el documento" };

                var contractor = contacts.FirstOrDefault(x => x.P_NTYPE_CLIENT == 1);
                var insured = contacts.FirstOrDefault(x => x.P_NTYPE_CLIENT == 2);

                // ---------------------------------------------------------------- PDF en el NAS
                string basePath = ELog.obtainConfig("pathRutaDocumentosVIGP");
                if (string.IsNullOrEmpty(basePath))
                    return new SendDocumentVM { P_ERROR = 1, P_MESSAGE = "Error en la configuración de rutas" };

                string filePath;

                using (NetworkConnectionManager.Instance.Connect(NasSharePath, ELog.obtainConfig("usrNAS"), ELog.obtainConfig("pwdNAS"), makePersistent: true))
                {
                    if (!Directory.Exists(basePath))
                        return new SendDocumentVM { P_ERROR = 1, P_MESSAGE = "La ruta base de documentos no existe" };

                    string quotationPath = Path.Combine(basePath, data.P_NID_COTIZACION);

                    if (!Directory.Exists(quotationPath))
                        return new SendDocumentVM { P_ERROR = 3, P_MESSAGE = "La cotización se está generando, esperar un momento y volver a enviar." };

                    filePath = FindDocument(quotationPath, data.P_NTYPE_DOCUMENT_SEND);

                    if (filePath == null)
                        return new SendDocumentVM { P_ERROR = 1, P_MESSAGE = "No se encontraron documentos PDF para enviar" };

                    if (!File.Exists(filePath))
                        return new SendDocumentVM { P_ERROR = 1, P_MESSAGE = "El archivo seleccionado no existe" };
                }

                string fileName = Path.GetFileName(filePath);

                // Paridad: el legado lee el archivo fuera del bloque de conexión al NAS (la conexión es persistente).
                byte[] fileBytes;
                try
                {
                    fileBytes = File.ReadAllBytes(filePath);
                }
                catch (Exception ex)
                {
                    LogControl.save("SendDocument", $"Error al leer el archivo {filePath}: {ex}", "3");
                    return new SendDocumentVM { P_ERROR = 1, P_MESSAGE = "Error al leer el archivo PDF" };
                }

                string documentBase64 = Convert.ToBase64String(fileBytes);

                // ---------------------------------------------------------------- Envío
                var advisorInfo = GetAdvisorAndSupervisorBcc(quotationId);

                string contractorEmail = contractor?.P_SMAIL?.Trim();
                string insuredEmail = insured?.P_SMAIL?.Trim();

                if (string.IsNullOrWhiteSpace(contractorEmail) && string.IsNullOrWhiteSpace(insuredEmail))
                    return new SendDocumentVM { P_ERROR = 1, P_MESSAGE = "No se encontraron correos para enviar el documento" };

                bool sameEmail =
                    !string.IsNullOrWhiteSpace(contractorEmail) &&
                    !string.IsNullOrWhiteSpace(insuredEmail) &&
                    string.Equals(contractorEmail, insuredEmail, StringComparison.OrdinalIgnoreCase);

                bool sentContractor = false;
                bool sentInsured = false;

                try
                {
                    if (!string.IsNullOrWhiteSpace(contractorEmail))
                    {
                        sentContractor = await emailService.SendQuotationEmail(
                            recipientEmail: contractorEmail,
                            pdfBase64Content: documentBase64,
                            quotationNumber: data.P_NID_COTIZACION,
                            fileName: fileName,
                            receiverName: contractor?.P_SNOM,
                            advisorName: advisorInfo?.P_SNOM,
                            advisorEmail: advisorInfo?.P_SMAIL,
                            bccExtra: advisorInfo?.BccList);

                        if (!sentContractor)
                            LogControl.save("SendDocument", $"Fallo envío a Contratante: {emailService.GetLastError()}", "3");
                    }

                    if (!string.IsNullOrWhiteSpace(insuredEmail) && !sameEmail)
                    {
                        sentInsured = await emailService.SendQuotationEmail(
                            recipientEmail: insuredEmail,
                            pdfBase64Content: documentBase64,
                            quotationNumber: data.P_NID_COTIZACION,
                            fileName: fileName,
                            receiverName: insured?.P_SNOM,
                            advisorName: advisorInfo?.P_SNOM,
                            advisorEmail: advisorInfo?.P_SMAIL,
                            bccExtra: advisorInfo?.BccList);

                        if (!sentInsured)
                            LogControl.save("SendDocument", $"Fallo envío a Asegurado: {emailService.GetLastError()}", "3");
                    }
                    else if (sameEmail)
                    {
                        // Contratante y asegurado comparten correo: se envía una sola vez.
                        sentInsured = sentContractor;
                    }

                    // Paridad: si solo uno de los dos envíos salió, el legado responde siempre "solo al contratante",
                    // aunque el que salió haya sido el del asegurado.
                    if (sentContractor && sentInsured)
                    {
                        result.P_ERROR = 0;
                        result.P_MESSAGE = "Correos enviados exitosamente (Contratante y Asegurado)";
                    }
                    else if (sentContractor || sentInsured)
                    {
                        result.P_ERROR = 0;
                        result.P_MESSAGE = "Se envió el documento solo al contratante";
                    }
                    else
                    {
                        result.P_ERROR = 1;
                        result.P_MESSAGE = "No se pudo enviar el documento a ningún destinatario";
                    }
                }
                catch (Exception ex)
                {
                    LogControl.save("SendDocument", $"Error en el envío de correos: {ex}", "3");
                    result.P_ERROR = 1;
                    result.P_MESSAGE = "Error al enviar el email: " + ex.Message;
                }

                return result;
            }
            catch (Exception ex)
            {
                LogControl.save("SendDocument", $"Error general en SendDocument: {ex}", "3");
                return new SendDocumentVM { P_ERROR = 1, P_MESSAGE = "Error al procesar la solicitud: " + ex.Message };
            }
            finally
            {
                ELog.CloseConnection(odr);
            }
        }

        /// <summary>
        /// Elige el PDF a enviar: primero en las subcarpetas del tipo de documento (en orden); si ninguna de ellas existe,
        /// el primer PDF de cualquier subcarpeta de la cotización. Devuelve null si no hay ninguno. Debe llamarse con el NAS conectado.
        /// </summary>
        /// <remarks>
        /// Tipos (P_NTYPE_DOCUMENT_SEND): 1 = cotización (request-quote), 2 = file del cliente (new-quotation, envío de firma),
        /// 3 = kit de póliza (emisión; ninguna vista de vigp-front lo usa hoy, se deja por paridad), otro = file del cliente.
        /// </remarks>
        private static string FindDocument(string quotationPath, int typeDocumentSend)
        {
            var priorityFolders = new List<string>();
            switch (typeDocumentSend)
            {
                case 1:
                    priorityFolders.Add("Cotizacion_vigp_template");
                    priorityFolders.Add("cotizacion_oficial_de_firma");
                    priorityFolders.Add("slip");
                    break;
                case 2:
                    priorityFolders.Add("file_del_cliente");
                    priorityFolders.Add("file_del_cliente_firmado");
                    break;
                case 3:
                    priorityFolders.Add("kit_poliza");
                    break;
                default:
                    priorityFolders.Add("file_del_cliente");
                    break;
            }

            int existingFolders = 0;

            foreach (string folderName in priorityFolders)
            {
                string folderPath = Path.Combine(quotationPath, folderName);
                if (!Directory.Exists(folderPath)) continue;
                existingFolders++;

                try
                {
                    string[] pdfFiles = Directory.GetFiles(folderPath, "*.pdf");
                    if (pdfFiles.Length > 0) return pdfFiles[0];
                }
                catch (Exception ex)
                {
                    LogControl.save("SendDocument", $"Error al buscar archivos en {folderPath}: {ex.Message}", "3");
                }
            }

            // Paridad (peculiaridad del legado): la búsqueda en todas las subcarpetas solo corre si NO existe ninguna
            // carpeta prioritaria. En el legado el LogControl que iba bajo "if (existingFolders == 0)" quedó comentado,
            // así que ese if pasó a gobernar el try de la búsqueda. Si existe una carpeta prioritaria pero sin PDF,
            // la respuesta es "No se encontraron documentos PDF para enviar".
            if (existingFolders != 0) return null;

            try
            {
                foreach (string folder in Directory.GetDirectories(quotationPath))
                {
                    try
                    {
                        string[] pdfFiles = Directory.GetFiles(folder, "*.pdf");
                        if (pdfFiles.Length > 0) return pdfFiles[0];
                    }
                    catch (Exception ex)
                    {
                        LogControl.save("SendDocument", $"Error al buscar archivos en subcarpeta {folder}: {ex.Message}", "3");
                    }
                }
            }
            catch (Exception ex)
            {
                LogControl.save("SendDocument", $"Error al listar subcarpetas: {ex.Message}", "3");
            }

            return null;
        }

        /// <summary>
        /// Asesor de la cotización (rol 63) y correos para copia oculta (roles 5, 63 y 50).
        /// Si el SP falla, la copia oculta va a pruebasproyectos@protectasecurity.pe (igual que el legado).
        /// </summary>
        /// <remarks>SP: PKG_PV_SEND_MAIL.SP_GET_ASESOR_SUPERVISOR</remarks>
        private EmailAdvisorInfoVM GetAdvisorAndSupervisorBcc(long quotationId)
        {
            string procedure = string.Format("{0}.{1}", ProcedureName.pkg_SendEmail, "SP_GET_ASESOR_SUPERVISOR");

            var result = new EmailAdvisorInfoVM();
            OracleDataReader odr = null;

            var parameters = new List<OracleParameter>
            {
                new OracleParameter("P_NID_COTIZACION", OracleDbType.Long, quotationId, ParameterDirection.Input),
                new OracleParameter("C_TABLE", OracleDbType.RefCursor, ParameterDirection.Output),
                new OracleParameter("P_ERROR", OracleDbType.Int32, ParameterDirection.Output),
                new OracleParameter("P_MESSAGE", OracleDbType.Varchar2, ParameterDirection.Output) { Size = 4000 }
            };

            try
            {
                odr = (OracleDataReader)ExecuteVigp(procedure, parameters);

                var bcc = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

                while (odr.Read())
                {
                    int rol = odr["ROL"] == DBNull.Value ? 0 : Convert.ToInt32(odr["ROL"]);
                    string nombre = odr["NOMBRE"] == DBNull.Value ? null : odr["NOMBRE"].ToString().Trim();
                    string correo = odr["CORREO"] == DBNull.Value ? null : odr["CORREO"].ToString().Trim();

                    if ((rol == 5 || rol == 63 || rol == 50) && !string.IsNullOrWhiteSpace(correo))
                        bcc.Add(correo);

                    if (rol == 63)
                    {
                        result.P_SNOM = nombre;
                        result.P_SMAIL = correo;
                    }
                }

                result.BccList = bcc.ToList();
                return result;
            }
            catch (Exception ex)
            {
                LogControl.save("SendDocument", $"Error en GetAdvisorAndSupervisorBcc: {ex.Message}", "3");
                result.BccList = new List<string> { "pruebasproyectos@protectasecurity.pe" };
                return result;
            }
            finally
            {
                ELog.CloseConnection(odr);
            }
        }
    }
}
