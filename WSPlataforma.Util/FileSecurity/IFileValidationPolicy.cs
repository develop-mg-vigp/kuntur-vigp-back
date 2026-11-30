using System.Collections.Generic;

namespace WSPlataforma.Util
{
    public interface IFileValidationPolicy
    {
        FileValidationContext BuildContext();
        IEnumerable<IFileValidator> GetValidators();
    }
}
