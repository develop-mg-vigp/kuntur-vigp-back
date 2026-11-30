using System.IO;
using System.Linq;

namespace WSPlataforma.Util
{
    public class FileNameValidator : IFileValidator
    {
        public void Validate(FileSecurityFile file, FileValidationContext context)
        {
            if (file == null || file.PostedFile == null)
            {
                throw new FileValidationException("Archivo invalido.");
            }

            var fileName = file.SafeFileName ?? string.Empty;
            if (string.IsNullOrWhiteSpace(fileName))
            {
                throw new FileValidationException("El archivo debe tener un nombre valido.");
            }

            if (fileName == "." || fileName == "..")
            {
                throw new FileValidationException("El nombre del archivo no es valido.");
            }

            if (fileName.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0 || fileName.Any(char.IsControl))
            {
                throw new FileValidationException("El nombre del archivo contiene caracteres no permitidos.");
            }

            if (fileName.EndsWith(".") || fileName.EndsWith(" "))
            {
                throw new FileValidationException("El nombre del archivo no es valido.");
            }
        }
    }
}
