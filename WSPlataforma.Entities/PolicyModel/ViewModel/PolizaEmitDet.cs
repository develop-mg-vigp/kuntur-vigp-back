namespace WSPlataforma.Entities.PolicyModel.ViewModel
{
    public class PolizaEmitDet
    {
        public string TIP_RIESGO { get; set; }
        public string DES_RIESGO { get; set; }
        public string NUM_TRABAJADORES { get; set; }
        public string MONTO_PLANILLA { get; set; }

        public string ID_PRODUCTO { get; set; }
        public string NBRANCH { get; set; }
        public string NOMBRE_PRODUCT { get; set; }

        public string TASA { get; set; }
        public string AUT_PRIMA { get; set; }

        public string PRIMA { get; set; }
        public string TASA_PRO { get; set; }
        public string TASA_CALC { get; set; }

        public string PRIMA_MIN { get; set; }
        public string PRIMA_MIN_PRO { get; set; }
        public string PRIMA_MIN_AUT { get; set; }

        public string FACTOR_IGV { get; set; }

        /// <summary>
        /// Variación de la entre la tasa neta y la tasa permitida
        /// </summary>
        public string VARIACION_TASA { get; set; }
        /// <summary>
        /// Descuento
        /// </summary>
        public string DESCUENTO { get; set; }
        /// <summary>
        /// Tasa de riesgo
        /// </summary>
        public string TASA_RIESGO { get; set; }
        public string PRIMA_END { get; set; }
        public string NSUM_PREMIUMN { get; set; }
        public string NSUM_PREMIUMC { get; set; }
        public string NSUM_IGV { get; set; }
        public string NSUM_PREMIUM { get; set; }
        public string REMUNERACION_TOPE { get; set; }
        public string REMUN_TOPE_DESDE { get; set; }
        public string REMUN_TOPE_HASTA { get; set; }
        public string OPC_MES_VENCIDO { get; set; }
        public string NTASA_SEGURO { get; set; }
        public string NTASA_AHORRO { get; set; }
        public string NCUMULO_MAX { get; set; }
        public string SRANGO_EDAD { get; set; } //GCAA
        public decimal NSUM_PREMIUMNPRE { get; set; }
        public decimal NSUM_IGVPRE { get; set; }
        public decimal NSUM_PREMIUMTPRE { get; set; }
        public decimal NSUM_PREMIUMNPRO { get; set; }
        public decimal NSUM_IGVPRO { get; set; }
        public decimal NSUM_PREMIUMTPRO { get; set; }
        public string MONTO_PLANILLA_PEN { get; set; }
        public string MONTO_PLANILLA_SAL { get; set; }
    }
}
