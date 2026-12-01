using DocumentFormat.OpenXml.Packaging;

using PdfSharp.Pdf;
using System;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Net.Http;
using System.Runtime.InteropServices;
using System.Text;
using System.Xml.Linq;
using WSPlataforma.Entities.HistoryCreditServiceModel.BindingModel;
using WSPlataforma.Entities.PrintPolicyModel;

namespace WSPlataforma.Util.PrintPolicyUtility
{
    public class PrintGenerateUtil
    {
        private const string alphabet = "abcdefghijklmnopqrstuvwxyz";
        private int count;
        private int correlativeNumber;

        public static bool IsDirectoryEmpty(string pathName)
        {
            return !Directory.EnumerateFileSystemEntries(pathName).Any();
        }

        public static void deleteAllFiles(string pathName)
        {
            DirectoryInfo di = new DirectoryInfo(pathName);

            foreach (FileInfo file in di.GetFiles())
            {
                file.Delete();
            }
            foreach (DirectoryInfo dir in di.GetDirectories())
            {
                dir.Delete(true);
            }
        }

        public static void zipFiles(string pathCertificateFileName, string pathFileName)
        {
            try
            {
                //ELog.save("zipFiles", "pathCertificateFileName" + pathCertificateFileName);
                //ELog.save("zipFiles", "pathFileName" + pathFileName);
                using (var conn = NetworkConnectionManager.Instance.Connect(@"\\Prtsrvnasapp\PRD", ELog.obtainConfig("usrNAS"), ELog.obtainConfig("pwdNAS"), makePersistent: true))
                {
                    if (File.Exists(pathFileName))
                        File.Delete(pathFileName);
                    ZipFile.CreateFromDirectory(pathCertificateFileName, pathFileName);
                }

            }
            catch (Exception)
            {
                throw;
            }
        }
        public string getCorrelativeAlphabet()
        {
            string stralphabet = alphabet.Substring(count, 1).ToString();
            count++;
            return stralphabet;
        }

        public int getCorrelativeNumber()
        {
            correlativeNumber++;
            return correlativeNumber;
        }

        public static string RemoveDiacritics(string text)
        {
            var normalizedString = text.Normalize(NormalizationForm.FormD);
            var stringBuilder = new StringBuilder();

            foreach (var c in normalizedString)
            {
                var unicodeCategory = CharUnicodeInfo.GetUnicodeCategory(c);
                if (unicodeCategory != UnicodeCategory.NonSpacingMark)
                {
                    stringBuilder.Append(c);
                }
            }

            return stringBuilder.ToString().Normalize(NormalizationForm.FormC);
        }

