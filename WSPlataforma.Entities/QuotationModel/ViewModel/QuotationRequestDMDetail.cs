using System;

namespace WSPlataforma.Entities.QuotationModel.ViewModel
{
    public class QuotationRequestDMDetail
    {
        public int ID_REG { get; set; }
        public string NOMBRE { get; set; }
        public string APE_PAT { get; set; }
        public string APE_NAT { get; set; }
        public string TIPO_DOC { get; set; }
        public string NUM_DOCUMENTO { get; set; }
        public DateTime FEC_NACIMIENTO { get; set; }
        public string GENERO { get; set; }
        public decimal REMUNERACION { get; set; }
        public int TIPO_TRABAJADOR { get; set; }
        public string DES_TRABAJADOR { get; set; }
        public string SEDE { get; set; }
        public string PAIS_NACIMIENTO { get; set; }
        public string STATUS { get; set; }
        public string RANGO_EDAD { get; set; } // 27/10/2023
    }
}
