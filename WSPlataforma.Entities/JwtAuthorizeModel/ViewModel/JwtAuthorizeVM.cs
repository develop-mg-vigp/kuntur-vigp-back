using System.Net;

namespace WSPlataforma.Entities.JwtAuthorizeModel.ViewModel
{
    public class JwtAuthorizeVM
    {
        public HttpStatusCode http_code { get; set; }
        public string smessage { get; set; }
    }

    public class ClaimValidationResult
    {
        public bool IsValid { get; set; }
        public string Message { get; set; }
    }

    public class CookieSecurityVM
    {
        //public string security_token { get; set; }
        public string user_agent { get; set; }
        public string user_id { get; set; }
        public string message_error { get; set; }
    }
}