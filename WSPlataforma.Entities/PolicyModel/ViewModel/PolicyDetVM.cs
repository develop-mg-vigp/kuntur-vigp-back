namespace WSPlataforma.Entities.PolicyModel.ViewModel
{
    public class PolicyDetVM
    {
        public string TIP_RENOV { get; set; }
        public string DESDE { get; set; }
        public string HASTA { get; set; }
        public string FREC_PAGO { get; set; }
        public string FACT_MES_VENC { get; set; }
        public string FACT_ANTI { get; set; }
        public string POL_PEN { get; set; }
        public string POL_SAL { get; set; }
        public string DESDE_ASEG { get; set; }
        public string HASTA_ASEG { get; set; }
        public int? FACT_ACUM { get; set; } //SCTR-1325
        public int? FACT_MIXTA { get; set; } //SCTR-1325

    }
}
