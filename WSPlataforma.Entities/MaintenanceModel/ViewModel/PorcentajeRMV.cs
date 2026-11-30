namespace WSPlataforma.Entities.MaintenanceModel.ViewModel
{
    public class PorcentajeRMV
    {
        public int NBRANCH { get; set; }
        public int NTYPE_TRANSAC { get; set; }
        public int NMODULEC { get; set; }
        public dynamic ESTADO { get; set; }
        public string INICIO_VIG { get; set; }
        public string FIN_VIG { get; set; }
        public string COMENTARIO { get; set; }
        public string RAMO { get; set; }
        public string TIPO_TRABAJADOR { get; set; }
        public string TIPO_TRANSACCION { get; set; }
        public decimal PORCENTAJE { get; set; }
        public string RMV { get; set; }
        public string PORCENTAJE_RMV { get; set; }
        public decimal VALOR_PORCENTAJE { get; set; }
        public string USUARIO { get; set; }
        public int NUSER_CODE { get; set; }
    }
}
