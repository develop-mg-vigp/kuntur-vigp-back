namespace WSPlataforma.Entities.VidaInversionModel.ViewModel
{
    /*
     * [MIGRACIÓN VIGP]: copiado desde shared-kuntur-backend
     * (WSPlataforma.Entities/ProspectModel/ViewModel/ProspectVM.cs, namespace VidaInversionModel.ViewModel).
     * Respuestas de cumplimiento (Idecon, Registro Negativo, World Check, origen PEP).
     * Es el contrato de salida hacia el front: no renombrar propiedades.
     */

    public class ConsultaIdeconVM
    {
        public string P_SCLIENT { get; set; }
        public int P_NOTHERLIST { get; set; }
        public int P_NISPEP { get; set; }
        public int P_NISFAMPEP { get; set; }
        public int P_NNUMBERFAMPEP { get; set; }
        public int P_SUPDCLIENT { get; set; }
        public int P_NCODE { get; set; }
        public string P_SMESSAGE { get; set; }
    }

    /// <summary>Registro Negativo. <c>P_NOTHERLIST</c> trae la columna NISRN (igual que el legado).</summary>
    public class ConsultaRNVM
    {
        public string P_SCLIENT { get; set; }
        public int P_NOTHERLIST { get; set; }
        public int P_SUPDCLIENT { get; set; }
        public int P_NCODE { get; set; }
        public string P_SMESSAGE { get; set; }
    }

    public class ConsultaWorldCheckVM
    {
        public string P_SCLIENT { get; set; }
        public int P_NOTHERLIST { get; set; }
        public int P_NISPEP { get; set; }
        public int P_SUPDCLIENT { get; set; }
        public int P_NCODE { get; set; }
        public string P_SMESSAGE { get; set; }
    }

    public class ConsultaOriginPepVM
    {
        public int P_ID1 { get; set; }
        public int P_ID2 { get; set; }
        public int P_ID3 { get; set; }
        public int P_WC1 { get; set; }
        public int P_WC2 { get; set; }
        public int P_EX1 { get; set; }
        public int P_DC1 { get; set; }
        public int P_NCODE { get; set; }
        public string P_SMESSAGE { get; set; }
    }
}
