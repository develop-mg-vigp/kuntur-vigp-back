using System;

namespace WSPlataforma.Entities.QuotationModel.BindingModel
{
    /*
     * [MIGRACIÓN VIGP]: copiado sin cambios desde shared-kuntur-backend
     * (WSPlataforma.Entities/QuotationModel/BindingModel/QuotationSearchBM.cs).
     * Comentarios / derivaciones de la cotización VIGP (InsCommentsCotiVIGP, GetCommentsCotiVIGP).
     * Es contrato del front: no renombrar propiedades.
     */

    /// <summary>Comentario de una derivación de la cotización (InsCommentsCotiVIGP).</summary>
    public class QuotationAddStateVIGPBM
    {
        public Int32 P_NID_COTIZACION { get; set; }
        /// <summary>Estado al que se deriva (14 = operaciones; 15/17 = aprobado/derivado por soporte PEP).</summary>
        public Int32 P_NID_STATE_DER { get; set; }
        public string P_SCOMMENT { get; set; }
        public Int32 P_NUSERCODE { get; set; }
        /// <summary>No se envía al SP (comentado en el legado).</summary>
        public string P_NID_PROC { get; set; }
        public Int32 P_NFLAG_COTIZACION { get; set; }
        public string P_FLAG_FILE_CLIENTE { get; set; }
    }

    /// <summary>Filtro de los comentarios de la cotización (GetCommentsCotiVIGP).</summary>
    public class QuotationStateVIGPBM
    {
        public Int32 P_NID_COTIZACION { get; set; }
        public string P_NID_PROC { get; set; }
    }
}
