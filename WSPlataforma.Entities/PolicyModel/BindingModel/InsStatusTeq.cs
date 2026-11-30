namespace WSPlataforma.Entities.PolicyModel.BindingModel
{
    public class InsStatusTeq
    {
        public int P_NID_COTIZACION { get; set; }
        public string CJSON { get; set; }
    }

    public class UpdStatusTeq
    {
        public int P_NIDCOTIZACION { get; set; }
        public string P_SSTATUS { get; set; }
        public int P_NSTATUS { get; set; }
        public string P_SRESULT { get; set; }
    }
}
