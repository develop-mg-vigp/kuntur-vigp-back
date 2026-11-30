using System;
using System.Collections.Generic;

namespace WSPlataforma.Entities.PolicyModel.ViewModel
{
    public class SalidadPolizaEmit
    {
        public Int64 P_NPOLICY { get; set; }
        public Int32 P_COD_ERR { get; set; }
        public string P_MESSAGE { get; set; }
        public Int64 P_POL_SALUD { get; set; }
        public Int64 P_POL_PENSION { get; set; }
        public Int64 P_POL_VLEY { get; set; }//MARC
        public Int64 P_POL_AP { get; set; }//MARC
        public Int64 P_NCONSTANCIA { get; set; }
        public Int64 P_POL_COMPANY { get; set; } // JDD
        public Int64 P_POL_COVID { get; set; }//MARC
        public string P_NPOLICY_ { get; set; }
        public string P_NCONSTANCIA_ { get; set; }
        public List<PolicyReceipt> receipts { get; set; }
        public Int64 P_FLAG_REVERSO { get; set; } // CASUÍSTICA RMV
    }
}
