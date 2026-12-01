using System;

namespace WSPlataforma.Entities.QuotationModel.ViewModel
{
    /*
     * [MIGRACIÓN VIGP]: copiado sin cambios desde shared-kuntur-backend
     * (WSPlataforma.Entities/QuotationModel/ViewModel/QuotationResponseVM.cs). VIGP-485: autorización de promociones.
     * Mismo namespace que el legado (ObtenerDocumentoDetVIGPBM vive en ViewModel aunque sea un request).
     * Es contrato del front: no renombrar propiedades.
     */

    /// <summary>Request de AcceptPromotions (vigp-front: componente add-file).</summary>
    public class ObtenerDocumentoDetVIGPBM
    {
        public string cotizacion { get; set; }
        public string iddocumento { get; set; }
        /// <summary>No se usa: desde VIGP-485 la fecha y hora la pone la BD (el front ya no la envía).</summary>
        public DateTime timestamp { get; set; }
        public string cliente { get; set; }
        /// <summary>Respuesta de autorización de promociones (se graba como CLOB).</summary>
        public string autoriza { get; set; }
        /// <summary>Origen de la respuesta (el front envía "PD"). VIGP-485.</summary>
        public string origen { get; set; }
    }

    /// <summary>Respuesta genérica de los SPs VIGP con P_NCODE / P_SMESSAGE (0 = OK).</summary>
    public class GenericResponseVIGPVM
    {
        public Int32 P_NCODE { get; set; }
        public string P_SMESSAGE { get; set; }
    }

    /// <summary>Respuesta de GetCurrentPromotionValue. VIGP-485.</summary>
    public class GetCurrentPromotionValueVM
    {
        /// <summary>Autorización vigente. Si el SP la devuelve nula llega el texto "null" (el front compara con "null").</summary>
        public string SAUTORIZA { get; set; }
        /// <summary>true si la cotización ya tiene póliza.</summary>
        public bool ISPOLICY { get; set; }
    }
}
