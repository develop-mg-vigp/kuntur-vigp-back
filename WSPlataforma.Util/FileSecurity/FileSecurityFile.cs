using Microsoft.AspNetCore.Http;

namespace WSPlataforma.Util
{
    public class FileSecurityFile
    {
        public string OriginalFileName { get; set; }
        public string SafeFileName { get; set; }
        public string Extension { get; set; }
        public long ContentLength { get; set; }
        public string ContentType { get; set; }
        public IFormFile PostedFile { get; set; }
    }
}