using System.Collections.Generic;

namespace WSPlataforma.Entities.PolicyModel.ViewModel
{
    public class PolicyMovVM
    {
        public string COD_TRANSAC;
        public string MOV_ANULADO;

        public string NRO { get; set; }
        public string TIPO_TRANSACCION { get; set; }
        public string INICIO_COBERTURA { get; set; }
        public string FIN_COBERTURA { get; set; }
        public string DESCRIPCION { get; set; }
        public string FECHA_TRANSACCION { get; set; }
        public string USUARIO { get; set; }
        public string FACTURAR { get; set; }
        public string RUTA { get; set; }
        public string RECIBO { get; set; }
        public string MOT_ANULACION { get; set; }
        public string COMENTARIO { get; set; }
        public List<string> RUTAS { get; set; }
        public string[] RUTAS_GEN { get; set; }
        public string CONSTANCIA { get; set; }
        //INI RQ-IMPL-CUADRO-POLICY-SCTR MARC
        public long NPOLICY { get; set; }
        public int NIDHEADERPROC { get; set; }
        public int NTYPE_HIST { get; set; }
        public string DES_NTYPE_HIST_PDF { get; set; }
        public int NPRODUCT { get; set; }
        //FIN RQ-IMPL-CUADRO-POLICY-SCTR MARC
        public int NMOVEMENT_PH { get; set; }
        public List<string> SRUTA { get; set; }
        public int NCOT_MIXTA { get; set; }
        public long NPOLICY_PENSION { get; set; }
        public long NPOLICY_SALUD { get; set; }
        public string NID_PROC { get; set; }
        public int NCOMPANY_LNK { get; set; } //AVS - INTERCONEXION SABSA
        public int NBRANCH { get; set; } //JLE 
        public int NIDHEADERPROC_SCTR { get; set; } //JLE 
        public int NID_COTIZACION { get; set; }
        public string SOBSERVACIONES { get; set; } //AVS - SCTR-914
    }

    public class DetalleTransacEPS
    {
        public int norder { get; set; }
        public int nid_cotizacion { get; set; }
        public int nidheaderproc { get; set; }
        public string nid_proc { get; set; }
        public string dcompdate { get; set; }
        public int sstate { get; set; }
        public string message { get; set; }
        public int nusercode { get; set; }
        public string suser { get; set; }
    }
}