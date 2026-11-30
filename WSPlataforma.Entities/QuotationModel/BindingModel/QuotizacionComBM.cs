using System;

namespace WSPlataforma.Entities.QuotationModel.BindingModel
{
    public class QuotizacionComBM
    {
        public Int32 P_NID_COTIZACION { get; set; }
        public Int32 P_NIDTYPECHANNEL { get; set; }
        public Int32 P_NINTERMED { get; set; }
        public string P_SCLIENT_COMER { get; set; }
        public Nullable<decimal> P_NCOMISION_SAL { get; set; }
        public Nullable<decimal> P_NCOMISION_SAL_PR { get; set; }
        public Nullable<decimal> P_NCOMISION_PEN { get; set; }
        public Nullable<decimal> P_NCOMISION_PEN_PR { get; set; }
        public Nullable<decimal> P_NSHARE { get; set; }
        public Int32 P_NPRINCIPAL { get; set; }
        public Int32 P_NLOCAL { get; set; }
        public string P_SEDIT { get; set; }
    }
}