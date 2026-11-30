namespace WSPlataforma.Util
{
    public class UploadRateLimitSettings
    {
        public bool IsEnabled { get; set; }
        public int MaxRequests { get; set; }
        public int WindowSeconds { get; set; }
    }
}
