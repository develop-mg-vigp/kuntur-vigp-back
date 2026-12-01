using System;
using System.Collections.Generic;

namespace WSPlataforma.Entities.QuotationModel.ViewModel
{
    /*
     * [MIGRACIÓN VIGP]: copiado desde shared-kuntur-backend
     * (WSPlataforma.Entities/QuotationModel/ViewModel/QuotationResponseVM.cs, clase DatosComplentariosVIGPBM).
     * Único cambio: P_SOCIETARIOS era un campo público (Newtonsoft lo llenaba); System.Text.Json ignora campos,
     * así que pasa a ser propiedad con el mismo nombre JSON.
     */
    public class DatosComplentariosVIGPBM
    {
        public Int32 P_NID_PROSPECT { get; set; }
        public Int32? P_NID_COTIZACION { get; set; }   // VIGP-KAFG 02/04/2025
        public int P_NTYPE_CLIENT { get; set; }   // VIGP-KAFG 04/04/2025
        public string P_SNUMBER_DOCUMENT { get; set; }  // VIGP-KAFG 04/04/2025
        public Int32 P_NOCCUPATION { get; set; }
        public Int32 P_NNATUSA { get; set; }
        public Int32 P_NCONPARGC { get; set; }
        public Int32 P_NOFISTRI { get; set; }
        public Int32 P_NOBLIGATED_SUBJECT { get; set; } // VIGP-KAFG 02/04/2025
        public Int32 P_NCALIDAD_SOCIO { get; set; } // VIGP-KAFG 02/04/2025
        public List<Societario> P_SOCIETARIOS { get; set; } = new List<Societario>(); // VIGP-KAFG 10/07/2025
        public string P_SCENTRO_TRABAJO { get; set; } // VIGP-KAFG 08/07/2025
        public string P_SCARGO { get; set; } // VIGP-KAFG 08/07/2025
        public Int32 P_USER { get; set; }
    }
}
