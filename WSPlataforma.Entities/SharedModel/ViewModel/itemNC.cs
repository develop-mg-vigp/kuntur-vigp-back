using System;

namespace WSPlataforma.Entities.SharedModel.ViewModel
{
    public class itemNCTEMP
    {
        public int? P_NID_COTIZACION { get; set; }
        public Int64 P_NRECEIPT_NC { get; set; }
        public int? P_MONEDA { get; set; }
        public Double P_NAMOUNT_NC { get; set; }
        public int? P_SCODCHANNEL { get; set; }
        public int? P_NIDPAYTYPE { get; set; }
        public int? P_NIDUSER { get; set; }
        public int? P_ESTADO { get; set; }
        public Int64? P_NTYPETRANSAC { get; set; }
        public string P_DESTYPETRANSAC { get; set; }
    }

    public class itemNCVisa
    {
        public int? P_NIDPAYMENT { get; set; }
        public int? P_NCURRENCY { get; set; }
        public int? P_NIDPAYTYPE { get; set; }
        public Int64 P_SOPERATION_NUMBER { get; set; }
        public Double P_NAMOUNT { get; set; }
        public Int64 P_NID_COTIZACION { get; set; }
        public Int64 P_CODIGOCANAL { get; set; }
        public Int64 P_NIDUSER { get; set; }
        public Int64 P_ESTADO { get; set; }
        public Int64 P_NTYPE_TRANSAC { get; set; }
        public string P_STRANSAC { get; set; }
    }

    public class itemNCPF
    {
        public int? P_NIDPAYMENT { get; set; }
        public int? P_NCURRENCY { get; set; }
        public int? P_NIDPAYTYPE { get; set; }
        public Int64 P_SOPERATION_NUMBER { get; set; }
        public Double P_NAMOUNT { get; set; }
        public Int64 P_NID_COTIZACION { get; set; }
        public Int64 P_CODIGOCANAL { get; set; }
        public Int64 P_NIDUSER { get; set; }
        public Int64 P_ESTADO { get; set; }
        public Int64 P_NTYPE_TRANSAC { get; set; }
        public string P_STRANSAC { get; set; }
    }
}