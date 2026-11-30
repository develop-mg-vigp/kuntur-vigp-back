namespace WSPlataforma.Entities.QuotationModel.BindingModel
{
    public class RMVBM
    {
        public int NBRANCH { get; set; }
        public int NPRODUCT { get; set; }
        public int NIDPROFILE { get; set; }
        public int NTIP_RENOV { get; set; }
        public int NPAYFREQ { get; set; }
        public string NID_PROC { get; set; }
        //--INI<SD-85936 - 12/06/2026>--
        public string SCLIENT_CONTR { get; set; }
        public string NPOLICY { get; set; }
        public int NID_COTIZACION { get; set; }
        public string SJSONAMOUNT { get; set; }
        public string NTYPE_TRANSAC { get; set; }
        public int NTYPE_END { get; set; }
        //--FIN <SD-85936 - 12/06/2026>--
    }
}
