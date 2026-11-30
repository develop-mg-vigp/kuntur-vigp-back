using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using WSPlataforma.DA;
using WSPlataforma.DA.PrintPolicyPDF;
using WSPlataforma.Entities.CobranzasModel;
using WSPlataforma.Entities.MovementsModel.ViewModel;
using WSPlataforma.Entities.PolicyModel.BindingModel;
using WSPlataforma.Entities.PolicyModel.ViewModel;
using WSPlataforma.Entities.PrintPolicyModel.ViewModel;
using WSPlataforma.Entities.QuotationModel.BindingModel;
using WSPlataforma.Entities.QuotationModel.ViewModel;
using WSPlataforma.Entities.ValBrokerModel;
using WSPlataforma.Util.PrintPolicyUtility;

namespace WSPlataforma.Core
{
    public class PolicyCORE
    {
        private PolicyDA policyDA = new PolicyDA();

        public ResponseVM ValidatePolicyRenov(PolicyRenewBM policyRenew)
        {
            return policyDA.ValidatePolicyRenov(policyRenew);
        }

        public ResponseVM cancelMovement(PolicyMovementCancelBM data)
        {
            return policyDA.cancelMovement(data);
        }

        public List<TransactionAllTypeVM> GetTransactionAllList()
        {
            return policyDA.GetTransactionAllList();
        }

        public List<PolicyTransactionAllVM> GetPolicyTransactionAllList(PolicyTransactionAllSearchBM data)
        {
            return policyDA.GetPolicyTransactionAllList(data);
        }

        public List<PolicyMovAllVM> GetPolicyMovementsTransAllList(PolicyTransactionAllSearchBM data)
        {
            return policyDA.GetPolicyMovementsTransAllList(data);
        }

        public async Task<QuotationDetailVM> GetPolizaEmitCab(string nroCotizacion, string typeMovement, int userCode, int FlagNoCIP = 0, string stransac = null, int cot_detalle = 0)
        {
            return await policyDA.GetPolizaEmitCab(nroCotizacion, typeMovement, userCode, FlagNoCIP, stransac, cot_detalle);
        }

        public List<PolizaEmitComer> GetPolizaEmitComer(int nroCotizacion, int isCotizacion, string stransac = null)
        {
            return policyDA.GetPolizaEmitComer(nroCotizacion, isCotizacion, stransac);
        }

        public List<PolizaEmitDet> GetPolizaEmitDet(int nroCotizacion, int? userCode)
        {
            return policyDA.GetPolizaEmitDet(nroCotizacion, userCode);
        }

        public List<TipoRenovacion> GetTipoRenovacion(TypeRenBM request)
        {
            return policyDA.GetTipoRenovacion(request);
        }

        public List<FrecuenciaPago> GetFrecuenciaPago(int codrenovacion, int producto)
        {
            return policyDA.GetFrecuenciaPago(codrenovacion, producto);
        }

        public List<AnnulmentVM> GetAnnulment()
        {
            return policyDA.GetAnnulment();
        }

        public List<TypeEndoso> GetTypeEndoso()
        {
            return policyDA.GetTypeEndoso();
        }

        public SalidadPolizaEmit SavePolizaEmit(SavePolicyEmit policyEmit, List<IFormFile> files)
        {
            return policyDA.SavePolizaEmitFile(policyEmit, files);
        }

        public List<PolicyDetVM> GetPolizaCot(int nroCotizacion, int nroTransac = 0, int tipo = 0)
        {
            return policyDA.GetPolizaCot(nroCotizacion, nroTransac, tipo);
        }

        public SalidadPolizaEmit transactionSave(PolicyTransactionSaveBM request, List<IFormFile> files)
        {
            return policyDA.transactionSave(request, files);
        }

        public QuotationResponseVM RenewMod(QuotationCabBM request, List<IFormFile> files = null)
        {
            return policyDA.RenewMod(request, files);
        }

        public SalidadPolizaEmit valTransactionPolicy(int nroCotizacion, int idTipo = 0, int perfil = 0, string origen = "COT")
        {
            return policyDA.valTransactionPolicy(nroCotizacion, idTipo, perfil, origen);
        }

        public List<ConfigVM> getDataConfig(string stype)
        {
            return policyDA.getDataConfig(stype);
        }

        public async Task<SalidadPolizaEmit> insertPrePayment(PrePaymentBM request)
        {
            return await policyDA.insertPrePayment(request);
        }

        public QuotationResponseVM ProcesarEndosoVL(QuotationCabBM request, List<IFormFile> files = null)
        {
            return policyDA.ProcesarEndosoVL(request, files);
        }

