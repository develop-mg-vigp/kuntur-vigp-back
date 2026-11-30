using System;

namespace WSPlataforma.Entities.QuotationModel.ViewModel
{
    public class QuotationResponseVM
    {
        public string P_NID_COTIZACION { get; set; }
        public Int32 P_COD_ERR { get; set; }
        public Int32 P_FLAG_AUT { get; set; }
        public string P_MESSAGE { get; set; }
        public string P_SAPROBADO { get; set; }
        public int P_NCODE { get; set; }
        public string P_SMESSAGE { get; set; }
        public string CONSTANCIA { get; set; }
        public Int32 P_NMOVEMENT_HIS { get; set; }
        public string P_SMENSAJE { get; set; }
        public Int32 P_NERROR { get; set; }
        public string P_NIDPROC { get; set; }

        public long P_NID_TRAMITE { get; set; }
        public int P_NSTATE_EPS { get; set; } //AVS - INTERCONEXION SABSA
        public int P_NSTATE_SCTR { get; set; } //AVS - INTERCONEXION SABSA
        public int P_NCOT_MIXTA { get; set; } //AVS - INTERCONEXION SABSA
        public string P_SASIGNAR { get; set; } //AVS - INTERCONEXION SABSA
        public int P_NCONSTANCIA { get; set; } //AVS - INTERCONEXION SABSA
        public int P_NCODE_SAL { get; set; }
        public int P_SCOMERCIALNAME { get; set; }
        public string P_SAPROBADO_EPS { get; set; }
    }
}
