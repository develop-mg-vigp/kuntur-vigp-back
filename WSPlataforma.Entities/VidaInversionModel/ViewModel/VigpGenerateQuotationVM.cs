using System.Collections.Generic;
using WSPlataforma.Entities.Graphql;

namespace WSPlataforma.Entities.VidaInversionModel.ViewModel
{
    /*
     * [MIGRACIÓN VIGP]: salidas de GenerateQuotation copiadas desde shared-kuntur-backend (no existían en este repo).
     * TariffPlanVigpData y sus clases hijas sí existen en Graphql/TariffGraph.cs (idénticas al legado) y se reutilizan.
     */

    /// <summary>
    /// Respuesta del tarifario VIGP.
    /// Origen: shared-kuntur-backend/WSPlataforma.Entities/Graphql/TariffGraph.cs
    /// </summary>
    public class TariffPlanVigpVM
    {
        public TariffPlanVigpData Data { get; set; }
        public bool IsSuccessful { get; set; }
        public string Message { get; set; }
        public List<string> Error { get; set; }
    }

    /// <summary>
    /// Resultado de las validaciones de negocio previas a cotizar.
    /// Origen: shared-kuntur-backend/WSPlataforma.Entities/QuotationModel/ViewModel/GenericValidationsQuotationVIGPVM.cs
    /// </summary>
    public class GenericValidationsQuotationVIGPVM
    {
        public int P_COD_ERR { get; set; }
        public string P_MESSAGE { get; set; }
    }
}
