using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
using WSPlataforma.DA;
using WSPlataforma.Entities.CalidadDatosModel.BindingModel;
using WSPlataforma.Entities.CalidadDatosModel.ViewModel;
using WSPlataforma.Entities.Graphql;
using WSPlataforma.Entities.HistoryCreditServiceModel.BindingModel;
using WSPlataforma.Entities.HistoryCreditServiceModel.ViewModel;
using WSPlataforma.Entities.PolicyModel.BindingModel;
using WSPlataforma.Entities.QuotationModel.BindingModel;
using WSPlataforma.Entities.QuotationModel.BindingModel.QuotationModification;
using WSPlataforma.Entities.QuotationModel.ViewModel;
using WSPlataforma.Entities.SharedModel.BindingModel;
using WSPlataforma.Entities.SourceXClientModel.BindingModel;
using WSPlataforma.Entities.SourceXClientModel.ViewModel;
using WSPlataforma.Util;

namespace WSPlataforma.Core
{
    public class QuotationCORE
    {
        private QuotationDA quotationDA = new QuotationDA();
        public SalidaInfoAuthBaseVM GetInfoQuotationAuth(InfoAuthBM infoAuth)
        {
            return quotationDA.GetInfoQuotationAuth(infoAuth);
        }

        public string GetProcessCode(int numeroCotizacion)
        {
            return quotationDA.GetProcessCode(numeroCotizacion);
        }

        public QuotationResponseVM ValidarReglasPago(ValidarPagoBM request)
        {
            return quotationDA.ValCotizacion(request.ncotizacion, request.nusercode);
        }

        public List<BandejaVM> GetBandejaList(BandejaBM bandejaBM)
        {
            return quotationDA.GetBandejaList(bandejaBM);
        }

        public GenericResponseVM ChangeStatusVL(StatusChangeBM data, List<IFormFile> fileList)
        {
            return quotationDA.ChangeStatusVL(data, fileList, null);
        }

        public CreditHistoryVM GetConfigCreditHistory(ConsultVM consultVM)
        {
            return quotationDA.GetConfigCreditHistory(consultVM);
        }

        public SalidaTramaBaseVM readInfoTramaDetail(ValidaTramaBM validaTramaBM, ref SalidaTramaBaseVM obj)
        {
            return quotationDA.readInfoTramaDetail(validaTramaBM, ref obj);
        }

        public SalidaTramaBaseVM readInfoTrama(ValidaTramaBM validaTramaBM, ref SalidaTramaBaseVM obj)
        {
            return quotationDA.readInfoTrama(validaTramaBM, ref obj);
        }

        public void ValidateTramaVL_ECOM(ValidaTramaBM validaTramaBM, ref InsuredDataQuality errorList, bool variablePD = true)
        {
            quotationDA.ValidateTramaVL_ECOM(validaTramaBM, ref errorList, variablePD);
        }

        public void ValidateTramaVL(ValidaTramaBM validaTramaBM, ref InsuredDataQuality errorList, bool variablePD = true, int validaTramaMasiva = 0)
        {
            quotationDA.ValidateTramaVL(validaTramaBM, ref errorList, variablePD, validaTramaMasiva);
        }

        public SalidaErrorBaseVM UpdateClientHomolog(string nid_proc)
        {
            return quotationDA.UpdateClientHomolog(nid_proc);
        }

        public SalidaErrorBaseVM UpdateTramaAsegurados(string nid_proc)
        {
            return quotationDA.UpdateTramaAsegurados(nid_proc);
        }

        public SalidaErrorBaseVM ObtenerValidacionTramaM(string nidproc, int nbranch, int nproduct)
        {
            return quotationDA.ObtenerValidacionTramaM(nidproc, nbranch, nproduct);
        }

        public void deleteProcess(string idProcess)
        {
            quotationDA.deleteProcess(idProcess);
        }

        public SalidaTramaBaseVM SaveUsingOracleBulkCopy(DataTable dt)
        {
            return quotationDA.SaveUsingOracleBulkCopy(dt);
        }

