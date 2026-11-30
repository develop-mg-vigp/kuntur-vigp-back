using WSPlataforma.Entities.Graphql;

namespace WSPlataforma.Entities.QuotationModel.BindingModel
{
    public class CoberturaBM : TariffGraph
    {
        public string segmentoId { get; set; }
        public string planId { get; set; }
        public string IdProc { get; set; }
        public int codBranch { get; set; }
        public int tipoProducto { get; set; }
        public int codPerfil { get; set; }
        public int monedaId { get; set; }
        public string tipoTransac { get; set; }
        public int tipoModalidad { get; set; }
        public int ciiuId { get; set; }
        public string tipoEmpleado { get; set; }
        public string fechaEfecto { get; set; }
        public string codproducto { get; set; }
        public string sclient { get; set; }
        public int tipoTarifario { get; set; } //AVS - RENTAS
        public int cotizacion { get; set; }
        public string idProcAnt { get; set; }
        public string codProduct { get; set; }
        public bool cargaTrama { get; set; }

    }
}
