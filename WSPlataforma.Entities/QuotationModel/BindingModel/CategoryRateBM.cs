
namespace WSPlataforma.Entities.QuotationModel.BindingModel
{
    public class CategoryRateBM
    {
        public double NMODULEC { get; set; }
        public string SDESCRIPT { get; set; }
        public double P_TASA { get; set; }
        public double L_NTASA { get; set; }
        public double L_NTASA_PR { get; set; }
        public double L_NREMUNERACION { get; set; }
        public double P_NTASA_PR { get; set; }
        public double P_NTASA_AUT { get; set; }
        public double NID_COTIZACION { get; set; }
        // INI GCAA 09012024        
        public int NCOUNT { get; set; }
        public double NTOTAL_PLANILLA { get; set; }
        public string SRANGO_EDAD { get; set; }
        // FIN GCAA 09012024
    }
}
