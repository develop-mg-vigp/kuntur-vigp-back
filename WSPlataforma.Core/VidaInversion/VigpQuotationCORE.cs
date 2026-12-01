using System;
using System.Collections.Generic;
using System.Globalization;
using System.Threading.Tasks;
using WSPlataforma.DA.VidaInversion;
using WSPlataforma.Entities.PerfilamientoModel.ViewModel;
using WSPlataforma.Entities.ProspectModel.BindingModel;
using WSPlataforma.Entities.QuotationModel.BindingModel;
using WSPlataforma.Entities.QuotationModel.ViewModel;
using WSPlataforma.Entities.VidaInversionModel.BindingModel;
using WSPlataforma.Entities.VidaInversionModel.ViewModel;

namespace WSPlataforma.Core.VidaInversion
{
    /// <summary>
    /// Núcleo de cotización VIGP.
    /// Origen: shared-kuntur-backend/WSPlataforma.Core/QuotationCORE.cs (allí solo delega en el DA) y, para
    /// UpdDateFundQuotation, la validación que el legado hacía en el controlador.
    /// </summary>
    public class VigpQuotationCORE
    {
        private static readonly CultureInfo LegacyCulture = CultureInfo.GetCultureInfo("es-MX");

        private readonly VigpQuotationDA _quotationDA;

        public VigpQuotationCORE(VigpQuotationDA quotationDA)
        {
            _quotationDA = quotationDA;
        }

        // Catálogos y tarifario
        public List<InvestmentFundsVM> InvestmentFunds() => _quotationDA.InvestmentFunds();
        public Task<TariffPlanListVM> GetListaPlanes(TariffPlanListBM data) => _quotationDA.GetListaPlanes(data);
        public List<RelationBenefeciariesVM> GetRelationBenefeciaries() => _quotationDA.GetRelationBenefeciaries();
        public List<PefilamietoItemVM> GetScoringOptions() => _quotationDA.GetScoringOptions();

        /// <summary>1 si la calidad de datos está activa para el ramo. El legado asignaba el resultado a data.NACTIVE y lo devolvía.</summary>
        public int GetIsActiveDataQuality(DataQualityBM data)
        {
            data.NACTIVE = _quotationDA.ValidateDataQuality(data.NBRANCH);
            return data.NACTIVE;
        }

        // Cotizaciones del cliente
        public List<QuotationVM> GetCotizacionesVigentesVIGP(ProspectClientBM data) => _quotationDA.GetCotizacionesVigentesVIGP(data);
        public List<QuotationVM> GetCotizacionesNoVigentesVIGP(ProspectClientBM data) => _quotationDA.GetCotizacionesNoVigentesVIGP(data);
        public QuotationResponseVM CancelQuote(QuotationVM data) => _quotationDA.CancelQuote(data);
        public QuotationVM GetCotizacionPre(QuotationCabBM data) => _quotationDA.GetCotizacionPre(data);

        // Fechas
        public string GetFechaFinVigenciaPoliza(QuotationCabBM data) => _quotationDA.GetFechaFinVigenciaPoliza(data);
        public ValidateLastsDaysMonthsVM ValidateLastsDaysMonths(string valDate) => _quotationDA.ValidateLastsDaysMonths(valDate);
        public ExpirDateVM GetExpirDate(ExpirDateBM data) => _quotationDA.GetExpirDate(data);
        public ValidateFundDateVM ValidateFundDate(ValidateFundDateBM data) => _quotationDA.ValidateFundDate(data);

        /// <summary>
        /// Valida la fecha de abono y, si es válida, la graba en la cotización (VIGP-619).
        /// </summary>
        /// <remarks>
        /// Paridad con el controlador del legado: si el SP de validación responde P_NCODE = 1 (error técnico)
        /// se corta con P_COD_ERR = 1. Una fecha "inválida" (IS_VALID = false con P_NCODE = 0) no corta.
        /// Si P_DDATE_FUND no es una fecha, el legado respondía 500; aquí también (la excepción no se captura).
        /// </remarks>
        public QuotationResponseVM UpdDateFundQuotation(QuotationCabBM request)
        {
            var validation = _quotationDA.ValidateFundDate(new ValidateFundDateBM
            {
                P_FECHA_ABONO = Convert.ToDateTime(request.P_DDATE_FUND, LegacyCulture)
            });

            if (validation.P_NCODE == 1)
            {
                return new QuotationResponseVM { P_COD_ERR = 1, P_MESSAGE = validation.P_SMESSAGE };
            }

            return _quotationDA.UpdDateFundQuotation(request);
        }
    }
}
