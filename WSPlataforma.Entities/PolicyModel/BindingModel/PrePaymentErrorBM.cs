namespace WSPlataforma.Entities.PolicyModel.BindingModel
{
    public class PrePaymentErrorBM
    {
        public PrePaymentBM P_PRE_PAYMENT { get; set; }
        public string P_SJSON_CIP { get; set; }
        public int P_NID_COTIZACION { get; set; }
        public string P_NID_PROC { get; set; }
        public string P_NTIPO_PAGO_KUSHKI { get; set; }
        public int P_NSTATE_PREPAY { get; set; }
    }
}
