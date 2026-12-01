using System;
using System.Collections.Generic;

namespace WSPlataforma.Entities.QuotationModel.ViewModel
{
    /*
     * [MIGRACIÓN VIGP]: copiado sin cambios desde shared-kuntur-backend
     * (WSPlataforma.Entities/QuotationModel/ViewModel/QuotationResponseVM.cs).
     * Respuesta de GetCommentsCotiVIGP. Es contrato del front: no renombrar propiedades.
     */
    public class QuotationStateVIGPVM
    {
        public Int32 P_NCODE { get; set; }
        public string P_SMESSAGE { get; set; }
        public List<StatesVIGP> C_TABLE { get; set; }

        /// <summary>Un comentario/movimiento de la cotización. Todas las columnas van como texto ("" si son nulas).</summary>
        public class StatesVIGP
        {
            public string NID_COTIZACION { get; set; }
            public string NMOVEMENT { get; set; }
            public string NID_STATE { get; set; }
            public string DEFFECDATE { get; set; }
            public string DCOMPDATE { get; set; }
            public string DNULLDATE { get; set; }
            public string NUSERCODE { get; set; }
            public string SCOMMENT { get; set; }
            public string SNAME { get; set; }
            public string SDESCRIPTION { get; set; }
            public string FLAG_FILE_CLIENTE { get; set; }
        }
    }
}
