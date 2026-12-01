using System.Collections.Generic;

namespace WSPlataforma.Entities.VidaInversionModel.BindingModel
{
    /*
     * [MIGRACIÓN VIGP]: entradas de GenerateQuotation copiadas desde shared-kuntur-backend (no existían en este repo).
     * Son contrato del front / del tarifario externo: no renombrar propiedades.
     * Las entidades compartidas idénticas al legado (QuotationCabBM, validaTramaVM, aseguradoMas, PerfilamientoBM,
     * clases Graphql del tarifario) se reutilizan desde sus namespaces originales.
     */

    /// <summary>
    /// Request al tarifario VIGP (clave tarifarioVIGP).
    /// Origen: shared-kuntur-backend/WSPlataforma.Entities/Graphql/TariffGraph.cs
    /// </summary>
    public class TariffPlanVigpBM
    {
        public string dClientBirthday { get; set; }
        public int nSexId { get; set; }
        public int nCurrencyId { get; set; }
        public double nClientUniquePremium { get; set; } // Aporte
    }

    /// <summary>
    /// Fondo de la cotización (campo multipart "objFund" del front).
    /// Origen: shared-kuntur-backend/WSPlataforma.Entities/QuotationModel/ViewModel/QuotationResponseVM.cs
    /// </summary>
    public class QuotationFunds
    {
        public string P_SDESCRIPT { get; set; }
        public int P_NFUNDS { get; set; }
        public int P_NCOREFUND { get; set; }
        public int P_NBRANCH { get; set; }
        public int P_NPRODUCT { get; set; }
        public double P_NPARTICIP { get; set; }
        public int P_NUSERCODE { get; set; }
        public string P_SREADDRESS { get; set; }
        public double? P_NQUAN_AVAIL { get; set; }
        public string P_SACTIVFOUND { get; set; }
        public int P_NORIGIN { get; set; }
        public string P_SAPV { get; set; }
        public double P_NINTPROY { get; set; }
        public double? P_NINTPROYVAR { get; set; }
        public double P_NSCENERY1 { get; set; }
        public double P_NSCENERY2 { get; set; }
        public double P_NSCENERY3 { get; set; }
    }

    /// <summary>
    /// Contenedor de fondos ({"funds":[...]}).
    /// Origen: shared-kuntur-backend/WSPlataforma.Entities/QuotationModel/ViewModel/QuotationResponseVM.cs
    /// </summary>
    public class InsQuotationFundsBM
    {
        public List<QuotationFunds> funds { get; set; }
    }
}
