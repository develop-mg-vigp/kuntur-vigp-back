using System.Collections.Generic;

namespace WSPlataforma.Entities.ProviderModel.ViewModel
{
    /*
     * [MIGRACIÓN VIGP]: copiado sin cambios desde shared-kuntur-backend (WSPlataforma.Entities/ProviderModel/ViewModel/ResponseProvider.cs).
     * Solo las clases que usa GetProviderListVIGP. Ojo: existe otra clase Provider en WSPlataforma.Entities.Graphql.
     */
    public class ResponseProvider
    {
        public int cod_error { get; set; }
        public string smessage { get; set; }
        public List<Provider> providerList { get; set; } = new List<Provider>();
    }

    public class Provider
    {
        public int tipo_documento { get; set; }
        public string documento { get; set; }
        public string nombre_legal { get; set; }
        public string cod_proveedor { get; set; }
        public int cod_tabla { get; set; }
        public int cod_detalle { get; set; }
        public string descripcionTp { get; set; }
        public int cod_voucher { get; set; }
        public string descripcionCp { get; set; }
    }
}