        public SalidadPolizaEmit insertarHistorial(PolicyTransactionSaveBM request)
        {
            return policyDA.insertarHistorial(request);
        }

        public SalidadPolizaEmit UpdateNLocalBroker(WSPlataforma.Entities.TransactModel.DepBroker BrkList, PolicyTransactionSaveBM requestProtecta) //SCTR-1199
        {
            return policyDA.UpdateNLocalBroker(BrkList, requestProtecta); //SCTR-1199
        }

        public SalidadPolizaEmit regBIO(int nidcotizacion, string nrodoc, string nrocli, string algoritmo, string porcsimil, string urlImagen, string fechaeval, string tipoval, string codigoverif)
        {
            return policyDA.regBIO(nidcotizacion, nrodoc, nrocli, algoritmo, porcsimil, urlImagen, fechaeval, tipoval, codigoverif);
        }

        public QuotationDetailVM validarPendienteCIP(PolizaEmitCAB generic, string nroCotizacion, string typeMovement, int flagNoCIP, QuotationDetailVM response)
        {
            return policyDA.validarPendienteCIP(generic, nroCotizacion, typeMovement, flagNoCIP, response);
        }

        public SalidadPolizaEmit UpdateDatosPer(string sclient, string sproteg)
        {
            return policyDA.UpdateDatosPer(sclient, sproteg);
        }

        public QuotationResponseVM ProcesarTramaEstado(QuotationCabBM request, List<IFormFile> files = null)
        {
            return policyDA.ProcesarTramaEstado(request, files);
        }

        public ResponseAccountStatusVM DownloadExcelPlantillaVidaLey(GetTrama data)
        {
            return new ExcelGenerate().GetPlantillaVidaLey(data);
        }

        public CommissionVLVM getCommissionVL(CommissionVLBM data)
        {
            return policyDA.getCommissionVL(data);
        }

        public ResponseVM relanzarDocumento(RelanzarDocumentoVM data)
        {
            return policyDA.relanzarDocumento(data);
        }

        public async Task<ErrorCode> UpdateNstatePrepay(PrePaymentErrorBM prePayment)
        {
            return await policyDA.UpdateNstatePrepay(prePayment);
        }

        public async Task<SalidadPolizaEmit> insertPrePayment_log(PrePaymentLogBM request)
        {
            return await policyDA.insertPrePayment_log(request);
        }

        public void SaveLog(LogFrontend data)
        {
            policyDA.SaveLog(data);
        }

        public InsuredReportResponse DownloadInsuredReport(InsuredReportIn data)
        {
            SharedDA condicionado = new SharedDA();
            PrintPolicyDA pathPrint = new PrintPolicyDA();
            InsuredReportResponse response = new InsuredReportResponse();
            try
            {
                InsuredReportObj dataConvertir = policyDA.GetDataInsured(data);
                policyDA.insuredPolicyReportExcel(dataConvertir, ref response);
                var NID_CONDICIONADO = condicionado.GetParamConfig("INSURED_REPORT"); //INSURED_REPORT
                List<PrintPathsVM> printPathsVM = pathPrint.GetPathsPrint(NID_CONDICIONADO);
                int count = 0;
                if (printPathsVM.Count == 0)
                {
                    count++;
                    response.MESSAGE = "No se encontraron formatos configurados para generar el pdf.";

                }
                else
                {
                    PrintPolicyService.CreateDocumentInsured(printPathsVM, dataConvertir, ref response);
                }

            }
            catch (Exception ex)
            {
                response.NCODE = 1;
                response.MESSAGE = "Error generando los documentos solicitados => " + ex;
            }

            return response;
        }

        public List<KushkiResponse> GetLinkKushki(string id_sctr, string id_eps)
        {
            return policyDA.GetLinkKushki(id_sctr, id_eps);
        }

        public ValPolicy GetValFact(ValPolicy data)
        {
            return policyDA.GetValFact(data);
        }

        public string GetPolicyTransactionAllListExcel(PolicyTransactionAllSearchBM data)
        {
            return policyDA.GetPolicyTransactionAllListExcel(data);
        }

        public ResponseVM valBilling(ValBillingBM data)
        {
            return policyDA.valBilling(data);
        }

        public InsuredPolicyResponse GetInsuredForTransactionPolicy(PolicyInsuredFilter _data)
        {
            return policyDA.GetInsuredForTransactionPolicy(_data);
        }

        public ResponseVM UpdateInsuredPolicy(UpdateInsuredPolicy request)
        {
            return policyDA.UpdateInsuredPolicy(request);
        }
    }
}