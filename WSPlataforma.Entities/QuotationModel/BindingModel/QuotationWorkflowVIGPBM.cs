using System;

namespace WSPlataforma.Entities.QuotationModel.BindingModel
{
    /*
     * [MIGRACIÓN VIGP]: copiado sin cambios desde shared-kuntur-backend
     * (WSPlataforma.Entities/QuotationModel/BindingModel/QuotationSearchBM.cs).
     * Flujo de estados de la cotización VIGP (InsUpdCotiStatesVIGP, InsUpdCotiStatesVIGPDoc,
     * GetQuotationActionsVigp, ValQuoatationActionVigp). Es contrato del front: no renombrar propiedades.
     */

    /// <summary>Cambio de estado de la cotización (InsUpdCotiStatesVIGP).</summary>
    public class QuotationSaveStateVIGPBM
    {
        public Int32 P_NID_COTIZACION { get; set; }
        /// <summary>Estado destino (28 = en firmas, 29 = observada, 3 = rechazada, 30, ...).</summary>
        public Int32 P_SSTATREGT_COT { get; set; }
        /// <summary>No se envía al SP (el legado no lo usa).</summary>
        public string P_SCOMMENT { get; set; }
        public Int32 P_NUSERCODE { get; set; }
        /// <summary>No se envía al SP (el legado no lo usa).</summary>
        public string P_FLAG_FILE_CLIENTE { get; set; }
        /// <summary>Fecha de derivación a firmas en texto dd/MM/yyyy (null = no se envía).</summary>
        public string P_DDERIV_FIRMAS { get; set; }
        /// <summary>1 = derivación a firmas por cambio de firma: se borra el file del cliente firmado.</summary>
        public int P_ISCHANGSIGN { get; set; } = 0; // VIGP-KAFG 21/08/2025
    }

    /// <summary>Paso de la cotización a definitiva y generación del file del cliente (InsUpdCotiStatesVIGPDoc).</summary>
    public class QuotationSaveStateVIGPDOC
    {
        public Int32 P_NID_COTIZACION { get; set; }
        /// <summary>No se envía al SP (comentado en el legado).</summary>
        public Int32 P_SSTATREGT_COT { get; set; }
        public Int32 P_NUSERCODE { get; set; }
    }

    /// <summary>Acciones disponibles de la cotización para el perfil (GetQuotationActionsVigp).</summary>
    public class QuotationGetActionsVIGPBM
    {
        public Int32 P_NID_COTIZACION { get; set; }
        public Int32 P_PROFILE_ID { get; set; }
    }

    /// <summary>Validación de una acción de la cotización para el perfil (ValQuoatationActionVigp).</summary>
    public class QuotationValidateActionVIGPBM
    {
        public Int64 P_NID_COTIZACION { get; set; }
        public Int32 P_PROFILE_ID { get; set; }
        public string P_ACTION_CODE { get; set; }
    }
}
