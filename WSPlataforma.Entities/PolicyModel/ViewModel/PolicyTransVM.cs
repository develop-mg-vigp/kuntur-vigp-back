namespace WSPlataforma.Entities.PolicyModel.ViewModel
{
    public class PolicyTransVM
    {
        public string NOMBRE_PRODUCT { get; set; }
        public string NRO_COTIZACION { get; set; }
        public string POLIZA { get; set; }
        public string DOCUMENTO { get; set; }
        public string NOMBRE_CONTRATANTE { get; set; }
        public string SEDE { get; set; }
        public string FECHA_EMISION { get; set; }
        public string INICIO_VIGENCIA { get; set; }
        public string FIN_VIGENCIA { get; set; }
        public string NRO_RENOVACIONES { get; set; }
        public string LINEA { get; set; }
        public string CompanyLNK { get; set; }     //Compañia EPS
        public string SCLIENT_SEG { get; set; }
        public string SDESCRIPT_SEG { get; set; }
        public string NOMBRE_BROKER { get; set; }
        public string ESTADO { get; set; } //SCTR-765
    }
}
