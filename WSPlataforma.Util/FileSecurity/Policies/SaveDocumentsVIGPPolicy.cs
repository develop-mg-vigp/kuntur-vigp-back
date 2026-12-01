using System;
using System.Collections.Generic;

namespace WSPlataforma.Util
{
    public class SaveDocumentsVIGPPolicy : IFileValidationPolicy
    {
        // [MIGRACIÓN VIGP]: lector de SP_REA_PARAM_CONFIG. Por defecto Generic.GetParamConfig (cnxStringOracleTIMEP);
        // en este repo esa conexión apunta a DBNCVL, así que el módulo VIGP pasa el lector de INSUDB@VISUALTIME7
        // (VidaInversionDABase.GetParamConfig), que es donde el legado leía SIZE_IMG, SIZE_DOC y UPLOAD_RATE_LIMIT_*.
        private readonly Func<string, string> _getParamConfig;

        public SaveDocumentsVIGPPolicy() : this(null)
        {
        }

        public SaveDocumentsVIGPPolicy(Func<string, string> getParamConfig)
        {
            _getParamConfig = getParamConfig ?? (key => new Generic().GetParamConfig(key));
        }

        public FileValidationContext BuildContext()
        {
            var getParam = _getParamConfig;

            return new FileValidationContext
            {
                AllowedExtensions = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
                {
                    ".pdf", ".png", ".bmp", ".tif", ".tiff",
                    ".jpeg", ".jpg", ".doc", ".docx", ".xls", ".xlsx"
                },
                ImageExtensions = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
                {
                    ".png", ".bmp", ".tif", ".tiff", ".jpeg", ".jpg"
                },
                DocumentExtensions = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
                {
                    ".pdf", ".doc", ".docx", ".xls", ".xlsx"
                },
                AllowedMimeTypes = BuildAllowedMimeTypes(),
                AllowedFileSignatures = BuildAllowedSignatures(),
                DangerousInnerExtensions = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
                {
                    ".exe", ".dll", ".com", ".bat", ".cmd", ".msi", ".js", ".jse",
                    ".vbs", ".vbe", ".ps1", ".psm1", ".scr", ".hta", ".jar"
                },
                UploadRateLimitSettings = new UploadRateLimitSettings
                {
                    MaxRequests = SafeGetIntParam(getParam, "UPLOAD_RATE_LIMIT_MAX_REQUESTS", 10),
                    WindowSeconds = SafeGetIntParam(getParam, "UPLOAD_RATE_LIMIT_WINDOW_SECONDS", 60),
                    IsEnabled = true
                },
                MaxImageBytes = FileSecurityService.MbToBytesOrDefault(getParam("SIZE_IMG"), 1),
                MaxDocumentBytes = FileSecurityService.MbToBytesOrDefault(getParam("SIZE_DOC"), 1)
            };
        }

        public IEnumerable<IFileValidator> GetValidators()
        {
            return new IFileValidator[]
            {
                new FileNameValidator(),
                new ExtensionValidator(),
                new FileSizeValidator(),
                new MimeSignatureValidator(),
                new MaliciousContentValidator()
            };
        }

        private static IDictionary<string, ISet<string>> BuildAllowedMimeTypes()
        {
            return new Dictionary<string, ISet<string>>(StringComparer.OrdinalIgnoreCase)
            {
                { ".pdf", NewSet("application/pdf", "application/octet-stream") },
                { ".png", NewSet("image/png", "application/octet-stream") },
                { ".bmp", NewSet("image/bmp", "image/x-ms-bmp", "application/octet-stream") },
                { ".tif", NewSet("image/tiff", "application/octet-stream") },
                { ".tiff", NewSet("image/tiff", "application/octet-stream") },
                { ".jpeg", NewSet("image/jpeg", "image/pjpeg", "application/octet-stream") },
                { ".jpg", NewSet("image/jpeg", "image/pjpeg", "application/octet-stream") },
                { ".doc", NewSet("application/msword", "application/octet-stream") },
                { ".docx", NewSet("application/vnd.openxmlformats-officedocument.wordprocessingml.document", "application/zip", "application/octet-stream") },
                { ".xls", NewSet("application/vnd.ms-excel", "application/octet-stream") },
                { ".xlsx", NewSet("application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "application/zip", "application/octet-stream") }
            };
        }

        private static IDictionary<string, byte[][]> BuildAllowedSignatures()
        {
            return new Dictionary<string, byte[][]>(StringComparer.OrdinalIgnoreCase)
            {
                { ".pdf", new[] { Hex("25 50 44 46") } },
                { ".png", new[] { Hex("89 50 4E 47 0D 0A 1A 0A") } },
                { ".bmp", new[] { Hex("42 4D") } },
                { ".tif", new[] { Hex("49 49 2A 00"), Hex("4D 4D 00 2A") } },
                { ".tiff", new[] { Hex("49 49 2A 00"), Hex("4D 4D 00 2A") } },
                { ".jpeg", new[] { Hex("FF D8 FF") } },
                { ".jpg", new[] { Hex("FF D8 FF") } },
                { ".doc", new[] { Hex("D0 CF 11 E0 A1 B1 1A E1") } },
                { ".xls", new[] { Hex("D0 CF 11 E0 A1 B1 1A E1") } },
                { ".docx", new[] { Hex("50 4B 03 04"), Hex("50 4B 05 06"), Hex("50 4B 07 08") } },
                { ".xlsx", new[] { Hex("50 4B 03 04"), Hex("50 4B 05 06"), Hex("50 4B 07 08") } }
            };
        }

        private static ISet<string> NewSet(params string[] values)
        {
            return new HashSet<string>(values, StringComparer.OrdinalIgnoreCase);
        }

        private static byte[] Hex(string value)
        {
            var parts = value.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            var bytes = new byte[parts.Length];

            for (int i = 0; i < parts.Length; i++)
            {
                bytes[i] = Convert.ToByte(parts[i], 16);
            }

            return bytes;
        }

        private static int SafeGetIntParam(Func<string, string> getParamConfig, string key, int defaultValue)
        {
            int parsed;
            var value = getParamConfig(key);
            return int.TryParse(value, out parsed) && parsed > 0 ? parsed : defaultValue;
        }
    }
}
