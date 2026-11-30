namespace WSPlataforma.Entities.CobranzasModel
{
    public class ParamsValidateDebt
    {
        public int branchCode { get; set; }
        public int productCode { get; set; }
        public string clientCode { get; set; }
        public int transactionCode { get; set; }
        public int nidCotizacion { get; set; }
        public string nidPolicy { get; set; }
        public int profileCode { get; set; }
        public string nintermed { get; set; }
    }
    public class TransactionResponseDebt
    {
        public int CodeStatus { get; set; }
        public string Message { get; set; }
        public int isSkipValidation { get; set; } = 0;
        public int isNewValidation { get; set; } = 0;

    }
}
