using System;

namespace WSPlataforma.Entities.QuotationModel.ViewModel
{
    /*
     * [MIGRACIÓN VIGP]: copiado sin cambios desde shared-kuntur-backend
     * (WSPlataforma.Entities/QuotationModel/ViewModel/QuotationResponseVM.cs, clase ResponseVIGPVM).
     * Respuesta genérica de los SPs de escritura de VIGP (P_NCODE 0 = OK).
     */
    public class ResponseVIGPVM
    {
        public Int32 P_NCODE { get; set; }
        public string P_MESSAGE { get; set; }
        public string NID_PROC { get; set; }
    }
}
