namespace WSPlataforma.Util
{
    public class FileSizeValidator : IFileValidator
    {
        public void Validate(FileSecurityFile file, FileValidationContext context)
        {
            var extension = file != null ? file.Extension : string.Empty;
            var fileName = file != null ? file.SafeFileName : string.Empty;
            var sizeBytes = file != null ? file.ContentLength : 0;

            if (context.ImageExtensions.Contains(extension))
            {
                if (sizeBytes > context.MaxImageBytes)
                {
                    throw new FileValidationException(
                        string.Format(
                            "Imagen demasiado pesada. Maximo permitido: {0} MB. Archivo: {1} ({2} MB).",
                            FileSecurityService.BytesToMb(context.MaxImageBytes),
                            fileName,
                            FileSecurityService.BytesToMb(sizeBytes)));
                }

                return;
            }

            if (context.DocumentExtensions.Contains(extension))
            {
                if (sizeBytes > context.MaxDocumentBytes)
                {
                    throw new FileValidationException(
                        string.Format(
                            "Documento demasiado pesado. Maximo permitido: {0} MB. Archivo: {1} ({2} MB).",
                            FileSecurityService.BytesToMb(context.MaxDocumentBytes),
                            fileName,
                            FileSecurityService.BytesToMb(sizeBytes)));
                }

                return;
            }

            throw new FileValidationException(string.Format("No se pudo clasificar el tipo de archivo: {0}", extension));
        }
    }
}