        //public static PrintEnum.Condicionado validateDocumetType(dynamic NCOD_CONDICIONADO)
        //{
        //    try
        //    {
        //        if ((int)PrintEnum.Condicionado.SOLICITUD == NCOD_CONDICIONADO)
        //            return PrintEnum.Condicionado.SOLICITUD;
        //        else if ((int)PrintEnum.Condicionado.SOLICITUD_LEY == NCOD_CONDICIONADO)
        //            return PrintEnum.Condicionado.SOLICITUD_LEY;
        //        else if ((int)PrintEnum.Condicionado.SOLICITUD_COMPLETO == NCOD_CONDICIONADO)
        //            return PrintEnum.Condicionado.SOLICITUD_COMPLETO;
        //        else if ((int)PrintEnum.Condicionado.SOLICITUD_ESPECIAL == NCOD_CONDICIONADO)
        //            return PrintEnum.Condicionado.SOLICITUD_ESPECIAL;
        //        else if ((int)PrintEnum.Condicionado.CONDICIONES_PARTICULARES == NCOD_CONDICIONADO)
        //            return PrintEnum.Condicionado.CONDICIONES_PARTICULARES;
        //        else if ((int)PrintEnum.Condicionado.CONDICIONES_GENERALES == NCOD_CONDICIONADO)
        //            return PrintEnum.Condicionado.CONDICIONES_GENERALES;
        //        else if ((int)PrintEnum.Condicionado.POLIZA_ELECTRONICA == NCOD_CONDICIONADO)
        //            return PrintEnum.Condicionado.POLIZA_ELECTRONICA;
        //        else if ((int)PrintEnum.Condicionado.CLAUSULAS_ADICIONALES == NCOD_CONDICIONADO)
        //            return PrintEnum.Condicionado.CLAUSULAS_ADICIONALES;
        //        else if ((int)PrintEnum.Condicionado.CLAUSULAS_ADICIONALES_BASICO == NCOD_CONDICIONADO)
        //            return PrintEnum.Condicionado.CLAUSULAS_ADICIONALES_BASICO;
        //        else if ((int)PrintEnum.Condicionado.CLAUSULAS_ADICIONALES_COMPLETO == NCOD_CONDICIONADO)
        //            return PrintEnum.Condicionado.CLAUSULAS_ADICIONALES_COMPLETO;
        //        else if ((int)PrintEnum.Condicionado.CLAUSULAS_ADICIONALES_ESPECIAL == NCOD_CONDICIONADO)
        //            return PrintEnum.Condicionado.CLAUSULAS_ADICIONALES_ESPECIAL;
        //        else if ((int)PrintEnum.Condicionado.RESUMEN == NCOD_CONDICIONADO)
        //            return PrintEnum.Condicionado.RESUMEN;
        //        else if ((int)PrintEnum.Condicionado.RESUMEN_BASICO == NCOD_CONDICIONADO)
        //            return PrintEnum.Condicionado.RESUMEN_BASICO;
        //        else if ((int)PrintEnum.Condicionado.RESUMEN_COMPLETO == NCOD_CONDICIONADO)
        //            return PrintEnum.Condicionado.RESUMEN_COMPLETO;
        //        else if ((int)PrintEnum.Condicionado.RESUMEN_ESPECIAL == NCOD_CONDICIONADO)
        //            return PrintEnum.Condicionado.RESUMEN_ESPECIAL;
        //        else if ((int)PrintEnum.Condicionado.CONSTANCIA_ASEGURADO == NCOD_CONDICIONADO)
        //            return PrintEnum.Condicionado.CONSTANCIA_ASEGURADO;
        //        else if ((int)PrintEnum.Condicionado.CONSTANCIA_ASEGURADO_AP == NCOD_CONDICIONADO)
        //            return PrintEnum.Condicionado.CONSTANCIA_ASEGURADO_AP;
        //        else if ((int)PrintEnum.Condicionado.CONSTANCIA_PROVISIONAL_VL == NCOD_CONDICIONADO)
        //            return PrintEnum.Condicionado.CONSTANCIA_PROVISIONAL_VL;
        //        else if ((int)PrintEnum.Condicionado.CONSTANCIA_PROVISIONAL_SCTR == NCOD_CONDICIONADO)
        //            return PrintEnum.Condicionado.CONSTANCIA_PROVISIONAL_SCTR;
        //        else if ((int)PrintEnum.Condicionado.CERTIFICADO == NCOD_CONDICIONADO)
        //            return PrintEnum.Condicionado.CERTIFICADO;
        //        else if ((int)PrintEnum.Condicionado.CERTIFICADO_BASICO == NCOD_CONDICIONADO)
        //            return PrintEnum.Condicionado.CERTIFICADO_BASICO;
        //        else if ((int)PrintEnum.Condicionado.CERTIFICADO_COMPLETO == NCOD_CONDICIONADO)
        //            return PrintEnum.Condicionado.CERTIFICADO_COMPLETO;
        //        else if ((int)PrintEnum.Condicionado.CERTIFICADO_ESPECIAL == NCOD_CONDICIONADO)
        //            return PrintEnum.Condicionado.CERTIFICADO_ESPECIAL;
        //        else if ((int)PrintEnum.Condicionado.ENDORSEMENT == NCOD_CONDICIONADO)
        //            return PrintEnum.Condicionado.ENDORSEMENT;
        //        else if ((int)PrintEnum.Condicionado.ENDOSO_INCLUSION_AP == NCOD_CONDICIONADO)
        //            return PrintEnum.Condicionado.ENDOSO_INCLUSION_AP;
        //        else if ((int)PrintEnum.Condicionado.ENDOSO_INCLUSION_VIAJES_AP == NCOD_CONDICIONADO)
        //            return PrintEnum.Condicionado.ENDOSO_INCLUSION_VIAJES_AP;
        //        else if ((int)PrintEnum.Condicionado.ENDOSO_RENOVACION_AP == NCOD_CONDICIONADO)
        //            return PrintEnum.Condicionado.ENDOSO_RENOVACION_AP;
        //        else if ((int)PrintEnum.Condicionado.COTIZACION_PLAN_BASICO == NCOD_CONDICIONADO)
        //            return PrintEnum.Condicionado.COTIZACION_PLAN_BASICO;
        //        else if ((int)PrintEnum.Condicionado.COTIZACION_PLAN_COMPLETO == NCOD_CONDICIONADO)
        //            return PrintEnum.Condicionado.COTIZACION_PLAN_COMPLETO;
        //        else if ((int)PrintEnum.Condicionado.COTIZACION_PLAN_ESPECIAL == NCOD_CONDICIONADO)
        //            return PrintEnum.Condicionado.COTIZACION_PLAN_ESPECIAL;
        //        else if ((int)PrintEnum.Condicionado.EECC == NCOD_CONDICIONADO)
        //            return PrintEnum.Condicionado.EECC;
        //        else if ((int)PrintEnum.Condicionado.COVID_INDEMNIZACION == NCOD_CONDICIONADO)
        //            return PrintEnum.Condicionado.COVID_INDEMNIZACION;
        //        else if ((int)PrintEnum.Condicionado.COVID_CON_ESPECIAL == NCOD_CONDICIONADO)
        //            return PrintEnum.Condicionado.COVID_CON_ESPECIAL;
        //        else if ((int)PrintEnum.Condicionado.COVID_CON_GENERAL == NCOD_CONDICIONADO)
        //            return PrintEnum.Condicionado.COVID_CON_GENERAL;
        //        else if ((int)PrintEnum.Condicionado.COVID_CON_PARTICULAR == NCOD_CONDICIONADO)
        //            return PrintEnum.Condicionado.COVID_CON_PARTICULAR;
        //        else if ((int)PrintEnum.Condicionado.COVID_RESUMEN == NCOD_CONDICIONADO)
        //            return PrintEnum.Condicionado.COVID_RESUMEN;
        //        else if ((int)PrintEnum.Condicionado.COVID_SOLICITUD == NCOD_CONDICIONADO)
        //            return PrintEnum.Condicionado.COVID_SOLICITUD;
        //        else if ((int)PrintEnum.Condicionado.COVID_SOLICITUD_N == NCOD_CONDICIONADO)
        //            return PrintEnum.Condicionado.COVID_SOLICITUD_N;
        //        else if ((int)PrintEnum.Condicionado.COVID_CERTIFICADO == NCOD_CONDICIONADO)
        //            return PrintEnum.Condicionado.COVID_CERTIFICADO;
        //        else if ((int)PrintEnum.Condicionado.EXCLUSION_VL == NCOD_CONDICIONADO)
        //            return PrintEnum.Condicionado.EXCLUSION_VL;
        //        else if ((int)PrintEnum.Condicionado.CONSTANCIA_EXCLUSION_AP == NCOD_CONDICIONADO)
        //            return PrintEnum.Condicionado.CONSTANCIA_EXCLUSION_AP;
        //        else if ((int)PrintEnum.Condicionado.COBERTURA_EXCEDENTE == NCOD_CONDICIONADO)
        //            return PrintEnum.Condicionado.COBERTURA_EXCEDENTE;
        //        else if ((int)PrintEnum.Condicionado.ENDOSO == NCOD_CONDICIONADO)
        //            return PrintEnum.Condicionado.ENDOSO;
        //        else if ((int)PrintEnum.Condicionado.ENDOSO_POLIZA == NCOD_CONDICIONADO)
        //            return PrintEnum.Condicionado.ENDOSO_POLIZA;
        //        else if ((int)PrintEnum.Condicionado.ENDOSO_MODIFIC_REM == NCOD_CONDICIONADO)
        //            return PrintEnum.Condicionado.ENDOSO_MODIFIC_REM;
        //        /*INI RQ-IMPL-CUADRO-POLICY-SCTR MARC*/
        //        else if ((int)PrintEnum.Condicionado.CONDICIONES_GENERALES_SCTR == NCOD_CONDICIONADO)
        //            return PrintEnum.Condicionado.CONDICIONES_GENERALES_SCTR;
        //        else if ((int)PrintEnum.Condicionado.CONDICIONES_PARTICULARES_SCTR == NCOD_CONDICIONADO)
        //            return PrintEnum.Condicionado.CONDICIONES_PARTICULARES_SCTR;
        //        else if ((int)PrintEnum.Condicionado.RESUMEN_SCTR == NCOD_CONDICIONADO)
        //            return PrintEnum.Condicionado.RESUMEN_SCTR;
        //        else if ((int)PrintEnum.Condicionado.SOLICITUD_SCTR == NCOD_CONDICIONADO)
        //            return PrintEnum.Condicionado.SOLICITUD_SCTR;
        //        else if ((int)PrintEnum.Condicionado.SOLICITUD_SCTR_SIN_SUELDO == NCOD_CONDICIONADO)
        //            return PrintEnum.Condicionado.SOLICITUD_SCTR_SIN_SUELDO;
        //        else if ((int)PrintEnum.Condicionado.CERTIFICADO_SCTR == NCOD_CONDICIONADO)
        //            return PrintEnum.Condicionado.CERTIFICADO_SCTR;
        //        /*FIN RQ-IMPL-CUADRO-POLICY-SCTR MARC*/
        //        /*INI RQ-IMPL-CUADRO-POLICY-AP OCBB 06-04-2021*/
        //        else if ((int)PrintEnum.Condicionado.CONDICIONES_ESPECIALES_AP == NCOD_CONDICIONADO)
        //            return PrintEnum.Condicionado.CONDICIONES_ESPECIALES_AP;
        //        else if ((int)PrintEnum.Condicionado.CONDICIONES_GENERALES_AP == NCOD_CONDICIONADO)
        //            return PrintEnum.Condicionado.CONDICIONES_GENERALES_AP;
        //        else if ((int)PrintEnum.Condicionado.CONDICIONES_PARTICULARES_AP == NCOD_CONDICIONADO)
        //            return PrintEnum.Condicionado.CONDICIONES_PARTICULARES_AP;
        //        else if ((int)PrintEnum.Condicionado.RESUMEN_AP == NCOD_CONDICIONADO)
        //            return PrintEnum.Condicionado.RESUMEN_AP;
        //        else if ((int)PrintEnum.Condicionado.SOLICITUD_AP == NCOD_CONDICIONADO)
        //            return PrintEnum.Condicionado.SOLICITUD_AP;
        //        else if ((int)PrintEnum.Condicionado.SOLICITUD_CERTIFICADO_AP == NCOD_CONDICIONADO)
        //            return PrintEnum.Condicionado.SOLICITUD_CERTIFICADO_AP;
        //        else if ((int)PrintEnum.Condicionado.CERTIFICADO_AP == NCOD_CONDICIONADO)
        //            return PrintEnum.Condicionado.CERTIFICADO_AP;
        //        else if ((int)PrintEnum.Condicionado.CONSTANCIA_ANULACION_AP == NCOD_CONDICIONADO)
        //            return PrintEnum.Condicionado.CONSTANCIA_ANULACION_AP;
        //        /*FIN RQ-IMPL-CUADRO-POLICY-AP OCBB*/
        //        /*INI RQ-IMPL-CUADRO-POLICY-VILP OCBB*/
        //        else if ((int)PrintEnum.Condicionado.CONDICIONES_GENERALES_VILP == NCOD_CONDICIONADO)
        //            return PrintEnum.Condicionado.CONDICIONES_GENERALES_VILP;

