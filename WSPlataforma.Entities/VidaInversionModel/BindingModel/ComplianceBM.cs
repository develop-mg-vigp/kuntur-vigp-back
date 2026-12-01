namespace WSPlataforma.Entities.VidaInversionModel.BindingModel
{
    /*
     * [MIGRACIÓN VIGP]: copiado desde shared-kuntur-backend
     * (WSPlataforma.Entities/ProspectModel/BindingModel/ProspectClientBM.cs, namespace ProspectModel.BindingModel).
     * Entradas de cumplimiento (Idecon, Registro Negativo, World Check, origen PEP).
     * Es el contrato de entrada del front: no renombrar propiedades.
     */

    public class ConsultaIdeconBM
    {
        public string P_SCLIENT { get; set; }
    }

    public class ConsultaRegistroNegativoBM
    {
        public string P_SCLIENT { get; set; }
    }

    public class ConsultaWorldCheckBM
    {
        public string P_SCLIENT { get; set; }
    }

    public class ConsultaOriginPepBM
    {
        public long P_NID_COTIZACION { get; set; }
        public int P_NTYPE_CLIENT { get; set; }
        public string P_SCLIENT { get; set; }
    }

    public class InsUpdIdeconBM
    {
        public string P_SCLIENT { get; set; }
        public int P_NOTHERLIST { get; set; }
        public int P_NISPEP { get; set; }
        public int P_NISFAMPEP { get; set; }
        public int P_NNUMBERFAMPEP { get; set; }
        public string P_SUPDCLIENT { get; set; }
    }

    public class InsUpdRegistroNegativoBM
    {
        public string P_SCLIENT { get; set; }
        public int P_NOTHERLIST { get; set; }
        public string P_SUPDCLIENT { get; set; }
    }

    public class InsUpdWorldCheckBM
    {
        public string P_SCLIENT { get; set; }
        public int P_NOTHERLIST { get; set; }
        public int P_NISPEP { get; set; }
        public string P_SUPDCLIENT { get; set; }
    }

    /// <summary>Origen PEP de la cotización (I = Idecon, W = World Check, E = Experian, DC = declaración del cliente).</summary>
    public class InsUpdQOPep
    {
        public long? P_NID_COTIZACION { get; set; }
        public int P_NTYPE_CLIENT { get; set; }
        public string P_SCLIENT { get; set; }
        public int P_IOTHERL { get; set; }
        public int P_IPEP { get; set; }
        public int P_IFAMPEP { get; set; }
        public int P_WOTHERL { get; set; }
        public int P_WPEP { get; set; }
        public int P_ERISKYC { get; set; }
        public int P_DCISPEP { get; set; }
    }
}
