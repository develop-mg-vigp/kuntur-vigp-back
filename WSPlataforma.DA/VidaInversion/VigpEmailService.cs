using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using WSPlataforma.Entities.EmailModel;
using WSPlataforma.Entities.VidaInversionModel.ViewModel;
using WSPlataforma.Util;

namespace WSPlataforma.DA.VidaInversion
{
    /// <summary>
    /// Correos del módulo VIGP.
    /// Origen: shared-kuntur-backend/WSPlataforma.DA/PDFGenerator/EmailService.cs (solo los métodos que usa VIGP:
    /// notificación de registro negativo y envío de la cotización).
    /// </summary>
    public class VigpEmailService
    {
        private readonly WebServiceUtil _webServiceUtil = new WebServiceUtil();
        private readonly string _emailApiUrl = ELog.obtainConfig("EmailServiceUrl");

        /// <summary>
        /// Avisa que un prospecto nuevo tiene alertas de registro negativo, IDECON o World Check.
        /// Plantillas: Others/EmailTemplates/ContractorRN.html y ContractorInsuredRN.html.
        /// </summary>
        public async Task<bool> SendNotificationNegativeRecordEmail(NotificacionRN data, List<string> emails)
        {
            try
            {
                LogControl.save("NotificacionRegistroNegativo", "Inicio - envio de notificacion registro negativo || JSON: " + JsonHelper.Serialize(data), "2");

                var nameTemplate = data.NID_ASCON == 0 ? "ContractorInsuredRN.html" : "ContractorRN.html";
                // En .NET Framework era AppDomain.CurrentDomain.BaseDirectory (raíz del sitio); aquí es la carpeta de salida.
                var templatePath = Path.Combine(AppContext.BaseDirectory, "Others", "EmailTemplates", nameTemplate);
                var htmlBody = File.ReadAllText(templatePath);

                var subject = (data.IDECON_CONT == "SI" || data.WC_CONT == "SI" || data.RN_CONT == "SI")
                    ? $"Caso VIGP para revisión: {data.NAME_CONT} - {data.TYPEDOC_CONT} {data.NUMDOC_CONT}"
                    : $"Caso VIGP para revisión: {data.NAME_INSU} - {data.TYPEDOC_INSU} {data.NUMDOC_INSU}";

                var htmlBodyReplace = htmlBody
                    .Replace("{{NAME_CONT}}", data.NAME_CONT)
                    .Replace("{{TYPEDOC_CONT}}", data.TYPEDOC_CONT)
                    .Replace("{{NUMDOC_CONT}}", data.NUMDOC_CONT)
                    .Replace("{{IDECON_CONT}}", data.IDECON_CONT)
                    .Replace("{{WC_CONT}}", data.WC_CONT)
                    .Replace("{{RN_CONT}}", data.RN_CONT)
                    .Replace("{{NAME_ASESOR}}", data.NAME_ASESOR)
                    .Replace("{{CURRENT_DATE}}", data.CURRENT_DATE);

                if (data.NID_ASCON != 1)
                {
                    // Contratante y asegurado son personas distintas: la plantilla también lleva los datos del asegurado.
                    htmlBodyReplace = htmlBodyReplace
                        .Replace("{{NAME_INSU}}", data.NAME_INSU)
                        .Replace("{{TYPEDOC_INSU}}", data.TYPEDOC_INSU)
                        .Replace("{{NUMDOC_INSU}}", data.NUMDOC_INSU)
                        .Replace("{{IDECON_INSU}}", data.IDECON_INSU)
                        .Replace("{{WC_INSU}}", data.WC_INSU)
                        .Replace("{{RN_INSU}}", data.RN_INSU);
                }

                var emailRequest = new EmailRequest
                {
                    header = new EmailHeader
                    {
                        from = data.EMAIL_FROM,
                        to = emails,
                        replyTo = new List<string>(),
                        cc = new List<string>(),
                        bcc = new List<string>(),
                        subject = subject
                    },
                    body = new EmailBody
                    {
                        htmlBody = htmlBodyReplace,
                        plainText = ""
                    },
                    attachments = new List<EmailAttachment>(),
                    isToExternalReceiver = false
                };

                var response = await _webServiceUtil.InvocarServicioEmail(JsonHelper.Serialize(emailRequest), _emailApiUrl);
                LogControl.save("NotificacionRegistroNegativo", "Respuesta de envio correo || Respuesta: " + response, "2");

                return !response.Contains("error") && !response.Contains("Error");
            }
            catch (Exception ex)
            {
                LogControl.save("NotificacionRegistroNegativo", $"Error al enviar notificacion: {ex}", "3");
                return false;
            }
        }

        // ---------------------------------------------------------------- Envío de cotización (Api/PDFGenerator/SendDocument)

        // Último error de SendQuotationEmail (el legado lo guarda en la instancia; aquí la instancia es por request).
        private string _lastError;

        public string GetLastError() => _lastError;