        //        else if ((int)PrintEnum.Condicionado.CONDICIONES_PARTICULARES_VILP == NCOD_CONDICIONADO)
        //            return PrintEnum.Condicionado.CONDICIONES_PARTICULARES_VILP;

        //        else if ((int)PrintEnum.Condicionado.RESUMEN_VILP == NCOD_CONDICIONADO)
        //            return PrintEnum.Condicionado.RESUMEN_VILP;

        //        else if ((int)PrintEnum.Condicionado.SOLICITUD_VILP == NCOD_CONDICIONADO)
        //            return PrintEnum.Condicionado.SOLICITUD_VILP;

        //        /*FIN RQ-IMPL-CUADRO-POLICY-VILP OCBB*/
        //        else if ((int)PrintEnum.Condicionado.CONDICIONES_PARTICULARES_VG == NCOD_CONDICIONADO)
        //            return PrintEnum.Condicionado.CONDICIONES_PARTICULARES_VG;
        //        else if ((int)PrintEnum.Condicionado.CONDICIONES_ESPECIALES_VG == NCOD_CONDICIONADO)
        //            return PrintEnum.Condicionado.CONDICIONES_ESPECIALES_VG;
        //        else if ((int)PrintEnum.Condicionado.CONDICIONES_GENERALES_VG == NCOD_CONDICIONADO)
        //            return PrintEnum.Condicionado.CONDICIONES_GENERALES_VG;
        //        else if ((int)PrintEnum.Condicionado.RESUMEN_VG == NCOD_CONDICIONADO)
        //            return PrintEnum.Condicionado.RESUMEN_VG;
        //        else if ((int)PrintEnum.Condicionado.SOLICITUD_VG == NCOD_CONDICIONADO)
        //            return PrintEnum.Condicionado.SOLICITUD_VG;
        //        else if ((int)PrintEnum.Condicionado.CERTIFICADO_VG == NCOD_CONDICIONADO)
        //            return PrintEnum.Condicionado.CERTIFICADO_VG;
        //        else if ((int)PrintEnum.Condicionado.CONSTANCIA_EXCLUSION_VG == NCOD_CONDICIONADO)
        //            return PrintEnum.Condicionado.CONSTANCIA_EXCLUSION_VG;
        //        else
        //            return PrintEnum.Condicionado.DEFAULT;
        //    }
        //    catch (Exception ex)
        //    {
        //        throw ex;
        //    }
        //}

