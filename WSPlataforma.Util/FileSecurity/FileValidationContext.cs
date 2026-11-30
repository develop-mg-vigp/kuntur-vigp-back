using System.Collections.Generic;

namespace WSPlataforma.Util
{
    public class FileValidationContext
    {
        public ISet<string> AllowedExtensions { get; set; }
        public ISet<string> ImageExtensions { get; set; }
        public ISet<string> DocumentExtensions { get; set; }
        public IDictionary<string, ISet<string>> AllowedMimeTypes { get; set; }
        public IDictionary<string, byte[][]> AllowedFileSignatures { get; set; }
        public ISet<string> DangerousInnerExtensions { get; set; }
        public FileUploadRequestContext RequestContext { get; set; }
        public UploadRateLimitSettings UploadRateLimitSettings { get; set; }
        public long MaxImageBytes { get; set; }
        public long MaxDocumentBytes { get; set; }
    }
}
