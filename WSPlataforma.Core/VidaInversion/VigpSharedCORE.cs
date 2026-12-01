using System.IO;
using System.Linq;
using WSPlataforma.DA.VidaInversion;
using WSPlataforma.Entities.SharedModel.BindingModel;
using WSPlataforma.Util;

namespace WSPlataforma.Core.VidaInversion
{
    /// <summary>
    /// Resultado de la descarga de un documento: el PDF (StatusCode 200) o el código HTTP y mensaje de error.
    /// No se serializa; el controlador lo convierte en la respuesta HTTP.
    /// </summary>
    public class VigpFileDownloadResult
    {
        public int StatusCode { get; set; }
        public string Message { get; set; }
        public byte[] Content { get; set; }
        public string FileName { get; set; }

        public static VigpFileDownloadResult Error(int statusCode, string message) =>
            new VigpFileDownloadResult { StatusCode = statusCode, Message = message };
    }

    /// <summary>
    /// Descarga de documentos de la cotización VIGP desde el NAS.
    /// Origen: shared-kuntur-backend/WSPlataforma/Controllers/SharedController.cs (DownloadQuotationDocuments; la lógica
    /// estaba en el controlador) y SharedCORE.ValidateUserXProductChannel.
    /// </summary>
    public class VigpSharedCORE
    {
        // Perfiles que pueden descargar documentos (igual que el legado).
        private static readonly string[] AllowedProfiles = { "195", "192", "196", "191", "194" };

        private readonly VigpSharedDA _sharedDA;

        public VigpSharedCORE(VigpSharedDA sharedDA)
        {
            _sharedDA = sharedDA;
        }

        /// <summary>
        /// Valida usuario × canal-producto y perfil, y lee {pathRutaDocumentosVIGP}{QuotationNumber}/{FilePath}/{FilePath}.pdf.
        /// </summary>
        /// <remarks>
        /// SP: PKG_PD_PROCCES_QUOTATION_VIGP.VALIDATE_USER_X_PRODUCT_CHANNEL. NAS: se conecta a pathMainNAS con usrNAS/pwdNAS.
        /// Paridad: el orden de validaciones es el del legado (la de parámetros va después de la del SP y del perfil).
        /// Las excepciones se propagan; el controlador responde 500 "Error interno".
        /// </remarks>
        public VigpFileDownloadResult DownloadQuotationDocuments(FileDownloadBM request)
        {
            // Validar que el usuario tenga acceso al producto solicitado
            var validUser = _sharedDA.ValidateUserXProductChannel(request);
            if (validUser.P_COD_ERR != 0)
                return VigpFileDownloadResult.Error(400, validUser.P_MESSAGE);

            // Validar que el perfil pueda acceder a este método
            if (!AllowedProfiles.Contains(request.CodProfile))
                return VigpFileDownloadResult.Error(400, "El usuario no tiene un perfil permitido para esta acción");

            string mainNas = ELog.obtainConfig("pathMainNAS");

            if (string.IsNullOrEmpty(request.QuotationNumber) || string.IsNullOrEmpty(request.FilePath) || string.IsNullOrEmpty(request.NidUser))
                return VigpFileDownloadResult.Error(400, "Parámetros incompletos");

            using (NetworkConnectionManager.Instance.Connect(mainNas, ELog.obtainConfig("usrNAS"), ELog.obtainConfig("pwdNAS"), makePersistent: true))
            {
                string basePath = ELog.obtainConfig("pathRutaDocumentosVIGP");

                if (string.IsNullOrEmpty(basePath))
                {
                    LogControl.save("DownloadQuotationDocuments", "No se encontró la configuración 'pathRutaDocumentosVIGP'", "2");
                    return VigpFileDownloadResult.Error(404, "Ruta de documento no encontrada");
                }

                // Paridad: FilePath llega del front y se usa tal cual en la ruta (sin sanear), como en el legado.
                string filePath = $"{basePath}{request.QuotationNumber}/{request.FilePath}/{request.FilePath}.pdf";

                if (!File.Exists(filePath))
                {
                    LogControl.save("DownloadQuotationDocuments", $"Archivo no encontrado: {filePath}", "3");
                    return VigpFileDownloadResult.Error(404, "Documento no encontrado");
                }

                return new VigpFileDownloadResult
                {
                    StatusCode = 200,
                    Content = File.ReadAllBytes(filePath),
                    FileName = request.FilePath == "Cotizacion_vigp_template"
                        ? $"Cotizacion_{request.QuotationNumber}.pdf"
                        : $"{request.FilePath}.pdf"
                };
            }
        }
    }
}