        public GenericResponseVM GetTrackingList(TrackingBM data)
        {
            return quotationDA.GetTrackingList(data);
        }

        public string tramitePendiente(QuotationTrackingVM info, int condicionado)
        {
            return quotationDA.tramitePendiente(info, condicionado);
        }

        public GenericResponseVM GetQuotationList(QuotationSearchBM dataToSearch)
        {
            return quotationDA.GetQuotationList(dataToSearch);
        }

        public GenericResponseVM GetPolicyList(QuotationSearchBM dataToSearch)
        {
            return quotationDA.GetPolicyList(dataToSearch);
        }

        public List<StatusVM> GetStatusList(string certype, string codProduct)
        {
            return quotationDA.GetStatusList(certype, codProduct);
        }

        public List<ReasonVM> GetReasonList(Int32 statusCode, string branch)
        {
            return quotationDA.GetReasonList(statusCode, branch);
        }

        public async Task<QuotationResponseVM> InsertQuotation(QuotationCabBM request, List<IFormFile> files, dataQuotation_EPS request_EPS)
        {
            return await quotationDA.InsertQuotation(request, files, request_EPS);
        }

        public async Task<QuotationResponseVM> ValidateQuotationEstadoMatriz(QuotationCabBM request, int NID_COTIZACION, int usercode, List<IFormFile> files = null)
        {
            return await quotationDA.ValidateQuotationEstadoMatriz(request, NID_COTIZACION, usercode, files);
        }

        public QuotationResponseVM UpdateReQuotation(InfoPropBM request)
        {
            return quotationDA.UpdateReQuotation(request);
        }

        public string GetProcessCodePD(string nrocotizacion)
        {
            return quotationDA.GetProcessCodePD(nrocotizacion);
        }

        public EmitPolVM TRAS_CARGA_ASE(ProcesaTramaBM request)
        {
            return quotationDA.TRAS_CARGA_ASE(request);
        }

        public EmitPolVM INS_JOB_CLOSE_SCTR(ProcesaTramaBM request)
        {
            return quotationDA.INS_JOB_CLOSE_SCTR(request);
        }

        public BrokerResponseVM SearchBroker(BrokerSearchBM data)
        {
            return quotationDA.SearchBroker(data);
        }

        public QuotationResponseVM ModifyQuotation(QuotationModification data, List<IFormFile> statusChangeFileList)
        {
            return quotationDA.ModifyQuotation(data, statusChangeFileList);
        }

        public string equivalentMunicipality(Int64 municipality)
        {
            return quotationDA.equivalentMunicipality(municipality);
        }

        public string GetIgv(QuotationIGVBM data)
        {
            return quotationDA.GetIgv(data);
        }

        public async Task<CalidadDatosResponseVM> GesCliente360(CalidadDatosRequestBM data, string asegurado)
        {
            return await quotationDA.GesCliente360(data, asegurado);
        }

        public List<ComisionVM> ComisionGet(int nroCotizacion)
        {
            return quotationDA.ComisionGet(nroCotizacion);
        }

        public List<GlossVM> GlossGet()
        {
            return quotationDA.GlossGet();
        }
        public void insertHistTrama(ValidaTramaBM trama)
        {
            quotationDA.insertHistTrama(trama);
        }

        public List<PlanVM> GetPlansList(PlanBM data)
        {
            return quotationDA.GetPlansList(data);
        }

        public SalidaTramaBaseVM getDetail(validaTramaVM objValida, ref SalidaTramaBaseVM obj)
        {
            return quotationDA.getDetail(objValida, ref obj);
        }

        public SalidaTramaBaseVM getDetailAmount(validaTramaVM objValida, ref SalidaTramaBaseVM obj)
        {
            return quotationDA.getDetailAmount(objValida, ref obj);
        }

        public async Task<GenericResponseVM> UpdateStatusQuotationVidaLey(UpdateStatusQuotationBM data, List<CoberturaItemRequest> coberturasList)
        {
            return await quotationDA.UpdateStatusQuotationVidaLey(data, coberturasList).ConfigureAwait(false);
        }

