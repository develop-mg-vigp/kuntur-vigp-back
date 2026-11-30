using System;

namespace WSPlataforma.Entities.QuotationModel.ViewModel
{
    public class BandejaVM
    {
        public int NUM_COTIZACION { get; set; }
        public string NOMBRE_PRODUCT { get; set; }
        public int ID_PRODUCTO { get; set; }
        public string NOMBRE_CONTRATANTE { get; set; }
        public string CLIENT_BROKER { get; set; }
        public double PRIMA_MINIMA { get; set; }
        public int NOM_TOTAL_TRAB { get; set; }
        public double PLANILLA { get; set; }
        public string TASA { get; set; }
        public double COMISION { get; set; }
        public string DES_ESTADO { get; set; }
        public string FECHA_APROBACION { get; set; }
        public string MODO { get; set; }
        public Int64 POLIZA { get; set; }
        public string STRANSAC { get; set; }
        public int NCLIENT_SEG { get; set; }
        public string SCLIENT_SEG { get; set; }
        public dynamic NTIEMPO_TOTAL_SLA { get; set; }
        public string SDESCRIPT_SEG { get; set; }
    }
}