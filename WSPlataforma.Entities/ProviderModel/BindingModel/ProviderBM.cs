namespace WSPlataforma.Entities.ProviderModel.BindingModel
{
    /*
     * [MIGRACIÓN VIGP]: copiado sin cambios desde shared-kuntur-backend (WSPlataforma.Entities/ProviderModel/BindingModel/ProviderBM.cs).
     * Solo la clase que usa GetProviderListVIGP (el front manda { ramo }).
     */
    public class ProviderBM
    {
        public int tipo_busqueda { get; set; }
        public int tipo_documento { get; set; }
        public string documento { get; set; }
        public string nombre_legal { get; set; }
        public int ramo { get; set; }
        public string estado { get; set; }
    }
}