        public QuotationRequestDM ReadInfoQuotationDM(int nroCotizacion)
        {
            return quotationDA.ReadInfoQuotationDM(nroCotizacion);
        }

        public string GetCodeuserByUsername(string username)
        {
            return quotationDA.GetCodeuserByUsername(username);
        }
        public GenericResponseVM DeleteQuotationCover(int idCotizacion)
        {
            return quotationDA.DeleteQuotationCover(idCotizacion);
        }

        public QuotationResponseVM ValidateRetroactivity(QuotationCabBM request)
        {
            return quotationDA.ValRetroCotizacion(request, Convert.ToInt32(request.NumeroCotizacion));
        }

        public QuotationResponseVM UpdateFechaEfectoAsegurado(QuotationCabBM request)
        {
            return quotationDA.UpdateFechaEfectoAsegurado(request);
        }

        public string GetExcelQuotationList(QuotationSearchBM dataToSearch)
        {
            return quotationDA.GetExcelQuotationList(dataToSearch);
        }

        public void ValidateTramaEndosoVL(ValidaTramaBM validaTramaBM, ref InsuredDataQuality errorList, bool variablePD = true, int validaTramaMasiva = 0)
        {
            quotationDA.ValidateTramaEndosoVL(validaTramaBM, ref errorList, variablePD, validaTramaMasiva);
        }

        public SalidaTramaBaseVM readInfoTramaEndoso(ValidaTramaBM validaTramaBM, ref SalidaTramaBaseVM obj)
        {
            return quotationDA.readInfoTramaEndoso(validaTramaBM, ref obj);
        }

        public async Task<GenericResponseVM> getFechaFin(string fecha, int freq)
        {
            return await quotationDA.getFechaFin(fecha, freq);
        }

        public void InsertLog(long cotizacion, string proceso, string url, string parametros, string resultados, string nid_proc = null)
        {
            quotationDA.InsertLog(cotizacion, proceso, url, parametros, resultados, nid_proc);
        }

        public List<StatusVM> GetStatusListRQ(string certype, string codProduct)
        {
            return quotationDA.GetStatusListRQ(certype, codProduct);
        }

        public List<insuredGraph> GetTramaAsegurado(string codProceso, string nbranch = null)
        {
            return quotationDA.GetTramaAsegurado(codProceso, nbranch);
        }

        public PremiumFixVM TotalPremiumFix(PremiumFixBM data)
        {
            return quotationDA.TotalPremiumFix(data);
        }

        public PremiumFixVM TotalPremiumCred(PremiumFixBM data) //AVS PRY NC
        {
            return quotationDA.TotalPremiumCred(data);
        }

        public CipValidateVM validarCipExistente(CipValidateBM data)
        {
            return quotationDA.validarCipExistente(data);
        }

        public void UpdCargaTramaEndoso(ValidaTramaBM validaTramaBM)
        {
            quotationDA.UpdCargaTramaEndoso(validaTramaBM);
        }

        public int cantidadMeses(int renovationType, int nbranch = 0)
        {
            return new GraphqlDA().cantidadMeses(renovationType, nbranch);
        }

        public long getMaxTrama(string param, string codRamo)
        {
            return quotationDA.getMaxTrama(param, codRamo);
        }

        public SalidaTramaBaseVM InsertDataEC(ValidaTramaEcommerce data)
        {
            return quotationDA.InsertDataEC(data);
        }

        public List<coberturasDetail> getCoverEcommerce(ValidaTramaEcommerce objValida, int cod_plan)
        {
            return quotationDA.getCoverEcommerce(objValida, cod_plan);
        }
        public bool ValEstadoCotizacion(string nroCotizacion)
        {
            return quotationDA.ValEstadoCotizacion(nroCotizacion);
        }

        public string ObtenerCorreoBroker(string nroCotizacion)
        {
            return quotationDA.ObtenerCorreoBroker(nroCotizacion);
        }

