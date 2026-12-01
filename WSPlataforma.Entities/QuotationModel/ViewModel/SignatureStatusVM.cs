namespace WSPlataforma.Entities.QuotationModel.ViewModel
{
    /*
     * [MIGRACIÓN VIGP]: copiado sin cambios desde shared-kuntur-backend
     * (WSPlataforma.Entities/QuotationModel/ViewModel/QuotationResponseVM.cs, clases SignatureStatusBM y SignatureStatusVM).
     * Estado de la firma de la cotización (PKG_PD_PROCCES_QUOTATION_VIGP.SP_UPD_SIGNATURE_STATUS).
     */
    public class SignatureStatusBM
    {
        public int P_NID_COTIZACION { get; set; }
        public int P_NSTATE_SIGN { get; set; }
        public string P_USER { get; set; }
        public int P_NINSDOC_CHANGSIGN { get; set; } = 0;
        public int? P_OPCION { get; set; } = 0;
    }

    public class SignatureStatusVM
    {
        public int ErrorCode { get; set; }
        public string MessageError { get; set; }
    }
}
