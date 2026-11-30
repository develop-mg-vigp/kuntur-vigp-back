namespace WSPlataforma.Util
{
    public class ExtensionValidator : IFileValidator
    {
        public void Validate(FileSecurityFile file, FileValidationContext context)
        {
            var extension = file != null ? file.Extension : string.Empty;

            if (string.IsNullOrWhiteSpace(extension) || context == null || context.AllowedExtensions == null || !context.AllowedExtensions.Contains(extension))
            {
                throw new FileValidationException(string.Format("Formato de archivo no permitido: {0}", extension));
            }
        }
    }
}