        // GCAA 30012024
        public bool ValTransaccionCotizacion(string nroCotizacion, int opcion)
        {
            return quotationDA.ValTransaccionCotizacion(nroCotizacion, opcion);
        }

        public async Task<QuotationResponseVM> updateCotizacionClienteEstado(QuotationCabBM request)
        {
            return await quotationDA.updateCotizacionClienteEstado(request);
        }

        public EmitPolVM finalizarCotizacionEstadoVL(ProcesaTramaBM request)
        {
            return quotationDA.finalizarCotizacionEstadoVL(request);
        }

        public SalidaErrorBaseVM updateCargaExclusion(ValidaTramaBM validaTramaBM)
        {
            return quotationDA.updateCargaExclusion(validaTramaBM);
        }

        public validateBrokerVL validateBroker(validateBrokerVL data)
        {
            return quotationDA.validateBroker(data);
        }
        public GenericResponseVM NullQuotationCIP(QuotationCabBM data)
        {
            return quotationDA.NullQuotationCIP(data);
        }

        public QuotationVM GetCotizacionPre(QuotationCabBM data)
        {
            return quotationDA.GetCotizacionPre(data);
        }

        public string GetParamConfig(string param)
        {
            return quotationDA.GetParamConfig(param);
        }

        public string getValidarTasaDiferenciada(string quotationNumber, int tipo)
        {
            return quotationDA.getValidarTasaDiferenciada(quotationNumber, tipo);
        }

        public string getRecotizacion(string tipo, string cotizacion)
        {
            return quotationDA.getRecotizacion(tipo, cotizacion);
        }

        public string postInsertCatRangos(string tipo, string cotizacion)
        {
            return quotationDA.postInsertCatRangos(tipo, cotizacion);
        }

        public bool getValidationPremium(PaymentModel data)
        {
            return quotationDA.getValidationPremium(data);
        }

        public SalidaTramaBaseVM readInfoPlanVL(ValidaTramaBM validaTramaBM, SalidaTramaBaseVM data, ref SalidaTramaBaseVM response) //AVS - MEJORA PLAN
        {
            return quotationDA.readInfoPlanVL(validaTramaBM, data, ref response);
        }

        public int GetOmitirRiesgo(ConsultBM request)
        {
            return quotationDA.GetOmitirRiesgo(request);
        }

        public async Task<int> validateDataQuality(string nbranch)
        {
            return await quotationDA.validateDataQuality(nbranch).ConfigureAwait(false);
        }

        public bool ValQuotationTeq(string data)
        {
            return quotationDA.ValQuotationTeq(data); // cuando encuentra pendiente o creado es true
        }

        public void InsStatusQuotationTeq(string nid_Cotizacion, string JSON)
        {
            InsStatusTeq data = new InsStatusTeq()
            {
                P_NID_COTIZACION = int.Parse(nid_Cotizacion),
                CJSON = JSON
            };
            quotationDA.InsStatusQuotationTeq(data);
        }

        public void UpdStatusQuotationTeq(string NIDCOTIZACION, int NSTATUS, string MESSAGE)
        {

            LogControl.save("UpdStatusQuotationTeq", $"Numero de cotizacion => {NIDCOTIZACION} / Estado cotizacion = {NSTATUS} / Mensaje = {MESSAGE}", "2");

            UpdStatusTeq obj = new UpdStatusTeq()
            {
                P_NIDCOTIZACION = int.Parse(NIDCOTIZACION),
                P_NSTATUS = NSTATUS,
                P_SRESULT = MESSAGE

            };

            quotationDA.UpdStatusQuotationTeqDA(obj);
        }

        public bool ValJobInProgress(string nid_cotizacion)
        {
            return quotationDA.ValJobInProgress(nid_cotizacion);
        }

        public async Task<CalidadDatosResponseVM> GesCliente360(CalidadadDatosInsBM data)
        {
            return await quotationDA.GesCliente360(data);
        }

