using System.Collections.Generic;

namespace WSPlataforma.Entities.PolicyModel.ViewModel
{
    public class PolicyMovAllVM
    {
        public dynamic SCERTYPE { get; set; }
        public dynamic NBRANCH { get; set; }
        public dynamic NPRODUCT { get; set; }
        public dynamic NPOLICY { get; set; }
        public dynamic NTYPE_HIST { get; set; }
        public dynamic NTRANSAC { get; set; }
        public string DES_NTYPE_HIST { get; set; }
        public string DES_NTYPE_HIST_PDF { get; set; }
        public double NUM_MOVIMIENTO { get; set; }
        public string DINI_VIGENCIA { get; set; }
        public string DFIN_VIGENCIA { get; set; }
        public string DFECHA_MOVIMIENTO { get; set; }
        public string SOBSERVACIONES { get; set; }
        public string SUSUARIO { get; set; }
        public List<string> SRUTAS_GEN { get; set; }
        public dynamic NIDHEADERPROC { get; set; }
        public dynamic NMOV_ANULADO { get; set; }
        public dynamic FACTURAR { get; set; }
        public dynamic RECIBO { get; set; }
        public dynamic NRO_COTIZACION { get; set; }
        public dynamic FLAG_OBSERVACIONES { get; set; }
        public dynamic NMOVEMENT_CT { get; set; }
        public dynamic NMOVEMENT_PH { get; set; }
        public dynamic SRUTA { get; set; }
        public dynamic NENV_PRINT { get; set; }
        //ED 1309
        public int NTYPE_TRANSAC { get; set; }
        public int NCHANGE_INSURED { get; set; }
        public string MOT_ANULACION { get; set; }
        public string COMENT_ANULACION { get; set; }

    }
}