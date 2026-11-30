using System.Linq;

namespace WSPlataforma.Util
{
    public class MimeSignatureValidator : IFileValidator
    {
        public void Validate(FileSecurityFile file, FileValidationContext context)
        {
            if (file == null || file.PostedFile == null)
            {
                throw new FileValidationException("Archivo invalido.");
            }

            var extension = file.Extension ?? string.Empty;
            ValidateMimeType(extension, file.ContentType, context);
            ValidateSignature(extension, file, context);
        }

        private static void ValidateMimeType(string extension, string contentType, FileValidationContext context)
        {
            if (context == null || context.AllowedMimeTypes == null || !context.AllowedMimeTypes.ContainsKey(extension))
            {
                throw new FileValidationException(string.Format("No se encontro configuracion MIME para la extension: {0}", extension));
            }

            if (string.IsNullOrWhiteSpace(contentType))
            {
                return;
            }

            var normalizedContentType = contentType.Split(';')[0].Trim();
            if (!context.AllowedMimeTypes[extension].Contains(normalizedContentType))
            {
                throw new FileValidationException(string.Format("El MIME declarado no coincide con el tipo de archivo permitido: {0}", normalizedContentType));
            }
        }

        private static void ValidateSignature(string extension, FileSecurityFile file, FileValidationContext context)
        {
            if (context == null || context.AllowedFileSignatures == null || !context.AllowedFileSignatures.ContainsKey(extension))
            {
                throw new FileValidationException(string.Format("No se encontro configuracion de firma para la extension: {0}", extension));
            }

            var signatures = context.AllowedFileSignatures[extension];
            var headerLength = signatures.Max(x => x.Length);
            var header = FileInspectionHelper.ReadHeader(file, headerLength);

            if (header.Length == 0)
            {
                throw new FileValidationException("El archivo esta vacio o no se pudo leer su cabecera.");
            }

            if (!signatures.Any(signature => StartsWith(header, signature)))
            {
                throw new FileValidationException("La firma binaria del archivo no coincide con su extension o MIME permitido.");
            }
        }

        private static bool StartsWith(byte[] data, byte[] signature)
        {
            if (data == null || signature == null || data.Length < signature.Length)
            {
                return false;
            }

            for (int i = 0; i < signature.Length; i++)
            {
                if (data[i] != signature[i])
                {
                    return false;
                }
            }

            return true;
        }
    }
}