        public async Task<CalidadDatosResponseVM> GesCliente360Reniec(DataQualityReniecBM data, string token)
        {
            return await quotationDA.GesCliente360Reniec(data, token);
        }

        public async Task<SourceXClientVM> SourceXClient(SourceXClientBM data)
        {
            return await quotationDA.SourceXClient(data);
        }

        public DataTable prepareDataTable(IFormFile upload, DataTable dataTable, validaTramaVM objValida, ref int cantidadTrabajadores, ref int countTrama, ref SalidaTramaBaseVM responseMain)
        {
            return quotationDA.prepareDataTable(upload, dataTable, objValida, ref cantidadTrabajadores, ref countTrama, ref responseMain);
        }

        public valTramaError GetEstadoTrama(getEstadoTrama data)
        {
            return quotationDA.GetEstadoTrama(data);
        }

        public SalidaErrorBaseVM UpdateSalaryCabVley(TopeRemVley obj)
        {
            return quotationDA.UpdateSalaryCabVley(obj);
        }

        public UpdateStatusQuotationVM UpdStatusQuotationVL(UpdStatusQuotationBM request)
        {
            return quotationDA.UpdStatusQuotationVL(request);
        }

        public UpdateStatusQuotationVM SetDataVL(UpdStatusQuotationBM request)
        {
            return quotationDA.SetDataVL(request);
        }

        public GenericResponseVM ProcesaRangos(UpdStatusQuotationBM request)
        {
            return quotationDA.ProcesaRangos(request);
        }

        public void getCalculosPrima(ValidaTramaBM validaTramaBM, ref SalidaTramaBaseVM obj, int isRateProposal)
        {
            quotationDA.GetCotizadorVley(validaTramaBM, ref obj, isRateProposal);
        }

        public bool ValidateCotizador(int NidCotizacion, int NidBranch, int NidProduct, int NTypeTransac)
        {
            return quotationDA.ValidateCotizador(NidCotizacion, NidBranch, NidProduct, NTypeTransac);
        }

        public void InsQuotationSendDevmente(int? nid_cotizacion, string trxCode)
        {
            if (nid_cotizacion != null && nid_cotizacion != 0)
            {
                QuotationSendToDevmente data = new QuotationSendToDevmente()
                {
                    P_NID_COTIZACION = Convert.ToInt32(nid_cotizacion),
                    P_TRX_CODE = trxCode
                };

                quotationDA.InsQuotationSendDevmente(data);
            }
        }

        public void UpdQuotationSendDevmente(int? nid_cotizacion, int nstatus, string result)
        {
            if (nid_cotizacion != null && nid_cotizacion != 0)
            {
                QuotationSendToDevmente data = new QuotationSendToDevmente()
                {
                    P_NID_COTIZACION = Convert.ToInt32(nid_cotizacion),
                    P_NSTATUS = nstatus,
                    P_SRESULT = result
                };

                quotationDA.UpdQuotationSendDevmente(data);
            }
        }

        public bool GetFlagRMV(int? nbranch = 73, int? nproduct = 1)
        {
            return quotationDA.GetFlagRMV(nbranch, nproduct);
        }

        public RMVVM GetRMV(RMVBM request)
        {
            return quotationDA.GetRMV(request);
        }
        //--INI<SD-85936 - 12/06/2026>--
        public void getValRMV(RMVBM request, ref SalidaTramaBaseVM objs)
        {
            quotationDA.getValRMV(request, ref objs);
        }
        //--FIN<SD-85936 - 12/06/2026>--

        public async Task<ResponseGraph> getSegmentGraph(string segmentId, string nbranch)
        {
            return await new GraphqlDA().getSegmentGraph(segmentId, nbranch);
        }

        public List<QuotationCoverVM> GetQuotationCoverByNumQuotation(long nroCotizacion)
        {
            return quotationDA.GetQuotationCoverByNumQuotation(nroCotizacion);
        }

        public PremiumFixVM ReverseMovementsIncomplete(PremiumFixBM data)
        {
            return quotationDA.ReverseMovementsIncomplete(data);
        }
    }
}
