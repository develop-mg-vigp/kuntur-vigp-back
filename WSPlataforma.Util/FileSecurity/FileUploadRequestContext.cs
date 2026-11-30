namespace WSPlataforma.Util
{
    public class FileUploadRequestContext
    {
        public string EndpointName { get; set; }
        public string UserIdentifier { get; set; }
        public string ClientIp { get; set; }
        public string CorrelationId { get; set; }
        public string ReferenceId { get; set; }

    }
}