        public static void CopyPages(PdfDocument from, PdfDocument to)
        {
            for (int i = 0; i < from.PageCount; i++)
            {
                to.AddPage(from.Pages[i]);
            }
        }

        public static PrintEnum.PrintState convertWordToPdf2VDP(string pathTemp, string pathNameFileDoc, string pathNameFilePDF)
        {
            try
            {
                using (var conn = NetworkConnectionManager.Instance.Connect(@"\\Prtsrvnasapp\PRD", ELog.obtainConfig("usrNAS"), ELog.obtainConfig("pwdNAS"), makePersistent: true))
                {
                    WordToPdf pdf = new WordToPdf();
                    if (!Directory.Exists(pathTemp))
                    {
                        Directory.CreateDirectory(pathTemp);
                    }

                    string apiUrl = ELog.obtainConfig("GeneradorPDFATP");
                    ResponsePrintVM printResponse = Convert2PDF(apiUrl, pathTemp + "\\", pathNameFileDoc, pathNameFilePDF);

                    if (printResponse == null)
                    {
                        return PrintEnum.PrintState.INCORRECT;
                    }
                }
            }
            catch (Exception ex)
            {
                LogControl.save("convertWordToPdf2VDP", $"convertWordToPdf error: \n{ex.ToString()}", "3", "Documentos");
                throw;
            }

            return PrintEnum.PrintState.CORRECT;
        }

