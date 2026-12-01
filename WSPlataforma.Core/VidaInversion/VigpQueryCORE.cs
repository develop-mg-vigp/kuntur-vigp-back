using System.Collections.Generic;
using WSPlataforma.DA.VidaInversion;
using WSPlataforma.Entities.QuotationModel.BindingModel;
using WSPlataforma.Entities.QuotationModel.ViewModel;

namespace WSPlataforma.Core.VidaInversion
{
    /// <summary>
    /// Consulta de cotizaciones VIGP. Origen: shared-kuntur-backend/WSPlataforma.Core/QuotationCORE.cs (allí solo delega en el DA).
    /// </summary>
    public class VigpQueryCORE
    {
        private readonly VigpQueryDA _queryDA;

        public VigpQueryCORE(VigpQueryDA queryDA)
        {
            _queryDA = queryDA;
        }

        public GenericResponseVM GetQuotationsVIGP(QuotationSearchBM data) => _queryDA.GetQuotationsVIGP(data);
        public List<StatusVM> GetStatusList(string certype, string codProduct) => _queryDA.GetStatusList(certype, codProduct);
        public NidStateAndDefStateVM GetNidStateAndDefState(int nidCotizacion) => _queryDA.GetNidStateAndDefState(nidCotizacion);
        public NidStateCotizacVM GetNidStateCotizac(int nidCotizacion) => _queryDA.GetNidStateCotizac(nidCotizacion);
        public QuotationResponseVM UpdateCambioFirma(QuotationCambioFirmaBM request) => _queryDA.UpdateCambioFirma(request);
        public ResponseQuotationDefinitiveVM GetQuotationDefinitiveConsult(QuotationDefinitiveConsultBM data) => _queryDA.GetQuotationDefinitiveConsult(data);
        public List<StatusFileClientVM> GetFileClientStates() => _queryDA.GetFileClientStates();
        public AdditionalInformationPolicyVM GetAdditionalInformationPolicy(AdditionalInformationPolicyBM request) => _queryDA.GetAdditionalInformationPolicy(request);
        public HistorialEvaluacionesVM GetHistorialEvaluaciones(HistorialEvaluacionesBM request) => _queryDA.GetHistorialEvaluaciones(request);
    }
}
