using System.Collections.Generic;
using WSPlataforma.Entities.Graphql;

namespace WSPlataforma.Entities.VidaInversionModel.ViewModel
{
    /*
     * [MIGRACIÓN VIGP]: copiado desde shared-kuntur-backend. Es el contrato de salida hacia el front: no renombrar propiedades.
     * Las entidades grandes compartidas (QuotationVM, QuotationResponseVM) se reutilizan de QuotationModel:
     * en este repo son idénticas a las del legado.
     */

    /// <summary>Fondo de inversión. Origen: InvestmentFundsModel/ViewModel/InvestmentFundsVM.cs</summary>
    public class InvestmentFundsVM
    {
        public int NFUNDS { get; set; }
        public string SDESCRIPT { get; set; }
        public long NQUAN_AVAIL { get; set; }
        public long NQUAN_MAX { get; set; }
        public long NQUAN_MIN { get; set; }
        public string SSTATREGT { get; set; }
        public int NCOUNTRY { get; set; }
        public int NSERIES { get; set; }
        public int NRUN { get; set; }
        public string STICKER { get; set; }
        public string SISIN_CODE { get; set; }
        public string SGUARANTEED { get; set; }
        public string SROUTINE { get; set; }
        public string SCREDIT { get; set; }
        public string SLARGE_DES { get; set; }
        public string SSHORT_DES { get; set; }
    }

    /// <summary>Relación del beneficiario con el asegurado (combo). Origen: SharedModel/ViewModel/RelationBenefeciariesVM.cs</summary>
    public class RelationBenefeciariesVM
    {
        public string COD_ELEMENTO { get; set; }
        public string GLS_ELEMENTO { get; set; }
    }

    /// <summary>Origen: QuotationModel/ViewModel/QuotationResponseVM.cs</summary>
    public class ValidateFundDateVM
    {
        public int P_NCODE { get; set; }
        public string P_SMESSAGE { get; set; }
        public bool IS_VALID { get; set; }
    }

    /// <summary>
    /// 1 = sí, 0 = no; 2 en todos si el SP falla (paridad). Origen: QuotationModel/ViewModel/QuotationResponseVM.cs
    /// </summary>
    public class ValidateLastsDaysMonthsVM
    {
        public int P_IS_LAST_DAY { get; set; }
        public int P_IS_PENULTIMATE_DAY { get; set; }
        public int P_IS_SECOND_TO_LAST_DAY { get; set; }
        public int P_IS_PASSING_SECOND_TO_LAST_DAY { get; set; }
    }

    /// <summary>Origen: QuotationModel/ViewModel/ExpirDateVM.cs</summary>
    public class ExpirDateVM
    {
        public string P_EXPIR_DATE_FORMATTED { get; set; }
    }

    /// <summary>
    /// Respuesta del servicio tarifario (lista de planes VIGP). Origen: Graphql/TariffGraph.cs.
    /// TariffPlanItem / TariffPlanFunds se reutilizan de WSPlataforma.Entities.Graphql (ya existen en este repo).
    /// </summary>
    public class TariffPlanListVM
    {
        public TariffPlanList Data { get; set; }
        public List<string> Error { get; set; }
        public bool IsSuccessful { get; set; }
        public string Message { get; set; }
    }

    public class TariffPlanList
    {
        public List<TariffPlanItem> Aplans { get; set; }
    }
}