        //llamada a la apu

        public static ResponsePrintVM Convert2PDF(string apiUrl, string pathTemp, string pathNameFileTemplateTemp, string pathNameFilePDF)
        {
            try
            {
                using (HttpClient httpClient = new HttpClient())
                {
                    string apiUrlWithParams = $"{apiUrl}?pathTemp={Uri.EscapeDataString(pathTemp)}&pathNameFileTemplateTemp={Uri.EscapeDataString(pathNameFileTemplateTemp)}&pathNameFilePDF={Uri.EscapeDataString(pathNameFilePDF)}";
                    HttpResponseMessage response = httpClient.GetAsync(apiUrlWithParams).Result;

                    if (response.IsSuccessStatusCode)
                    {
                        string responseBody = response.Content.ReadAsStringAsync().Result;
                        var printResponse = JsonHelper.Deserialize<ResponsePrintVM>(responseBody);
                        return printResponse;
                    }
                    else
                    {
                        return null;
                    }
                }
            }
            catch (HttpRequestException)
            {
                return null;
            }
        }

        //remover la lincencia

        public static void RemoveAdvertisingNuevo(string fileTemp)
        {

            try
            {
                using (var document = WordprocessingDocument.Open(fileTemp, true))
                {
                    string docText = null;
                    using (StreamReader sr = new StreamReader(document.MainDocumentPart.GetStream()))
                    {
                        docText = sr.ReadToEnd();
                    }

                    docText = docText.Replace("Unlicensed version. Please register @ templater.info", "");

                    using (StreamWriter sw = new StreamWriter(document.MainDocumentPart.GetStream(FileMode.Create)))
                    {
                        sw.Write(docText);
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }

        }

        // NUEVO PDF

        public static void executeWSExperia(ConsultBM consultBM)
        {
            try
            {
                string arguments = string.Format(@"{0}|{1}|{2}|{3}|{4}|{5}|{6}|{7}|{8}", "", "", "ToExperia", consultBM.tipoid, consultBM.id, consultBM.papellido, consultBM.sclient, consultBM.usercode, ELog.obtainConfig("systemCode"));

                using (var process = new Process { StartInfo = new ProcessStartInfo { FileName = ELog.obtainConfig("pathImpresionExe"), Arguments = arguments } })
                {
                    process.Start();
                    process.WaitForExit(5000);
                }
            }
            catch (Exception ex)
            {
                LogControl.save("executeWSExperia", ex.ToString(), "3");
                throw;
            }
        }

        public static bool validateFileExists(string pathNameFile)
        {
            try
            {
                using (var conn = NetworkConnectionManager.Instance.Connect(@"\\Prtsrvnasapp\PRD", ELog.obtainConfig("usrNAS"), ELog.obtainConfig("pwdNAS"), makePersistent: true))
                {
                    return File.Exists(pathNameFile);
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public static PrintEnum.PrintState convertWordToPdf(string pathTemp, string pathNameFileDoc, string pathNameFilePDF)
        {
            try
            {
                WordToPdf pdf = new WordToPdf();
                if (!Directory.Exists(pathTemp))
                {
                    Directory.CreateDirectory(pathTemp);
                }

                convertWordToPdf2VDP(pathTemp, pathNameFileDoc, pathNameFilePDF);
            }
            catch (Exception ex)
            {
                LogControl.save("convertWordToPdf", $"convertWordToPdf error: \n{ex.ToString()}", "3");
                throw;
            }

            return PrintEnum.PrintState.CORRECT;
        }

        private static readonly XName RID = XName.Get("id", "http://schemas.openxmlformats.org/officeDocument/2006/relationships");
        private static readonly XName WID = XName.Get("id", "http://schemas.openxmlformats.org/wordprocessingml/2006/main");
        private static readonly XName Embed = XName.Get("embed", "http://schemas.openxmlformats.org/officeDocument/2006/relationships");

        public static bool HasIdReference(XElement node)
        {
            if (node.Attribute(RID) != null
                || node.Attribute(WID) != null
                || node.Attribute(Embed) != null) return true;
            foreach (var child in node.Descendants())
            {
                if (HasIdReference(child))
                    return true;
            }
            return false;
        }

        public static XElement ExtractDocumentBody(string pathTemplate)
        {
            using (var stream = File.Open(pathTemplate, FileMode.Open))
            {
                var package = System.IO.Packaging.Package.Open(stream, FileMode.Open, FileAccess.Read);
                return XElement.Load(package.GetPart(new Uri("/word/document.xml", UriKind.Relative)).GetStream());
            }
        }
    }

    public class ActiveDirectoryHelper
    {
        [DllImport("advapi32.dll", SetLastError = true)]
        private static extern bool LogonUser(
            string lpszUsername,
            string lpszDomain,
            string lpszPassword,
            int dwLogonType,
            int dwLogonProvider,
            out IntPtr phToken
            );

        [DllImport("kernel32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool CloseHandle(IntPtr hObject);

        public static bool Authenticate(string userName, string password, string domain)
        {
            IntPtr token;
            LogonUser(userName, domain, password, 2, 0, out token);

            bool isAuthenticated = token != IntPtr.Zero;

            CloseHandle(token);

            return isAuthenticated;
        }

        public IntPtr GetAuthenticationHandle(string userName, string password, string domain)
        {
            IntPtr token;
            LogonUser(userName, domain, password, 9, 0, out token);
            return token;
        }
    }
}
