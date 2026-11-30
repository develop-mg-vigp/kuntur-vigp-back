namespace WSPlataforma.Entities.PolicyModel.BindingModel
{
    public class PrePaymentBM
    {
        public int quotationNumber { get; set; }
        public string idProcess { get; set; }
        public int typeTransaction { get; set; }
        public string jsonPrt { get; set; }
        public string jsonLnk { get; set; }
        public string pathFile { get; set; }
        public int userCode { get; set; }
    }

    public class PrePaymentLogBM
    {
        public int quotationNumber { get; set; }
        public string idProcess { get; set; }
        public int typeTransaction { get; set; }
        public string jsonPrt { get; set; }
        public string jsonLnk { get; set; }
        public string jsonCip { get; set; }
        public string tipoPago { get; set; }
        public string pathFile { get; set; }
        public int userCode { get; set; }
    }
}
