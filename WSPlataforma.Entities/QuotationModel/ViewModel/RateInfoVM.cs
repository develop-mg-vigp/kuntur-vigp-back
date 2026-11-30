namespace WSPlataforma.Entities.QuotationModel.ViewModel
{
    public class RateInfoVM
    {
        public string TIP_RIESGO { get; set; }
        public string DES_RIESGO { get; set; }
        public int NUM_TRABAJADORES { get; set; }
        public double TASA_CALC { get; set; }
        public string TASA_PRO { get; set; }
        public double MONTO_PLANILLA { get; set; }
        public string MONTO_PLANILLA_PRO { get; set; }
    }

    public class PlanInfoVM
    {
        public string TIP_RIESGO { get; set; }
        public string DES_RIESGO { get; set; }
        public int NUM_TRABAJADORES { get; set; }
        public double TASA_CALC { get; set; }
        public string TASA_PRO { get; set; }
        public double PRIMA { get; set; }
        public string PRIMA_PRO { get; set; }
        public double NSUM_PREMIUMN { get; set; }
        public double NSUM_IGV { get; set; }
        public double NSUM_PREMIUM { get; set; }
        public string NSUM_PREMIUM_PRO { get; set; }
    }
}
