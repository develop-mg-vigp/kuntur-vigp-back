namespace WSPlataforma.Entities.CobranzasModel
{
    public class ParamsGenerateAccountStatus
    {
        public int branchCode { get; set; }
        public int productCode { get; set; }
        public int nidCotizacion { get; set; }
        public string clientCode { get; set; }
        public string movimiento { get; set; }
        public int documentCode { get; set; }
    }
}
