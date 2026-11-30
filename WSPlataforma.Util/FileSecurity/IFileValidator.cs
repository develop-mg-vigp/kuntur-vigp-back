namespace WSPlataforma.Util
{
    public interface IFileValidator
    {
        void Validate(FileSecurityFile file, FileValidationContext context);
    }
}
