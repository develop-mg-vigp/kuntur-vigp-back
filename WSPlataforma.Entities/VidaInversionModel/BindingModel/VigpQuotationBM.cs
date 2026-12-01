using System;

namespace WSPlataforma.Entities.VidaInversionModel.BindingModel
{
    /*
     * [MIGRACIÓN VIGP]: copiado desde shared-kuntur-backend. Es el contrato de entrada del front: no renombrar propiedades.
     * QuotationCabBM y QuotationVM (entradas de varios endpoints) se reutilizan de QuotationModel.
     */

    /// <summary>Origen: QuotationModel/ViewModel/QuotationResponseVM.cs</summary>
    public class ValidateFundDateBM
    {
        public DateTime P_FECHA_ABONO { get; set; }
    }

    /// <summary>Calidad de datos por ramo. Origen: QuotationModel/ViewModel/QuotationResponseVM.cs</summary>
    public class DataQualityBM
    {
        public string NBRANCH { get; set; }
        public int NACTIVE { get; set; }
    }

    /// <summary>Origen: QuotationModel/BindingModel/ExpirDateBM.cs</summary>
    public class ExpirDateBM
    {
        public int Nid_cotizacion { get; set; }
        public string Nidproc { get; set; }
    }

    /// <summary>Filtro de la lista de planes del tarifario. Origen: Graphql/TariffGraph.cs</summary>
    public class TariffPlanListBM
    {
        public int Ntarifario_id { get; set; }
        public int Nbranch { get; set; }
        public int Nproduct { get; set; }
    }
}
