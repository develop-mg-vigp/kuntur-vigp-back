namespace WSPlataforma.Entities.MapfreIntegrationModel.BindingModel
{
    public class EmitirBM
    {
        public string numCotizacion { get; set; }
        public long nroMovimientoCarga { get; set; }
        public CabeceraBM cabecera { get; set; }
        public PolizaBM poliza { get; set; }
        public TramaBM trama { get; set; }
        public ContratanteBM contratante { get; set; }
        public ConstanciaBM constancia { get; set; }
    }
}
