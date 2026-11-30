namespace WSPlataforma.Entities.CobranzasModel
{
    public class ResponseAccountStatusVM
    {
        public int responseCode { get; set; }
        public string message { get; set; }
        public string path { get; set; }
        public int indEECC { get; set; } = 0;
    }
}
