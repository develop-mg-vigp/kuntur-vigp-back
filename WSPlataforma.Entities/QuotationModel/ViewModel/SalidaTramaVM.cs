using WSPlataforma.Entities.CalidadDatosModel.BindingModel;

namespace WSPlataforma.Entities.QuotationModel.ViewModel
{

    public class TasasVM
    {
        public string TIP_RIESGO { get; set; }
        public string DES_RIESGO { get; set; }
        public string NUM_TRABAJADORES { get; set; }
        public string MONTO_PLANILLA { get; set; }
        public string ID_PRODUCTO { get; set; }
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
        public string VARIACION_TASA { get; set; }
        public string DESCUENTO { get; set; }
        public string TASA_RIESGO { get; set; }
        public string PRIMA_END { get; set; }
        public string NSUM_PREMIUMN { get; set; }
        public string NSUM_IGV { get; set; }
        public string NSUM_PREMIUM { get; set; }

    }
    public class ErroresVM : ErrorDataQuality
    {
        public string SCAMPO { get; set; }
        public string SVALOR { get; set; }
        public string SMENSAJE { get; set; }
        public string SGRUPO { get; set; }
        public int COD_ERROR { get; set; }
    }

    public class ChangesVM
    {
        public string NID_COTIZACION { get; set; }
        public string NID_PROC { get; set; }
        public string NIDDOC_TYPE { get; set; }
        public string SIDDOC { get; set; }
        public string SFIRSTNAME { get; set; }
        public string SLASTNAME { get; set; }
        public string SLASTNAME2 { get; set; }
        public string SSEXCLIEN { get; set; }
        public string SE_MAIL { get; set; }
        public string SPHONE { get; set; }
        public string DBIRTHDAT { get; set; }
        public string NREMUNERACION { get; set; }
        public string SFIRSTNAME_NEW { get; set; }
        public string SLASTNAME_NEW { get; set; }
        public string SLASTNAME2_NEW { get; set; }
        public string SSEXCLIEN_NEW { get; set; }
        public string SE_MAIL_NEW { get; set; }
        public string SPHONE_NEW { get; set; }
        public string DBIRTHDAT_NEW { get; set; }
        public string NREMUNERACION_NEW { get; set; }
    }
}