        /// <summary>
        /// Envía el PDF de la cotización a un destinatario (contratante o asegurado), con el asesor y supervisores en copia oculta.
        /// Plantilla: Others/EmailTemplates/cotizacion.html. Remitente: clave EmailDefaultFrom.
        /// </summary>
        /// <remarks>
        /// Origen: EmailService.SendQuotationEmail del legado. Igual que allí, el parámetro fileName se ignora:
        /// el adjunto siempre se llama Cotizacion_{quotationNumber}.pdf.
        /// </remarks>
        public async Task<bool> SendQuotationEmail(string recipientEmail, string pdfBase64Content, string quotationNumber, string fileName = null,
            string receiverName = null, string advisorName = null, string advisorEmail = null, List<string> bccExtra = null)
        {
            try
            {
                LogControl.save("SendQuotationEmail", $"Iniciando envío de cotización {quotationNumber} a {recipientEmail.Trim()}", "1");

                if (string.IsNullOrEmpty(_emailApiUrl))
                {
                    _lastError = "URL del servicio de email no configurada";
                    LogControl.save("SendQuotationEmail", _lastError, "3");
                    return false;
                }

                string safeName = string.IsNullOrWhiteSpace(receiverName) ? "Cliente" : receiverName.Trim();
                string safeAsesorName = string.IsNullOrWhiteSpace(advisorName) ? "NOMBRE ASESOR" : advisorName.Trim();
                string safeAsesorEmail = string.IsNullOrWhiteSpace(advisorEmail) ? "CORREO ASESOR" : BreakEmailAutoLink(advisorEmail);

                // En .NET Framework era AppDomain.CurrentDomain.BaseDirectory (raíz del sitio); aquí es la carpeta de salida.
                var templatePath = Path.Combine(AppContext.BaseDirectory, "Others", "EmailTemplates", "cotizacion.html");
                var htmlBody = File.ReadAllText(templatePath);

                var htmlBodyReplace = htmlBody
                    .Replace("{{asesor_nombre}}", safeAsesorName)
                    .Replace("{{correo}}", safeAsesorEmail)
                    .Replace("[Nombre]", safeName);

                var bcc = new List<string>();
                if (bccExtra != null && bccExtra.Count > 0)
                {
                    foreach (var mail in bccExtra)
                        if (!string.IsNullOrWhiteSpace(mail) &&
                            !bcc.Any(x => string.Equals(x, mail, StringComparison.OrdinalIgnoreCase)))
                            bcc.Add(mail.Trim());
                }

                fileName = string.IsNullOrEmpty(quotationNumber) ? "Cotizacion.pdf" : $"Cotizacion_{quotationNumber}.pdf";

                // El legado detectaba la clave faltante por el texto de la excepción que devolvía obtainConfig
                // ("Referencia a objeto..."); aquí obtainConfig devuelve "" cuando la clave no existe.
                string fromEmail = ELog.obtainConfig("EmailDefaultFrom");
                if (string.IsNullOrEmpty(fromEmail) || fromEmail.Contains("Referencia a objeto") || fromEmail.Contains("Exception"))
                {
                    LogControl.save("SendQuotationEmail", "EmailDefaultFrom retornó un error, usando valor fijo", "2");
                    return false;
                }

                // Paridad: en el legado EmailSupervisor se lee pero la copia (cc) está comentada; el cc va vacío.
                var ccList = new List<string>();

                var emailRequest = new EmailRequest
                {
                    header = new EmailHeader
                    {
                        from = fromEmail,
                        to = new List<string> { recipientEmail.Trim() },
                        replyTo = new List<string>(),
                        cc = ccList,
                        bcc = bcc,
                        subject = $"Cotización Vida Inversión Global Protecta Nro. {quotationNumber}"
                    },
                    body = new EmailBody
                    {
                        htmlBody = htmlBodyReplace,
                        plainText = $"Cotización N° {quotationNumber}\n\nEstimado cliente,\n\nAdjunto encontrará su cotización solicitada.\n\nSaludos cordiales."
                    },
                    attachments = new List<EmailAttachment>
                    {
                        new EmailAttachment
                        {
                            filename = fileName,
                            content = pdfBase64Content,
                            mimeType = "application/pdf"
                        }
                    },
                    isToExternalReceiver = false
                };

                var json = JsonHelper.Serialize(emailRequest);
                LogControl.save("SendQuotationEmail", "Preparando request a Amazon SES", "1");

                string jsonForLog = json.Replace(pdfBase64Content, $"[Base64 Content - {pdfBase64Content.Length} characters]");
                LogControl.save("SendQuotationEmail", $"Request (parcial): {jsonForLog.Substring(0, Math.Min(1000, jsonForLog.Length))}", "1");

                var response = await _webServiceUtil.InvocarServicioEmail(json, _emailApiUrl);
                LogControl.save("SendQuotationEmail", $"Respuesta de Amazon SES: {response}", "1");

                if (string.IsNullOrEmpty(response))
                {
                    _lastError = "Sin respuesta del servicio";
                    LogControl.save("SendQuotationEmail", $"Error al enviar cotización {quotationNumber}: {_lastError}", "3");
                    return false;
                }

                var success = !response.Contains("error") && !response.Contains("Error");
                if (success)
                {
                    _lastError = null;
                    LogControl.save("SendQuotationEmail", $"Cotización {quotationNumber} enviada exitosamente a {recipientEmail}", "1");
                }
                else
                {
                    _lastError = response;
                    LogControl.save("SendQuotationEmail", $"Error al enviar cotización {quotationNumber}: {response}", "3");
                }

                return success;
            }
            catch (Exception ex)
            {
                _lastError = ex.Message;
                LogControl.save("SendQuotationEmail", $"Error al enviar cotización {quotationNumber}: {ex}", "3");
                return false;
            }
        }

        /// <summary>Evita que el cliente de correo convierta el email del asesor en enlace (inserta espacios de ancho cero).</summary>
        private static string BreakEmailAutoLink(string email)
        {
            if (string.IsNullOrWhiteSpace(email)) return email;
            return email.Trim()
                .Replace("@", "@&#8203;")
                .Replace(".", "&#8203;.");
        }
    }
}
