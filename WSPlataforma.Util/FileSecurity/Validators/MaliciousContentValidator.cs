using System;
using System.IO;
using System.Linq;

namespace WSPlataforma.Util
{
    public class MaliciousContentValidator : IFileValidator
    {
        public void Validate(FileSecurityFile file, FileValidationContext context)
        {
            if (file == null || file.PostedFile == null)
            {
                throw new FileValidationException("Archivo invalido.");
            }

            if (file.ContentLength <= 0)
            {
                throw new FileValidationException("El archivo esta vacio.");
            }

            ValidateSuspiciousName(file, context);
            ValidateStructuredContent(file, context);
        }

        private static void ValidateSuspiciousName(FileSecurityFile file, FileValidationContext context)
        {
            var fileNameWithoutExtension = Path.GetFileNameWithoutExtension(file.SafeFileName ?? string.Empty);
            if (string.IsNullOrWhiteSpace(fileNameWithoutExtension) || context == null || context.DangerousInnerExtensions == null)
            {
                return;
            }

            var segments = fileNameWithoutExtension.Split(new[] { '.' }, StringSplitOptions.RemoveEmptyEntries);
            foreach (var segment in segments.Skip(1))
            {
                var disguisedExtension = "." + segment.Trim();
                if (context.DangerousInnerExtensions.Contains(disguisedExtension))
                {
                    throw new FileValidationException("El nombre del archivo contiene una doble extension sospechosa.");
                }
            }
        }

        private static void ValidateStructuredContent(FileSecurityFile file, FileValidationContext context)
        {
            var extension = file.Extension ?? string.Empty;
            if (!extension.Equals(".docx", StringComparison.OrdinalIgnoreCase) &&
                !extension.Equals(".xlsx", StringComparison.OrdinalIgnoreCase))
            {
                return;
            }

            var entries = FileInspectionHelper.ReadZipEntryNames(file);
            if (entries == null || entries.Count == 0)
            {
                throw new FileValidationException("El contenido del archivo Office no es valido.");
            }

            var expectedRoot = extension.Equals(".docx", StringComparison.OrdinalIgnoreCase) ? "word/" : "xl/";
            if (!entries.Any(x => x.StartsWith(expectedRoot, StringComparison.OrdinalIgnoreCase)))
            {
                throw new FileValidationException("La estructura interna del archivo Office no coincide con su extension.");
            }

            foreach (var entry in entries)
            {
                var normalizedEntry = (entry ?? string.Empty).Replace('\\', '/');
                if (normalizedEntry.Contains("../") || normalizedEntry.StartsWith("/") || normalizedEntry.StartsWith("\\"))
                {
                    throw new FileValidationException("El archivo Office contiene rutas internas no permitidas.");
                }

                if (normalizedEntry.IndexOf("vbaproject.bin", StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    throw new FileValidationException("No se permiten archivos Office con macros.");
                }

                var innerExtension = Path.GetExtension(normalizedEntry);
                if (context != null &&
                    context.DangerousInnerExtensions != null &&
                    !string.IsNullOrWhiteSpace(innerExtension) &&
                    context.DangerousInnerExtensions.Contains(innerExtension))
                {
                    throw new FileValidationException("El archivo Office contiene adjuntos internos no permitidos.");
                }
            }
        }
    }
}
