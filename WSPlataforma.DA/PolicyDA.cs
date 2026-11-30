using ClosedXML.Excel;
using Microsoft.AspNetCore.Http;

using Newtonsoft.Json.Linq;
using Oracle.ManagedDataAccess.Client;
using SpreadsheetLight;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using WSPlataforma.Entities.CalidadDatosModel.BindingModel;
using WSPlataforma.Entities.CoberturaModel;
using WSPlataforma.Entities.MovementsModel.ViewModel;
using WSPlataforma.Entities.PolicyModel.BindingModel;
using WSPlataforma.Entities.PolicyModel.ViewModel;
using WSPlataforma.Entities.QuotationModel.BindingModel;
using WSPlataforma.Entities.TransactModel;
using WSPlataforma.Entities.ValBrokerModel;
using WSPlataforma.Util;
using WSPlataforma.Util.PrintPolicyUtility;
using static WSPlataforma.Entities.CoberturaModel.EntityCobertura;
using quotationVM = WSPlataforma.Entities.QuotationModel.ViewModel;

namespace WSPlataforma.DA
{
    public class PolicyDA : ConnectionBase
    {
        private SharedMethods sharedMethods = new SharedMethods();
        private QuotationDA QuotationDA = new QuotationDA();

        //Ini Multiventanas
        private static readonly SemaphoreSlim _semaphore = new SemaphoreSlim(1, 1);
        //Fin Multiventanas

        public ResponseVM ValidatePolicyRenov(PolicyRenewBM policyRenew)
        {
            var response = new ResponseVM();

            using (OracleConnection cn = new OracleConnection(AppConfigHelper.GetConnectionString("cnxStringOracleTIMEP")))
            {
                using (OracleCommand cmd = new OracleCommand())
                {
                    try
                    {
                        OracleDataReader dr;

                        cmd.Connection = cn;
                        cmd.CommandText = ProcedureName.pkg_Poliza + ".VAL_POLICY_RENOV";
                        cmd.CommandType = CommandType.StoredProcedure;

                        cmd.Parameters.Add(new OracleParameter("P_NBRANCH", OracleDbType.Int32, policyRenew.NBRANCH, ParameterDirection.Input));
                        cmd.Parameters.Add(new OracleParameter("P_NPRODUCT", OracleDbType.Int32, policyRenew.NPRODUCT, ParameterDirection.Input));
                        cmd.Parameters.Add(new OracleParameter("P_NPOLICY", OracleDbType.Int64, policyRenew.NPOLICY, ParameterDirection.Input));
                        cmd.Parameters.Add(new OracleParameter("P_NID_COTIZACION", OracleDbType.Int32, policyRenew.NID_COTIZACION, ParameterDirection.Input));
                        if (policyRenew.NTYPE_TRANSAC != 0)
                        {
                            cmd.Parameters.Add(new OracleParameter("P_NTYPE_TRANSAC", OracleDbType.Int32, policyRenew.NTYPE_TRANSAC, ParameterDirection.Input));
                        }

                        // OUTPUT
                        OracleParameter P_NCODE = new OracleParameter("P_NCODE", OracleDbType.Int32, 4000, response.P_NCODE, ParameterDirection.Output);
                        OracleParameter P_SMESSAGE = new OracleParameter("P_SMESSAGE", OracleDbType.Varchar2, 4000, response.P_SMESSAGE, ParameterDirection.Output);

                        cmd.Parameters.Add(P_NCODE);
                        cmd.Parameters.Add(P_SMESSAGE);

                        cn.Open();
                        dr = cmd.ExecuteReaderSafe(CommandBehavior.CloseConnection);

                        response.P_NCODE = P_NCODE.Value.ToString();
                        response.P_SMESSAGE = P_SMESSAGE.Value.ToString();

                        dr.Close();
                    }
                    catch (Exception ex)
                    {
                        response.P_NCODE = "1";
                        response.P_SMESSAGE = ex.Message;
                        LogControl.save("ValidatePolicyRenov", ex.ToString(), "3");
                    }
                    finally
                    {
                        if (cn.State == ConnectionState.Open) cn.Close();
                    }
                }
            }
            return response;
        }

        public ResponseVM cancelMovement(PolicyMovementCancelBM data)
        {
            var response = new ResponseVM();

            using (OracleConnection cn = new OracleConnection(AppConfigHelper.GetConnectionString("cnxStringOracleTIMEP")))
            {
                using (OracleCommand cmd = new OracleCommand())
                {
                    try
                    {
                        OracleDataReader dr;

                        cmd.Connection = cn;
                        cmd.CommandText = ProcedureName.pkg_GeneraTransac + ".SP_PROCESO_REVERSO_RI";
                        cmd.CommandType = CommandType.StoredProcedure;

                        cmd.Parameters.Add(new OracleParameter("P_NIDHEADERPROC", OracleDbType.Double, data.NIDHEADERPROC, ParameterDirection.Input));
                        cmd.Parameters.Add(new OracleParameter("P_SCERTYPE", OracleDbType.Varchar2, data.SCERTYPE, ParameterDirection.Input));
                        cmd.Parameters.Add(new OracleParameter("P_NBRANCH", OracleDbType.Double, data.NBRANCH, ParameterDirection.Input));
                        cmd.Parameters.Add(new OracleParameter("P_NPRODUCT", OracleDbType.Double, data.NPRODUCT, ParameterDirection.Input));
                        cmd.Parameters.Add(new OracleParameter("P_NPOLICY", OracleDbType.Double, data.NPOLICY, ParameterDirection.Input));
                        cmd.Parameters.Add(new OracleParameter("P_NUSERCODE", OracleDbType.Double, data.NUSERCODE, ParameterDirection.Input));
                        cmd.Parameters.Add(new OracleParameter("P_NFLAG_ANULA", OracleDbType.Double, data.NFLAG_AN_PROC, ParameterDirection.Input));
                        cmd.Parameters.Add(new OracleParameter("P_NMOVEMENT", OracleDbType.Double, data.NMOVEMENT, ParameterDirection.Input));
                        cmd.Parameters.Add(new OracleParameter("P_NTYPE_HIST", OracleDbType.Double, data.NTYPE_HIST, ParameterDirection.Input));

                        // OUTPUT
                        OracleParameter P_NPOLICY_OUT = new OracleParameter("P_NPOLICY_OUT", OracleDbType.Double, response.P_RESULT, ParameterDirection.Output);
                        OracleParameter P_NCODE = new OracleParameter("P_NCODE", OracleDbType.Varchar2, 4000, response.P_NCODE, ParameterDirection.Output);
                        OracleParameter P_SMESSAGE = new OracleParameter("P_SMESSAGE", OracleDbType.Varchar2, 4000, response.P_SMESSAGE, ParameterDirection.Output);

                        cmd.Parameters.Add(P_NPOLICY_OUT);
                        cmd.Parameters.Add(P_NCODE);
                        cmd.Parameters.Add(P_SMESSAGE);

                        cmd.Parameters.Add(new OracleParameter("P_SKEY", OracleDbType.Double, null, ParameterDirection.Input));
                        cmd.Parameters.Add(new OracleParameter("P_NMOVEMENT_PH", OracleDbType.Double, data.NMOVEMENT_PH, ParameterDirection.Input));

                        cn.Open();
                        dr = cmd.ExecuteReaderSafe(CommandBehavior.CloseConnection);

                        response.P_RESULT = P_NPOLICY_OUT.Value.ToString();
                        response.P_NCODE = P_NCODE.Value.ToString();
                        response.P_SMESSAGE = response.P_NCODE == "0" ? "El reverso se realizó correctamente" : P_SMESSAGE.Value.ToString();

                        ELog.CloseConnection(dr);
                    }
                    catch (Exception ex)
                    {
                        response.P_NCODE = "1";
                        response.P_SMESSAGE = ex.Message;
                        LogControl.save("cancelMovement", ex.ToString(), "3");
                    }
                    finally
                    {
                        if (cn.State == ConnectionState.Open) cn.Close();
                    }
                }
            }

            return response;
        }

        public SalidadPolizaEmit transactionSave(PolicyTransactionSaveBM request, List<IFormFile> files)
        {
            var response = new SalidadPolizaEmit();

            if (request.P_NPRODUCTO == "2")
            {
                request.P_SRUTA = String.Format(ELog.obtainConfig("pathPrincipal"), ELog.obtainConfig("pathPoliza") + request.P_NID_COTIZACION + "\\" + ELog.obtainConfig("pathAdjuntos") + "\\" + ELog.obtainConfig("movimiento" + request.P_NTYPE_TRANSAC) + "\\" + DateTime.Now.ToString("yyyyMMddhhmmss") + "\\");
            }
            else
            {
                request.P_SRUTA = ELog.obtainConfig("pathCotizacion") + request.P_NID_COTIZACION + "\\" + ELog.obtainConfig("movimiento") + "\\" + DateTime.Now.ToString("yyyyMMddhhmmss") + "\\";
            }

            try
            {
                var lTransaccion = ELog.obtainConfig("transaccionPoliza").Split(';');
                if (lTransaccion.Contains(request.P_NTYPE_TRANSAC.ToString()))
                {
                    if (request.P_NTYPE_TRANSAC == 3)
                    {
                        var trama = new ValidaTramaBM()
                        {
                            NID_COTIZACION = request.P_NID_COTIZACION,
                            NTYPE_TRANSAC = request.P_NTYPE_TRANSAC.ToString(),
                            NID_PROC = request.P_NID_PROC
                        };
                        new QuotationDA().insertHistTrama(trama);
                    }

                    response = transactionPolicy(request);
                    UpdateQuotationRmvFromPolicyTransaction(request, response);
                }
                LogControl.save("TransactionPolicy", "transactionSave2 " + JsonHelper.Serialize(request), "2");

                var lAnulacion = ELog.obtainConfig("anulacionPoliza").Split(';');
                if (lAnulacion.Contains(request.P_NTYPE_TRANSAC.ToString()))
                {

                    response = AnulMovementPolicy(request);

                    LogControl.save("TransactionPolicy", "AnulMovementPolicy " + JsonHelper.Serialize(request), "2");

                }
                LogControl.save("TransactionPolicy", "guardarArchivos: " + JsonHelper.Serialize(request), "2");

                guardarArchivos(request.P_SRUTA, files);

                LogControl.save("TransactionPolicy", "guardarArchivosResponse: " + JsonHelper.Serialize(request), "2");
            }
            catch (Exception ex)
            {
                LogControl.save("transactionSave", ex.ToString(), "3");
            }

            return response;
        }

        private void UpdateQuotationRmvFromPolicyTransaction(PolicyTransactionSaveBM request, SalidadPolizaEmit response)
        {
            if (!ShouldUpdateQuotationRmvFromPolicyTransaction(request, response))
            {
                return;
            }

            var facturaMesVencido = ResolveRegulaMesVencidoFlag(request);
            var tipoFacturacionVencido = facturaMesVencido == 1 ? ResolveRegulaMesVencidoType(request) : 0;

            if (facturaMesVencido != 1 || (tipoFacturacionVencido != 1 && tipoFacturacionVencido != 2))
            {
                return;
            }

            var rmvResponse = new QuotationDA().SP_PD_UPD_COTIZACION_CAB_RMV(
                request.P_NID_COTIZACION,
                facturaMesVencido,
                tipoFacturacionVencido,
                1
            );

            if (rmvResponse.P_NCODE != 0)
            {
                LogControl.save(
                    "UpdateQuotationRmvFromPolicyTransaction",
                    JsonHelper.Serialize(new
                    {
                        request.P_NID_COTIZACION,
                        request.P_NTYPE_TRANSAC,
                        request.P_STRAN,
                        facturaMesVencido,
                        tipoFacturacionVencido,
                        rmvResponse.P_NCODE,
                        rmvResponse.P_SMESSAGE
                    }),
                    "3");
            }
        }

        private void UpdateQuotationRmvFromPolicyEmission(SavePolicyEmit request, SalidadPolizaEmit response)
        {
            if (!ShouldUpdateQuotationRmvFromPolicyEmission(request, response))
            {
                return;
            }

            var facturaMesVencido = ResolveRegulaMesVencidoFlag(request);
            var tipoFacturacionVencido = facturaMesVencido == 1 ? ResolveRegulaMesVencidoType(request) : 0;

            if (facturaMesVencido != 1 || (tipoFacturacionVencido != 1 && tipoFacturacionVencido != 2))
            {
                return;
            }

            var rmvResponse = new QuotationDA().SP_PD_UPD_COTIZACION_CAB_RMV(
                request.P_NID_COTIZACION,
                facturaMesVencido,
                tipoFacturacionVencido,
                1
            );

            if (rmvResponse.P_NCODE != 0)
            {
                LogControl.save(
                    "UpdateQuotationRmvFromPolicyEmission",
                    JsonHelper.Serialize(new
                    {
                        request.P_NID_COTIZACION,
                        facturaMesVencido,
                        tipoFacturacionVencido,
                        rmvResponse.P_NCODE,
                        rmvResponse.P_SMESSAGE
                    }),
                    "3");
            }
        }

        public void UpdateQuotationRmvFromRenewTransaction(QuotationCabBM request, quotationVM.QuotationResponseVM response)
        {
            if (!ShouldUpdateQuotationRmvFromRenewTransaction(request, response))
            {
                return;
            }

            var facturaMesVencido = NormalizeRegulaMesVencidoFlag(request.P_NFLAG_RMV);
            var tipoFacturacionVencido = facturaMesVencido == 1 ? request.P_NTYPEFACT_VENCIDO : 0;

            var rmvResponse = new QuotationDA().SP_PD_UPD_COTIZACION_CAB_RMV(
                request.NumeroCotizacion.Value,
                facturaMesVencido,
                tipoFacturacionVencido,
                1
            );

            if (rmvResponse.P_NCODE != 0)
            {
                LogControl.save(
                    "UpdateQuotationRmvFromRenewTransaction",
                    JsonHelper.Serialize(new
                    {
                        request.NumeroCotizacion,
                        facturaMesVencido,
                        tipoFacturacionVencido,
                        rmvResponse.P_NCODE,
                        rmvResponse.P_SMESSAGE
                    }),
                    "3");
            }
        }

        public void UpdateQuotationRmvFromRenewTransaction(RequestTransact request, TransactResponse response)
        {
            if (!ShouldUpdateQuotationRmvFromRenewTransaction(request, response))
            {
                return;
            }

            var facturaMesVencidoSource = request.P_NFACTURA_VENCIDO.HasValue
                ? request.P_NFACTURA_VENCIDO.Value
                : request.P_NFLAG_RMV.GetValueOrDefault();
            var facturaMesVencido = NormalizeRegulaMesVencidoFlag(facturaMesVencidoSource);
            var tipoFacturacionVencido = facturaMesVencido == 1 ? ResolveRegulaMesVencidoType(request) : 0;

            var rmvResponse = new QuotationDA().SP_PD_UPD_COTIZACION_CAB_RMV(
                request.P_NID_COTIZACION,
                facturaMesVencido,
                tipoFacturacionVencido,
                1
            );

            if (rmvResponse.P_NCODE != 0)
            {
                LogControl.save(
                    "UpdateQuotationRmvFromRenewTransaction",
                    JsonHelper.Serialize(new
                    {
                        request.P_NID_COTIZACION,
                        request.P_NID_TRAMITE,
                        facturaMesVencido,
                        tipoFacturacionVencido,
                        rmvResponse.P_NCODE,
                        rmvResponse.P_SMESSAGE
                    }),
                    "3");
            }
        }

        private bool ShouldUpdateQuotationRmvFromRenewTransaction(QuotationCabBM request, quotationVM.QuotationResponseVM response)
        {
            var branch = request == null ? string.Empty : request.P_NBRANCH.ToString(CultureInfo.InvariantCulture);
            var transactionCode = request == null ? string.Empty : (request.TrxCode ?? request.P_STRAN ?? string.Empty).Trim();

            return request != null
                && response != null
                && response.P_COD_ERR == 0
                && request.NumeroCotizacion.HasValue
                && request.NumeroCotizacion.Value > 0
                && string.Equals(transactionCode, "RE", StringComparison.OrdinalIgnoreCase);
        }

        private bool ShouldUpdateQuotationRmvFromRenewTransaction(RequestTransact request, TransactResponse response)
        {
            var branch = request == null ? string.Empty : request.P_NBRANCH.ToString(CultureInfo.InvariantCulture);
            var transactionCode = request == null ? string.Empty : (request.P_STRANSAC ?? string.Empty).Trim();

            return request != null
                && response != null
                && response.P_COD_ERR == 0
                && request.P_NID_COTIZACION > 0
                && string.Equals(transactionCode, "RE", StringComparison.OrdinalIgnoreCase);
        }

        private bool ShouldUpdateQuotationRmvFromPolicyTransaction(PolicyTransactionSaveBM request, SalidadPolizaEmit response)
        {
            var branch = request == null ? string.Empty : (request.P_NBRANCH ?? string.Empty).Trim();

            return request != null
                && response != null
                && response.P_COD_ERR == 0
                && request.P_NID_COTIZACION > 0;
        }

        private bool ShouldUpdateQuotationRmvFromPolicyEmission(SavePolicyEmit request, SalidadPolizaEmit response)
        {
            var branch = request == null ? string.Empty : request.P_NBRANCH.ToString(CultureInfo.InvariantCulture);

            return request != null
                && response != null
                && response.P_COD_ERR == 0
                && request.P_NID_COTIZACION > 0;
        }

        private int NormalizeRegulaMesVencidoFlag(int facturacionVencido)
        {
            return facturacionVencido == 1 ? 1 : 0;
        }

        private int NormalizeRegulaMesVencidoFlag(char? facturacionVencido)
        {
            if (!facturacionVencido.HasValue)
            {
                return 0;
            }

            var value = facturacionVencido.Value;
            if (char.IsDigit(value))
            {
                return int.Parse(value.ToString(), CultureInfo.InvariantCulture) == 1 ? 1 : 0;
            }

            return Convert.ToInt32(value) == 1 ? 1 : 0;
        }

        private int ResolveRegulaMesVencidoFlag(PolicyTransactionSaveBM request)
        {
            var directFlag = request.P_NFACTURA_VENCIDO.HasValue
                ? request.P_NFACTURA_VENCIDO.Value
                : request.P_NFLAG_RMV.GetValueOrDefault();

            if (directFlag == 1)
            {
                return 1;
            }

            return NormalizeRegulaMesVencidoFlag(request.P_FACT_MES_VENCIDO);
        }

        private int ResolveRegulaMesVencidoFlag(SavePolicyEmit request)
        {
            var directFlag = request.P_NFACTURA_VENCIDO.HasValue
                ? request.P_NFACTURA_VENCIDO.Value
                : request.P_NFLAG_RMV.GetValueOrDefault();

            if (directFlag == 1)
            {
                return 1;
            }

            return NormalizeRegulaMesVencidoFlag((char?)request.P_FACT_MES_VENCIDO);
        }

        private int ResolveRegulaMesVencidoType(RequestTransact request)
        {
            var directType = request.P_NTYPEFACT_VENCIDO.GetValueOrDefault();
            if (directType == 1 || directType == 2)
            {
                return directType;
            }

            var typeText = request.P_NTIPO_FACTURACION ?? string.Empty;
            int parsedType;
            if (int.TryParse(typeText, NumberStyles.Integer, CultureInfo.InvariantCulture, out parsedType)
                && (parsedType == 1 || parsedType == 2))
            {
                return parsedType;
            }

            var normalizedType = typeText.ToUpperInvariant();
            if (normalizedType.Contains("ACUM"))
            {
                return 1;
            }

            if (normalizedType.Contains("MIX"))
            {
                return 2;
            }

            return request.P_NCOT_MIXTA.GetValueOrDefault() == 1 ? 2 : 0;
        }

        private int ResolveRegulaMesVencidoType(PolicyTransactionSaveBM request)
        {
            var directType = request.P_NTYPEFACT_VENCIDO.HasValue
                ? request.P_NTYPEFACT_VENCIDO.Value
                : request.P_NTYPE_RMV.GetValueOrDefault();

            if (directType == 1 || directType == 2)
            {
                return directType;
            }

            var typeText = request.P_NTIPO_FACTURACION ?? string.Empty;
            int parsedType;
            if (int.TryParse(typeText, NumberStyles.Integer, CultureInfo.InvariantCulture, out parsedType)
                && (parsedType == 1 || parsedType == 2))
            {
                return parsedType;
            }

            var normalizedType = typeText.ToUpperInvariant();
            if (normalizedType.Contains("ACUM"))
            {
                return 1;
            }

            if (normalizedType.Contains("MIX"))
            {
                return 2;
            }

            if (request.P_FACT_ACUMULADA.GetValueOrDefault() == 1)
            {
                return 1;
            }

            return request.P_FACT_MIXTA.GetValueOrDefault() == 2 || request.P_NCOT_MIXTA == 1 ? 2 : 0;
        }

        private int ResolveRegulaMesVencidoType(SavePolicyEmit request)
        {
            var directType = request.P_NTYPEFACT_VENCIDO.HasValue
                ? request.P_NTYPEFACT_VENCIDO.Value
                : request.P_NTYPE_RMV.GetValueOrDefault();

            if (directType == 1 || directType == 2)
            {
                return directType;
            }

            var typeText = request.P_NTIPO_FACTURACION ?? string.Empty;
            int parsedType;
            if (int.TryParse(typeText, NumberStyles.Integer, CultureInfo.InvariantCulture, out parsedType)
                && (parsedType == 1 || parsedType == 2))
            {
                return parsedType;
            }

            var normalizedType = typeText.ToUpperInvariant();
            if (normalizedType.Contains("ACUM"))
            {
                return 1;
            }

            if (normalizedType.Contains("MIX"))
            {
                return 2;
            }

            if (request.P_FACT_ACUMULADA.GetValueOrDefault() == 1)
            {
                return 1;
            }

            return request.P_FACT_MIXTA.GetValueOrDefault() == 2 || request.P_NCOT_MIXTA == 1 ? 2 : 0;
        }

        public Entities.QuotationModel.ViewModel.QuotationResponseVM RenewMod(QuotationCabBM request, List<IFormFile> files = null)
        {
            var response = new Entities.QuotationModel.ViewModel.QuotationResponseVM();
            DbConnection DataConnection = ConnectionGet(enuTypeDataBase.OracleVTime);
            DbTransaction trx = null;
            DataConnection.Open();
            trx = DataConnection.BeginTransaction();

            var FlagList = new List<Entities.QuotationModel.ViewModel.QuotationResponseVM>();

            LogControl.save(request.CodigoProceso, "Validando Request : " + JsonHelper.Serialize(request), "", "PDFRONTEND");

            LogControl.save(request.CodigoProceso, "Validando Lista para Cotizacion Det : " + JsonHelper.Serialize(request.QuotationDet), "", "PDFRONTEND");

            try
            {
                files = files ?? new List<IFormFile>();
                ValFiles.ValidateFileFormatsOrThrow(files);

                string folderPath = files.Count > 0 ? ELog.obtainConfig("pathCotizacion") + request.NumeroCotizacion + "\\" + ELog.obtainConfig("movimiento") + "\\" + DateTime.Now.ToString("yyyyMMddhhmmss") + "\\" : String.Empty;
                request.P_SRUTA = folderPath;
                response.P_COD_ERR = 0;

                // Actualizar cotizacion
                if (request.P_STRAN == "RC")
                {
                    response = QuotationDA.UpdateQuotationCab(request, DataConnection, trx);
                }
                else
                {
                    LogControl.save(request.CodigoProceso, "Validando Request - ApproveQuotation : " + JsonHelper.Serialize(request), "", "PDFRONTEND");
                    response = QuotationDA.ApproveQuotation(request, DataConnection, trx);
                    LogControl.save(request.CodigoProceso, "Validando Response - ApproveQuotation : " + JsonHelper.Serialize(response), "", "PDFRONTEND");
                }

                if (request.QuotationDet != null)
                {
                    if (request.TrxCode == "RE")
                    {
                        var tipoProceso = new QuotationDA().getTipoProceso(Convert.ToInt32(request.NumeroCotizacion), DataConnection, trx); //AVS - TARIFICACION
                        if (tipoProceso == 1)
                        {
                            var grupoxRango = request.QuotationDet.GroupBy(item => item.P_RANGO);
                            foreach (var grupo in grupoxRango)
                            {
                                var tasaPropuesta = grupo.FirstOrDefault(item => item.P_NTASA_PROP != 0)?.P_NTASA_PROP;
                                if (tasaPropuesta.HasValue)
                                {
                                    foreach (var item in grupo)
                                    {
                                        item.P_NTASA_PROP = tasaPropuesta.Value;
                                    }
                                }
                            }
                        }
                    }

                    foreach (var item in request.QuotationDet)
                    {
                        if (response.P_COD_ERR == 0)
                        {
                            item.P_NID_COTIZACION = Convert.ToInt32(request.NumeroCotizacion);

                            // Inserción de cabecera para productos sin tabla de calculos - Revisar covid
                            if (request.P_STRAN == "RC" && request.TrxCode == "EX")
                            {

                                LogControl.save(request.CodigoProceso, "Validando request - UpdateQuotationDetRC : " + JsonHelper.Serialize(request), "", "PDFRONTEND");

                                LogControl.save(request.CodigoProceso, "Validando item - UpdateQuotationDetRC : " + JsonHelper.Serialize(item), "", "PDFRONTEND");

                                response = QuotationDA.UpdateQuotationDetRC(request, item, DataConnection, trx);
                                //Thread.Sleep(10000);

                                LogControl.save(request.CodigoProceso, "Validando Response - UpdateQuotationDetRC : " + JsonHelper.Serialize(response), "", "PDFRONTEND");

                            }
                            else
                            {
                                LogControl.save(request.CodigoProceso, "Validando request - InsertQuotationDet : " + JsonHelper.Serialize(request), "", "PDFRONTEND");

                                LogControl.save(request.CodigoProceso, "Validando item - InsertQuotationDet : " + JsonHelper.Serialize(item), "", "PDFRONTEND");

                                response = QuotationDA.InsertQuotationDet(request, item, DataConnection, trx);

                                LogControl.save(request.CodigoProceso, "Validando response - InsertQuotationDet : " + JsonHelper.Serialize(response), "", "PDFRONTEND");

                                FlagList.Add(response);
                            }
                        }
                    }
                }

                if (response.P_COD_ERR == 0 && request.TrxCode != "EX")
                {
                    response = QuotationDA.UpdateQuotationDetPremium(request, request.NumeroCotizacion, DataConnection, trx);
                }

                if (request.TrxCode != "EX")
                {
                    if (response.P_COD_ERR == 0)
                    {
                        if (request.P_STRAN == "RC")
                        {
                            if (request.NumeroCotizacion != null && request.NumeroCotizacion.Value != 0)
                            {
                                response = QuotationDA.UpdateDetalleModFinal(request, DataConnection, trx);
                                //response.P_NID_COTIZACION = NID_COTIZACION.ToString();
                            }
                        }

                        if (request.QuotationCom != null)
                        {
                            var num = 0;
                            foreach (var item in request.QuotationCom)
                            {
                                if (response.P_COD_ERR == 0)
                                {
                                    item.P_NID_COTIZACION = Convert.ToInt32(request.NumeroCotizacion);
                                    item.P_NPRINCIPAL = num;

                                    LogControl.save(request.CodigoProceso, "Validando request - InsertQuotationCom : " + JsonHelper.Serialize(request), "", "PDFRONTEND");

                                    LogControl.save(request.CodigoProceso, "Validando item - InsertQuotationCom : " + JsonHelper.Serialize(item), "", "PDFRONTEND");

                                    response = QuotationDA.InsertQuotationCom(request, item, DataConnection, trx);

                                    LogControl.save(request.CodigoProceso, "Validando response - InsertQuotationCom : " + JsonHelper.Serialize(response), "", "PDFRONTEND");

                                    LogControl.save("RenewMod - InsertQuotationCom", JsonHelper.Serialize(response), "2");

                                }
                                num++;
                            }
                        }
                    }
                }

                // Revisar covid no entra
                if (response.P_COD_ERR == 0)
                {
                    response = QuotationDA.UpdateCodQuotation(request.NumeroCotizacion.Value, request.CodigoProceso, DataConnection, trx);

                    try
                    {
                        var trama = new ValidaTramaBM()
                        {
                            NID_COTIZACION = request.NumeroCotizacion.Value,
                            NTYPE_TRANSAC = ELog.obtainConfig("trx" + request.TrxCode.ToUpper()), // request.TrxCode == "IN" ? "2" : request.TrxCode == "EX" ? "3" : "4",
                            NID_PROC = request.CodigoProceso
                        };


                        LogControl.save(request.CodigoProceso, "Validando trama - insertHistTrama : " + JsonHelper.Serialize(trama), "", "PDFRONTEND");

                        response = new QuotationDA().insertHistTrama(trama, DataConnection, trx);

                        LogControl.save(request.CodigoProceso, "Validando response - insertHistTrama : " + JsonHelper.Serialize(response), "", "PDFRONTEND");

                        LogControl.save("RenewMod - insertHistTrama", JsonHelper.Serialize(response), "2");
                    }
                    catch (Exception ex)
                    {
                        response.P_COD_ERR = 1;
                        response.P_MESSAGE = ex.ToString();

                        LogControl.save(request.CodigoProceso, "Validando responseException - insertHistTrama : " + JsonHelper.Serialize(response), "", "PDFRONTEND");

                        LogControl.save("RenewMod - insertHistTrama", ex.ToString(), "3");
                    }
                }

                if (response.P_COD_ERR == 0)
                {
                    int _cambioPlan = 0;

                    if (request.PlanSeleccionado != null)
                    {
                        if (request.PlanSeleccionado.ToUpper() != request.PlanPropuesto.ToUpper())
                        {
                            _cambioPlan = 1;
                        }
                    }


                    if (request.TrxCode != "EN")
                    {
                        // Validar Retroactividad
                        response = QuotationDA.ValRetroCotizacion(request, request.NumeroCotizacion.Value, DataConnection, trx);


                        LogControl.save(request.CodigoProceso, "Validando request - ValCotizacion : " + JsonHelper.Serialize(request), "", "PDFRONTEND");

                        LogControl.save(request.CodigoProceso, "Validando _cambioPlan - ValCotizacion : " + _cambioPlan.ToString(), "", "PDFRONTEND");

                        response = QuotationDA.ValCotizacion(request.NumeroCotizacion.Value, request.P_NUSERCODE, 0, _cambioPlan, DataConnection, trx);

                        LogControl.save(request.CodigoProceso, "Validando response - ValCotizacion : " + JsonHelper.Serialize(response), "", "PDFRONTEND");

                        LogControl.save("RenewMod - ValCotizacion", JsonHelper.Serialize(response), "2");


                    }
                    else
                    {
                        request.TipoEndoso = 3;
                        response = AjusteEndoso(request, DataConnection, trx);
                        response = response.P_COD_ERR == 0 ? EndosoClose(request, DataConnection, trx) : response;
                    }
                }

                if (files.Count > 0 && response.P_COD_ERR == 0)
                {
                    if (!Directory.Exists(String.Format(ELog.obtainConfig("pathPrincipal"), folderPath)))
                    {
                        Directory.CreateDirectory(String.Format(ELog.obtainConfig("pathPrincipal"), folderPath));
                    }

                    foreach (var file in files)
                    {
                        string filePath = String.Format(ELog.obtainConfig("pathPrincipal"), folderPath) + file.FileName;
                        using (var stream = new FileStream(filePath, FileMode.Create))
                        {
                            file.CopyTo(stream);
                        }
                    }
                }

                new QuotationDA().UdpRangosVL(Convert.ToInt32(request.NumeroCotizacion), DataConnection, trx);

            }
            catch (FileValidationException ex)
            {
                response = new quotationVM.QuotationResponseVM();
                response.P_COD_ERR = 1;
                response.P_MESSAGE = ex.Message.ToString();

                LogControl.save(request.CodigoProceso, "Validando responseException - RenewMod : " + JsonHelper.Serialize(response), "", "PDFRONTEND");

                LogControl.save("RenewMod", ex.ToString(), "3");
            }
            catch (Exception ex)
            {
                response = new quotationVM.QuotationResponseVM();
                response.P_COD_ERR = 1;
                response.P_MESSAGE = ex.ToString();

                LogControl.save(request.CodigoProceso, "Validando responseException - RenewMod : " + JsonHelper.Serialize(response), "", "PDFRONTEND");

                LogControl.save("RenewMod", ex.ToString(), "3");
            }
            finally
            {
                if (response.P_COD_ERR == 0)
                {
                    trx.Commit();
                }
                else
                {
                    if (trx.Connection != null) trx.Rollback();

                    LogControl.save(request.CodigoProceso, "Validando RenewMod - Rollback : " + request.NumeroCotizacion.ToString(), "", "PDFRONTEND");

                    LogControl.save("RenewMod - Rollback", request.NumeroCotizacion.ToString(), "3");
                }

                if (trx.Connection != null) trx.Dispose();
                ELog.CloseConnection(DataConnection);
            }

            LogControl.save(request.CodigoProceso, "Validando RenewMod - response Final : " + JsonHelper.Serialize(response), "", "PDFRONTEND");

            return response;
        }

        public SalidadPolizaEmit transactionPolicy(PolicyTransactionSaveBM data)
        {
            List<OracleParameter> parameter = new List<OracleParameter>();
            SalidadPolizaEmit resultPackage = new SalidadPolizaEmit();
            string storedProcedureName = ProcedureName.pkg_Poliza + ".INS_JOB_SCTR";
            OracleDataReader odr = null;

            try
            {
                //INPUT
                parameter.Add(new OracleParameter("P_NID_COTIZACION", OracleDbType.Int32, data.P_NID_COTIZACION, ParameterDirection.Input));
                //parameter.Add(new OracleParameter("P_DEFFECDATE", OracleDbType.Date, Convert.ToDateTime(data.P_DEFFECDATE), ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_DEFFECDATE", OracleDbType.Date, data.P_NTYPE_TRANSAC == 7 ? Convert.ToDateTime(data.P_DSTARTDATE_POL) : Convert.ToDateTime(data.P_DEFFECDATE), ParameterDirection.Input)); ;  // RI - LNSR
                parameter.Add(new OracleParameter("P_DEXPIRDAT", OracleDbType.Date, Convert.ToDateTime(data.P_DEXPIRDAT), ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NUSERCODE", OracleDbType.Int32, data.P_NUSERCODE, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NTYPE_TRANSAC", OracleDbType.Int32, data.P_STRAN.Trim() == "DE" || data.P_STRAN.Trim() == "Declaración" ? 11 : data.P_NTYPE_TRANSAC, ParameterDirection.Input)); // "Declaración" para recotizacion
                parameter.Add(new OracleParameter("P_NID_PROC", OracleDbType.Varchar2, data.P_NID_PROC, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_FACT_MES_VENCIDO", OracleDbType.Int32, data.P_FACT_MES_VENCIDO, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_SFLAG_FAC_ANT", OracleDbType.Char, data.P_SFLAG_FAC_ANT, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_SCOLTIMRE", OracleDbType.Char, data.P_SCOLTIMRE, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NPAYFREQ", OracleDbType.Int32, data.P_NPAYFREQ, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NMOV_ANUL", OracleDbType.Int32, data.P_NMOV_ANUL, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NNULLCODE", OracleDbType.Int32, data.P_NNULLCODE, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_SCOMMENT", OracleDbType.Varchar2, data.P_SCOMMENT, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_SRUTA", OracleDbType.Varchar2, data.P_SRUTA, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NIDPAYMENT", OracleDbType.Int32, data.P_NIDPAYMENT == null ? 0 : data.P_NIDPAYMENT, ParameterDirection.Input));

                //OUTPUT
                OracleParameter P_MESSAGE = new OracleParameter("P_MESSAGE", OracleDbType.Varchar2, 9000, resultPackage.P_MESSAGE, ParameterDirection.Output);
                OracleParameter P_COD_ERR = new OracleParameter("P_COD_ERR", OracleDbType.Int32, resultPackage.P_COD_ERR, ParameterDirection.Output);
                OracleParameter P_NCONSTANCIA = new OracleParameter("P_NCONSTANCIA", OracleDbType.Int32, resultPackage.P_NCONSTANCIA, ParameterDirection.Output);

                parameter.Add(P_MESSAGE);
                parameter.Add(P_COD_ERR);
                parameter.Add(P_NCONSTANCIA);

                parameter.Add(new OracleParameter("P_DSTARTDATE_POL", OracleDbType.Date, data.P_DSTARTDATE_POL, ParameterDirection.Input));         //Add R.P.
                parameter.Add(new OracleParameter("P_DEXPIRDAT_POL", OracleDbType.Date, data.P_DEXPIRDAT_POL, ParameterDirection.Input));           //Add R.P.
                parameter.Add(new OracleParameter("P_NAMO_AFEC", OracleDbType.Decimal, data.P_NAMO_AFEC, ParameterDirection.Input));                  //RI
                parameter.Add(new OracleParameter("P_NIVA", OracleDbType.Decimal, data.P_NIVA, ParameterDirection.Input));                            //RI
                parameter.Add(new OracleParameter("P_NAMOUNT", OracleDbType.Decimal, data.P_NAMOUNT, ParameterDirection.Input));                      //RI
                parameter.Add(new OracleParameter("P_NDE", OracleDbType.Decimal, data.P_NDE, ParameterDirection.Input));                              //RI
                parameter.Add(new OracleParameter("P_NMOV_ANUL_PH", OracleDbType.Double, data.P_NMOVEMENT_PH, ParameterDirection.Input));             //RI - Reverso
                parameter.Add(new OracleParameter("P_NCOT_MIXTA", OracleDbType.Int32, data.P_NCOT_MIXTA, ParameterDirection.Input)); // poliza mixta sctr
                parameter.Add(new OracleParameter("P_NCOT_NC", OracleDbType.Int32, data.P_NCOT_NC, ParameterDirection.Input)); //pry nc AVS 17/03/2023
                parameter.Add(new OracleParameter("P_FLAG_JOB_SCTR", OracleDbType.Int32, 0, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_SCOMMENT_FACT", OracleDbType.Varchar2, data.P_SCOMMENT_FACT, ParameterDirection.Input)); //AVS - PRY FACTURACION 23/08/2023
                parameter.Add(new OracleParameter("P_NIDCLIENTLOCATION", OracleDbType.Int32, data.P_NIDCLIENTLOCATION, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_FACT_ACUMULADA", OracleDbType.Int32, data.P_FACT_ACUMULADA, ParameterDirection.Input)); //SCTR-1325
                parameter.Add(new OracleParameter("P_FACT_MIXTA", OracleDbType.Int32, data.P_FACT_MIXTA, ParameterDirection.Input)); //SCTR-1325
                parameter.Add(new OracleParameter("P_TIPO_DEVOL", OracleDbType.Int32, data.P_TIPO_DEVOL, ParameterDirection.Input)); //SCTR-1386

                odr = (OracleDataReader)this.ExecuteByStoredProcedureVT(storedProcedureName, parameter);

                resultPackage.P_MESSAGE = P_MESSAGE.Value.ToString();
                resultPackage.P_COD_ERR = Convert.ToInt32(P_COD_ERR.Value.ToString());
                resultPackage.P_NCONSTANCIA = P_NCONSTANCIA.Value.ToString() != "null" ? Convert.ToInt32(P_NCONSTANCIA.Value.ToString()) : 0;
                //ELog.CloseConnection(odr);
            }
            catch (Exception ex)
            {
                resultPackage.P_COD_ERR = 1;
                resultPackage.P_MESSAGE = ex.ToString();
                LogControl.save("transactionPolicy", ex.ToString(), "3");
            }
            finally
            {
                ELog.CloseConnection(odr);
            }

            return resultPackage;
        }

        public SalidadPolizaEmit AnulMovementPolicy(PolicyTransactionSaveBM data)
        {
            List<OracleParameter> parameter = new List<OracleParameter>();
            SalidadPolizaEmit resultPackage = new SalidadPolizaEmit();
            string storedProcedureName = ProcedureName.pkg_Poliza + ".INS_JOB_SCTR";
            OracleDataReader odr = null;

            try
            {
                //INPUT
                parameter.Add(new OracleParameter("P_NID_COTIZACION", OracleDbType.Int32, data.P_NID_COTIZACION, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_DEFFECDATE", OracleDbType.Date, (data.P_DEFFECDATE == null && (data.P_NBRANCH == null || data.P_NBRANCH != ELog.obtainConfig("vidaLeyBranch"))) ? DateTime.Now.ToShortDateString() : data.P_DEFFECDATE, ParameterDirection.Input));  // RI - LNSR
                parameter.Add(new OracleParameter("P_DEXPIRDAT", OracleDbType.Date, (data.P_DEXPIRDAT == null && (data.P_NBRANCH == null || data.P_NBRANCH != ELog.obtainConfig("vidaLeyBranch"))) ? null : data.P_DEXPIRDAT, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NUSERCODE", OracleDbType.Int32, data.P_NUSERCODE, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NTYPE_TRANSAC", OracleDbType.Int32, data.P_NTYPE_TRANSAC, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NID_PROC", OracleDbType.Varchar2, null, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_FACT_MES_VENCIDO", OracleDbType.Int32, 0, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_SFLAG_FAC_ANT", OracleDbType.Char, "", ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_SCOLTIMRE", OracleDbType.Char, "", ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NPAYFREQ", OracleDbType.Int32, 0, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NMOV_ANUL", OracleDbType.Int32, data.P_NMOV_ANUL, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NNULLCODE", OracleDbType.Int32, data.P_NBRANCH == "77" ? data.P_NNULLCODE : 1, ParameterDirection.Input)); // AGF 26122023 SAPSA
                parameter.Add(new OracleParameter("P_SCOMMENT", OracleDbType.Varchar2, data.P_SCOMMENT, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_SRUTA", OracleDbType.Varchar2, "", ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NIDPAYMENT", OracleDbType.Int32, data.P_NIDPAYMENT == null ? 0 : data.P_NIDPAYMENT, ParameterDirection.Input));

                //OUTPUT
                OracleParameter P_MESSAGE = new OracleParameter("P_MESSAGE", OracleDbType.Varchar2, resultPackage.P_MESSAGE, ParameterDirection.Output);
                OracleParameter P_COD_ERR = new OracleParameter("P_COD_ERR", OracleDbType.Int32, resultPackage.P_COD_ERR, ParameterDirection.Output);
                OracleParameter P_NCONSTANCIA = new OracleParameter("P_NCONSTANCIA", OracleDbType.Int32, resultPackage.P_NCONSTANCIA, ParameterDirection.Output);

                P_MESSAGE.Size = 4000;
                parameter.Add(P_MESSAGE);
                parameter.Add(P_COD_ERR);
                parameter.Add(P_NCONSTANCIA);

                parameter.Add(new OracleParameter("P_DSTARTDATE_POL", OracleDbType.Date, data.P_DSTARTDATE_POL, ParameterDirection.Input));         // RI - LNSR
                parameter.Add(new OracleParameter("P_DEXPIRDAT_POL", OracleDbType.Date, data.P_DEXPIRDAT_POL, ParameterDirection.Input));           // RI - LNSR
                parameter.Add(new OracleParameter("P_NAMO_AFEC", OracleDbType.Decimal, data.P_NAMO_AFEC, ParameterDirection.Input));                  //RI
                parameter.Add(new OracleParameter("P_NIVA", OracleDbType.Decimal, data.P_NIVA, ParameterDirection.Input));                            //RI
                parameter.Add(new OracleParameter("P_NAMOUNT", OracleDbType.Decimal, data.P_NAMOUNT, ParameterDirection.Input));                      //RI
                parameter.Add(new OracleParameter("P_NDE", OracleDbType.Decimal, data.P_NDE, ParameterDirection.Input));                              //RI
                parameter.Add(new OracleParameter("P_NMOV_ANUL_PH", OracleDbType.Double, data.P_NMOVEMENT_PH, ParameterDirection.Input));             //RI - Reverso
                parameter.Add(new OracleParameter("P_NCOT_MIXTA", OracleDbType.Int32, data.P_NCOT_MIXTA, ParameterDirection.Input)); // poliza mixta sctr
                parameter.Add(new OracleParameter("P_NCOT_NC", OracleDbType.Int32, data.P_NCOT_NC, ParameterDirection.Input));  //pry nc AVS 17/03/2023
                parameter.Add(new OracleParameter("P_FLAG_JOB_SCTR", OracleDbType.Int32, 0, ParameterDirection.Input)); // JDD Fix
                parameter.Add(new OracleParameter("P_SCOMMENT_FACT", OracleDbType.Varchar2, data.P_SCOMMENT_FACT, ParameterDirection.Input)); //AVS - PRY FACTURACION 23/08/2023
                parameter.Add(new OracleParameter("P_NIDCLIENTLOCATION", OracleDbType.Int32, data.P_NIDCLIENTLOCATION, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_FACT_ACUMULADA", OracleDbType.Int32, data.P_FACT_ACUMULADA, ParameterDirection.Input)); //SCTR-1325
                parameter.Add(new OracleParameter("P_FACT_MIXTA", OracleDbType.Int32, data.P_FACT_MIXTA, ParameterDirection.Input)); //SCTR-1325
                parameter.Add(new OracleParameter("P_TIPO_DEVOL", OracleDbType.Int32, data.P_TIPO_DEVOL, ParameterDirection.Input)); //SCTR-1386
                odr = (OracleDataReader)this.ExecuteByStoredProcedureVT(storedProcedureName, parameter);

                resultPackage.P_MESSAGE = P_MESSAGE.Value.ToString();
                resultPackage.P_COD_ERR = Convert.ToInt32(P_COD_ERR.Value.ToString());
                resultPackage.P_NCONSTANCIA = Convert.ToInt32(P_NCONSTANCIA.Value.ToString());
                //ELog.CloseConnection(odr);
            }
            catch (Exception ex)
            {
                resultPackage.P_COD_ERR = 1;
                resultPackage.P_MESSAGE = ex.ToString();
                LogControl.save("AnulMovementPolicy", ex.ToString(), "3");
            }
            finally
            {
                ELog.CloseConnection(odr);
            }

            return resultPackage;
        }

        public List<PolicyTransactionAllVM> GetPolicyTransactionAllList(PolicyTransactionAllSearchBM data)
        {
            Entities.PolicyModel.ViewModel.GenericPackageVM package = new Entities.PolicyModel.ViewModel.GenericPackageVM();
            List<OracleParameter> parameter = new List<OracleParameter>();
            List<PolicyTransactionAllVM> list = new List<PolicyTransactionAllVM>();
            string storedProcedureName = ProcedureName.pkg_ReportesPD + ".REA_POL_TRANSACCION";
            OracleDataReader odr = null;

            try
            {
                parameter.Add(new OracleParameter("P_NTYPE_HIST", OracleDbType.Double, data.NTYPE_HIST, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NBRANCH", OracleDbType.Double, data.NBRANCH, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NPRODUCT", OracleDbType.Double, data.NPRODUCT, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NPOLICY", OracleDbType.Double, data.NPOLICY, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NTYPE_DOC", OracleDbType.Double, data.NTYPE_DOC, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_SIDDOC", OracleDbType.Varchar2, data.SIDDOC, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_SFIRSTNAME", OracleDbType.Varchar2, data.SFIRSTNAME, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_SLASTNAME", OracleDbType.Varchar2, data.SLASTNAME, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_SLASTNAME2", OracleDbType.Varchar2, data.SLASTNAME2, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_SLEGALNAME", OracleDbType.Varchar2, data.SLEGALNAME, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_DINI", OracleDbType.Varchar2, data.DINI, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_DFIN", OracleDbType.Varchar2, data.DFIN, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NUSERCODE", OracleDbType.Int32, data.NUSERCODE, ParameterDirection.Input));

                OracleParameter C_TABLE = new OracleParameter("C_TABLE", OracleDbType.RefCursor, ParameterDirection.Output);

                parameter.Add(C_TABLE);

                parameter.Add(new OracleParameter("P_NTYPE_DOC_BR", OracleDbType.Double, data.NTYPE_DOC_BR, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_SIDDOC_BR", OracleDbType.Varchar2, data.SIDDOC_BR, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_SFIRSTNAME_BR", OracleDbType.Varchar2, data.SFIRSTNAME_BR, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_SLASTNAME_BR", OracleDbType.Varchar2, data.SLASTNAME_BR, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_SLASTNAME2_BR", OracleDbType.Varchar2, data.SLASTNAME2_BR, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_SLEGALNAME_BR", OracleDbType.Varchar2, data.SLEGALNAME_BR, ParameterDirection.Input));

                odr = (OracleDataReader)this.ExecuteByStoredProcedureVT(storedProcedureName, parameter);
                while (odr.Read())
                {
                    try
                    {
                        PolicyTransactionAllVM item = new PolicyTransactionAllVM();
                        item.SRAMO = odr["SRAMO"] == DBNull.Value ? "" : odr["SRAMO"].ToString();
                        item.SPRODUCTO = odr["SPRODUCTO"] == DBNull.Value ? "" : odr["SPRODUCTO"].ToString();
                        item.NPOLIZA = odr["NPOLIZA"] == DBNull.Value ? 0 : double.Parse(odr["NPOLIZA"].ToString());
                        item.SCOTIZACION = odr["SCOTIZACION"] == DBNull.Value ? "" : odr["SCOTIZACION"].ToString();
                        item.SCONTRATANTE = odr["SCONTRATANTE"] == DBNull.Value ? "" : odr["SCONTRATANTE"].ToString();
                        item.NFLAG_TRAMA = Convert.ToInt32(odr["FLAG_TRAMA"] == DBNull.Value ? null : odr["FLAG_TRAMA"].ToString());
                        item.SBROKER = odr["SBROKER"] == DBNull.Value ? "" : odr["SBROKER"].ToString();
                        item.NTIP_RENOV = Convert.ToInt32(odr["NTIP_RENOV"] == DBNull.Value ? null : odr["NTIP_RENOV"].ToString());
                        item.NPAYFREQ = Convert.ToInt32(odr["NPAYFREQ"] == DBNull.Value ? null : odr["NPAYFREQ"].ToString());
                        item.DFECHA_EMISION = odr["DFECHA_EMISION"] == DBNull.Value ? "" : String.Format("{0:dd/MM/yyyy}", odr["DFECHA_EMISION"]);
                        item.DINICIO_VIGENCIA = odr["DINICIO_VIGENCIA"] == DBNull.Value ? "" : String.Format("{0:dd/MM/yyyy}", odr["DINICIO_VIGENCIA"]);
                        item.DFIN_VIGENCIA = odr["DFIN_VIGENCIA"] == DBNull.Value ? "" : String.Format("{0:dd/MM/yyyy}", odr["DFIN_VIGENCIA"]);
                        item.DINICIO_VIGENCIA_ASEG = odr["DINICIO_VIGENCIA_ASEG"] == DBNull.Value ? "" : String.Format("{0:dd/MM/yyyy}", odr["DINICIO_VIGENCIA_ASEG"]);
                        item.DFIN_VIGENCIA_ASEG = odr["DFIN_VIGENCIA_ASEG"] == DBNull.Value ? "" : String.Format("{0:dd/MM/yyyy}", odr["DFIN_VIGENCIA_ASEG"]);
                        item.NBRANCH = odr["NBRANCH"] == DBNull.Value ? 0 : double.Parse(odr["NBRANCH"].ToString());
                        item.NPRODUCT = odr["NPRODUCT"] == DBNull.Value ? 0 : double.Parse(odr["NPRODUCT"].ToString());
                        item.NID_COTIZACION = odr["NRO_COTIZACION"] == DBNull.Value ? 0 : int.Parse(odr["NRO_COTIZACION"].ToString());
                        item.SDES_TYPE_PRODUCT = odr["SDES_TYPE_PRODUCT"] == DBNull.Value ? "" : odr["SDES_TYPE_PRODUCT"].ToString();
                        item.NCLIENT_SEG = odr["NCLIENT_SEG"] == DBNull.Value ? 0 : Convert.ToInt32(odr["NCLIENT_SEG"]);
                        item.SCLIENT_SEG = odr["SCLIENT_SEG"] == DBNull.Value ? string.Empty : odr["SCLIENT_SEG"].ToString();
                        item.SDESCRIPT_SEG = odr["SDESCRIPT_SEG"] == DBNull.Value ? string.Empty : odr["SDESCRIPT_SEG"].ToString();
                        item.NFLAG_EXTERNO = odr["NFLAG_EXTERNO"] == DBNull.Value ? 0 : Convert.ToInt32(odr["NFLAG_EXTERNO"]);

                        list.Add(item);
                    }
                    catch (Exception)
                    {
                        throw;
                    }
                }
            }
            catch (Exception ex)
            {
                LogControl.save("GetPolicyTransactionAllList", ex.ToString(), "3");
            }
            finally
            {
                ELog.CloseConnection(odr);
            }

            return list;
        }

        public List<PolicyMovAllVM> GetPolicyMovementsTransAllList(PolicyTransactionAllSearchBM data)
        {
            GenericTransVM package = new GenericTransVM();
            package.C_TABLE = new List<PolicyMovVM>();
            List<OracleParameter> parameter = new List<OracleParameter>();
            List<PolicyMovAllVM> lista = new List<PolicyMovAllVM>();
            var rutaGen = string.Empty;
            string storedProcedureName = ProcedureName.pkg_ReportesPD + ".REA_POL_MOV";
            OracleDataReader odr = null;

            try
            {
                // INPUT
                parameter.Add(new OracleParameter("P_NBRANCH", OracleDbType.Double, data.NBRANCH, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NPRODUCT", OracleDbType.Double, data.NPRODUCT, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NPOLICY", OracleDbType.Double, data.NPOLICY, ParameterDirection.Input));

                // OUTPUT
                OracleParameter C_TABLE = new OracleParameter("C_TABLE", OracleDbType.RefCursor, package.C_TABLE, ParameterDirection.Output);

                parameter.Add(C_TABLE);

                int i = 0;

                odr = (OracleDataReader)this.ExecuteByStoredProcedureVT(storedProcedureName, parameter);
                while (odr.Read())
                {
                    PolicyMovAllVM item = new PolicyMovAllVM();
                    item.SCERTYPE = odr["SCERTYPE"] == DBNull.Value ? "" : odr["SCERTYPE"].ToString();
                    item.NBRANCH = odr["NBRANCH"] == DBNull.Value ? 0 : double.Parse(odr["NBRANCH"].ToString());
                    item.NPRODUCT = odr["NPRODUCT"] == DBNull.Value ? 0 : double.Parse(odr["NPRODUCT"].ToString());
                    item.NPOLICY = odr["NPOLICY"] == DBNull.Value ? 0 : double.Parse(odr["NPOLICY"].ToString());
                    item.NTYPE_HIST = odr["NTYPE_HIST"] == DBNull.Value ? 0 : double.Parse(odr["NTYPE_HIST"].ToString());
                    item.NTRANSAC = odr["NTRANSAC"] == DBNull.Value ? "" : odr["NTRANSAC"].ToString();
                    item.DES_NTYPE_HIST = odr["DES_NTYPE_HIST"] == DBNull.Value ? "" : odr["DES_NTYPE_HIST"].ToString();
                    item.DES_NTYPE_HIST_PDF = odr["DES_NTYPE_HIST_PDF"] == DBNull.Value ? "" : odr["DES_NTYPE_HIST_PDF"].ToString();
                    item.NUM_MOVIMIENTO = odr["NUM_MOVIMIENTO"] == DBNull.Value ? 0 : double.Parse(odr["NUM_MOVIMIENTO"].ToString());
                    item.DINI_VIGENCIA = odr["DINI_VIGENCIA"] == DBNull.Value ? null : DateTime.Parse(odr["DINI_VIGENCIA"].ToString()).ToShortDateString();
                    var DINI_VIGENCIA_RUTA = odr["NBRANCH"].ToString() == ELog.obtainConfig("vidaLeyBranch") ? DateTime.Parse(odr["DINI_VIGENCIA"].ToString()).ToString("d/MM/yyyy") : DateTime.Parse(odr["DINI_VIGENCIA"].ToString()).ToString("dd/MM/yyyy");
                    item.DFIN_VIGENCIA = odr["DFIN_VIGENCIA"] == DBNull.Value ? null : DateTime.Parse(odr["DFIN_VIGENCIA"].ToString()).ToShortDateString();
                    item.DFECHA_MOVIMIENTO = odr["DFECHA_MOVIMIENTO"] == DBNull.Value ? null : DateTime.Parse(odr["DFECHA_MOVIMIENTO"].ToString()).ToShortDateString();
                    item.SOBSERVACIONES = odr["SOBSERVACIONES"] == DBNull.Value ? "" : odr["SOBSERVACIONES"].ToString();
                    item.FLAG_OBSERVACIONES = 0; //AP
                    item.SUSUARIO = odr["SUSUARIO"] == DBNull.Value ? "" : odr["SUSUARIO"].ToString();
                    item.NIDHEADERPROC = odr["NIDHEADERPROC"] == DBNull.Value ? 0 : double.Parse(odr["NIDHEADERPROC"].ToString());

                    if (item.NTYPE_HIST == (double)PrintEnum.MovementType.EMISION_POLIZA)
                    {
                        rutaGen = ELog.obtainConfig("InitialRelativePath" + odr["NBRANCH"].ToString()) + data.NPOLICY + "\\" + item.NIDHEADERPROC + "\\" + PrintGenerateUtil.RemoveDiacritics(item.DES_NTYPE_HIST_PDF) + "\\";
                    }
                    else if (item.NTYPE_HIST == (double)PrintEnum.MovementType.EMISION_CERTIFICADO && item.NTRANSAC == "E")
                        //rutaGen = ELog.obtainConfig("pathImpresion" + odr["NBRANCH"].ToString()) + data.NPOLICY + "\\" + item.NIDHEADERPROC + "\\" + PrintGenerateUtil.RemoveDiacritics(item.DES_NTYPE_HIST_PDF) + "\\";
                        rutaGen = ELog.obtainConfig("InitialRelativePath" + odr["NBRANCH"].ToString()) + data.NPOLICY + "\\" + item.NIDHEADERPROC + "\\" + PrintGenerateUtil.RemoveDiacritics(item.DES_NTYPE_HIST_PDF) + "\\";
                    else if (item.NTYPE_HIST == (double)PrintEnum.MovementType.RENOVACION)
                        //rutaGen = ELog.obtainConfig("pathImpresion" + odr["NBRANCH"].ToString()) + data.NPOLICY + "\\" + item.NIDHEADERPROC + "\\" + PrintGenerateUtil.RemoveDiacritics(item.DES_NTYPE_HIST_PDF) + "\\" + DINI_VIGENCIA_RUTA.Replace("/", "") + "\\";
                        rutaGen = ELog.obtainConfig("InitialRelativePath" + odr["NBRANCH"].ToString()) + data.NPOLICY + "\\" + item.NIDHEADERPROC + "\\" + PrintGenerateUtil.RemoveDiacritics(item.DES_NTYPE_HIST_PDF) + "\\" + DINI_VIGENCIA_RUTA.Replace("/", "") + "\\";
                    else if (item.NTYPE_HIST == (double)PrintEnum.MovementType.DECLARACION)
                        //rutaGen = ELog.obtainConfig("pathImpresion" + odr["NBRANCH"].ToString()) + data.NPOLICY + "\\" + item.NIDHEADERPROC + "\\" + PrintGenerateUtil.RemoveDiacritics(item.DES_NTYPE_HIST_PDF) + "\\" + DINI_VIGENCIA_RUTA.Replace("/", "") + "\\";
                        rutaGen = ELog.obtainConfig("InitialRelativePath" + odr["NBRANCH"].ToString()) + data.NPOLICY + "\\" + item.NIDHEADERPROC + "\\" + PrintGenerateUtil.RemoveDiacritics(item.DES_NTYPE_HIST_PDF) + "\\" + DINI_VIGENCIA_RUTA.Replace("/", "") + "\\";
                    else if (item.NTYPE_HIST == (double)PrintEnum.MovementType.INCLUSION_G && item.NTRANSAC == "I")
                        //rutaGen = ELog.obtainConfig("pathImpresion" + odr["NBRANCH"].ToString()) + data.NPOLICY + "\\" + item.NIDHEADERPROC + "\\" + PrintGenerateUtil.RemoveDiacritics(item.DES_NTYPE_HIST_PDF) + "\\" + DINI_VIGENCIA_RUTA.Replace("/", "") + "\\";
                        rutaGen = ELog.obtainConfig("InitialRelativePath" + odr["NBRANCH"].ToString()) + data.NPOLICY + "\\" + item.NIDHEADERPROC + "\\" + PrintGenerateUtil.RemoveDiacritics(item.DES_NTYPE_HIST_PDF) + "\\" + DINI_VIGENCIA_RUTA.Replace("/", "") + "\\";
                    else if (item.NTYPE_HIST == (double)PrintEnum.MovementType.EXCLUSION)
                        //rutaGen = ELog.obtainConfig("pathImpresion" + odr["NBRANCH"].ToString()) + data.NPOLICY + "\\" + item.NIDHEADERPROC + "\\" + PrintGenerateUtil.RemoveDiacritics(item.DES_NTYPE_HIST_PDF) + "\\" + DINI_VIGENCIA_RUTA.Replace("/", "") + "\\";
                        rutaGen = ELog.obtainConfig("InitialRelativePath" + odr["NBRANCH"].ToString()) + data.NPOLICY + "\\" + item.NIDHEADERPROC + "\\" + PrintGenerateUtil.RemoveDiacritics(item.DES_NTYPE_HIST_PDF) + "\\" + DINI_VIGENCIA_RUTA.Replace("/", "") + "\\";
                    else if (item.NTYPE_HIST == (double)PrintEnum.MovementType.ENDOSO)
                        //rutaGen = ELog.obtainConfig("pathImpresion" + odr["NBRANCH"].ToString()) + data.NPOLICY + "\\" + item.NIDHEADERPROC + "\\" + PrintGenerateUtil.RemoveDiacritics(item.DES_NTYPE_HIST_PDF) + "\\" + DINI_VIGENCIA_RUTA.Replace("/", "") + "\\";
                        rutaGen = ELog.obtainConfig("InitialRelativePath" + odr["NBRANCH"].ToString()) + data.NPOLICY + "\\" + item.NIDHEADERPROC + "\\" + PrintGenerateUtil.RemoveDiacritics(item.DES_NTYPE_HIST_PDF) + "\\" + DINI_VIGENCIA_RUTA.Replace("/", "") + "\\";
                    else if (item.NTYPE_HIST == (double)PrintEnum.MovementType.ANULACION)
                        //rutaGen = ELog.obtainConfig("pathImpresion" + odr["NBRANCH"].ToString()) + data.NPOLICY + "\\" + item.NIDHEADERPROC + "\\" + PrintGenerateUtil.RemoveDiacritics(item.DES_NTYPE_HIST_PDF) + "\\" + DINI_VIGENCIA_RUTA.Replace("/", "") + "\\";
                        rutaGen = ELog.obtainConfig("InitialRelativePath" + odr["NBRANCH"].ToString()) + data.NPOLICY + "\\" + item.NIDHEADERPROC + "\\" + PrintGenerateUtil.RemoveDiacritics(item.DES_NTYPE_HIST_PDF) + "\\" + DINI_VIGENCIA_RUTA.Replace("/", "") + "\\";


                    item.SRUTA = rutaGen;
                    item.SRUTAS_GEN = sharedMethods.GetFilePathList(rutaGen);
                    item.NMOV_ANULADO = odr["NMOV_ANULADO"] == DBNull.Value ? 0 : double.Parse(odr["NMOV_ANULADO"].ToString());
                    item.FACTURAR = odr["FACTURAR"] == DBNull.Value ? 0 : double.Parse(odr["FACTURAR"].ToString());
                    item.RECIBO = odr["RECIBO"] == DBNull.Value ? "" : odr["RECIBO"].ToString();
                    item.NRO_COTIZACION = odr["NRO_COTIZACION"] == DBNull.Value ? 0 : double.Parse(odr["NRO_COTIZACION"].ToString());
                    item.NMOVEMENT_CT = odr["NMOVEMENT_CT"] == DBNull.Value ? 0 : double.Parse(odr["NMOVEMENT_CT"].ToString());
                    item.NMOVEMENT_PH = odr["NMOVEMENT_PH"] == DBNull.Value ? 0 : double.Parse(odr["NMOVEMENT_PH"].ToString());
                    item.NENV_PRINT = odr["NENV_PRINT"] == DBNull.Value ? 0 : int.Parse(odr["NENV_PRINT"].ToString());
                    item.NTYPE_TRANSAC = odr["NTYPE_TRANSAC"] == DBNull.Value ? 0 : Convert.ToInt32(odr["NTYPE_TRANSAC"].ToString()); //ED
                    item.MOT_ANULACION = odr["MOT_ANULACION"] == DBNull.Value ? "" : odr["MOT_ANULACION"].ToString(); //AVS - ANULACION
                    item.COMENT_ANULACION = odr["COMENT_ANULACION"] == DBNull.Value ? "" : odr["COMENT_ANULACION"].ToString(); //AVS - ANULACION

                    if (new[] { 1, 2, 4, 8, 11 }.Contains(item.NTYPE_TRANSAC) && i == 0)
                    {
                        item.NCHANGE_INSURED = 1;
                    }
                    ;

                    lista.Add(item);
                    i++;
                }

                //ELog.CloseConnection(odr);
            }
            catch (Exception ex)
            {
                LogControl.save("GetPolicyMovementsTransAllList", ex.ToString(), "3");
            }
            finally
            {
                ELog.CloseConnection(odr);
            }

            return lista;
        }

        public List<TransactionAllTypeVM> GetTransactionAllList()
        {
            List<TransactionAllTypeVM> contactTypeList = new List<TransactionAllTypeVM>();
            List<OracleParameter> parameter = new List<OracleParameter>();
            OracleDataReader odr = null;

            try
            {
                OracleParameter C_TABLE = new OracleParameter("C_TABLE", OracleDbType.RefCursor, contactTypeList, ParameterDirection.Output);

                parameter.Add(C_TABLE);

                odr = (OracleDataReader)this.ExecuteByStoredProcedureVT(ProcedureName.pkg_ReportesPD + ".REA_TRANSACCION", parameter);
                while (odr.Read())
                {
                    TransactionAllTypeVM item = new TransactionAllTypeVM();
                    item.NCOD_TRANSAC = odr["NCOD_TRANSAC"] == DBNull.Value ? 0 : double.Parse(odr["NCOD_TRANSAC"].ToString());
                    item.SDES_TRANSAC = odr["SDES_TRANSAC"] == DBNull.Value ? "" : odr["SDES_TRANSAC"].ToString();

                    contactTypeList.Add(item);
                }

                //ELog.CloseConnection(odr);

            }
            catch (Exception ex)
            {
                LogControl.save("GetTransactionAllList", ex.ToString(), "3");
            }
            finally
            {
                ELog.CloseConnection(odr);
            }

            return contactTypeList;
        }

        public List<TipoRenovacion> GetTipoRenovacion(TypeRenBM request)
        {
            List<OracleParameter> parameter = new List<OracleParameter>();
            List<TipoRenovacion> lista = new List<TipoRenovacion>();
            string[] tipRenovacionExcProd = ELog.obtainConfig("renovacionExcProd" + request.P_NPRODUCT).Split(';');
            string[] tipRenovacionExcEps = ELog.obtainConfig("renovacionExcEps" + request.P_NEPS).Split(';');
            string storedProcedureName = ProcedureName.pkg_Poliza + ".REA_TIP_RENOVACION";
            OracleDataReader odr = null;

            try
            {
                parameter.Add(new OracleParameter("P_NUSERCODE", OracleDbType.Int32, request.P_NUSERCODE, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NPRODUCT", OracleDbType.Int32, request.P_NPRODUCT, ParameterDirection.Input));
                OracleParameter C_TABLE = new OracleParameter("C_TABLE", OracleDbType.RefCursor, lista, ParameterDirection.Output);
                parameter.Add(C_TABLE);
                odr = (OracleDataReader)this.ExecuteByStoredProcedureVT(storedProcedureName, parameter);

                while (odr.Read())
                {
                    TipoRenovacion tipoRenovacion = new TipoRenovacion();
                    tipoRenovacion.COD_TIPO_RENOVACION = Convert.ToInt32(odr["COD_TIPO_RENOVACION"]);
                    tipoRenovacion.DES_TIPO_RENOVACION = odr["DES_TIPO_RENOVACION"].ToString();
                    lista.Add(tipoRenovacion);
                }
                //ELog.CloseConnection(odr);

                if (request.P_ENABLED == 1) // INI POLIZAS ESPECIALES RI JTV 11102022
                {
                    lista = lista.Where((n) => !(tipRenovacionExcProd.Contains(n.COD_TIPO_RENOVACION.ToString()))).ToList();
                } // FIN POLIZAS ESPECIALES RI JTV 11102022

                lista = lista.Where((n) => !(tipRenovacionExcEps.Contains(n.COD_TIPO_RENOVACION.ToString()))).ToList();
            }
            catch (Exception ex)
            {
                LogControl.save("GetTipoRenovacion", ex.ToString(), "3");
            }
            finally
            {
                ELog.CloseConnection(odr);
            }

            return lista;
        }

        public List<FrecuenciaPago> GetFrecuenciaPago(int codrenovacion, int producto)
        {
            List<OracleParameter> parameter = new List<OracleParameter>();
            List<FrecuenciaPago> lista = new List<FrecuenciaPago>();
            string storedProcedureName = ProcedureName.pkg_Poliza + ".REA_TIP_FRECUENCIA";
            OracleDataReader odr = null;

            try
            {
                parameter.Add(new OracleParameter("P_TIP_RENOV", OracleDbType.Int32, codrenovacion, ParameterDirection.Input));
                OracleParameter C_TABLE = new OracleParameter("C_TABLE", OracleDbType.RefCursor, lista, ParameterDirection.Output);
                parameter.Add(C_TABLE);
                odr = (OracleDataReader)this.ExecuteByStoredProcedureVT(storedProcedureName, parameter);
                while (odr.Read())
                {
                    FrecuenciaPago frecuenciaPago = new FrecuenciaPago();
                    frecuenciaPago.COD_TIPO_FRECUENCIA = Convert.ToInt32(odr["COD_TIPO_FRECUENCIA"]);
                    frecuenciaPago.DES_TIPO_FRECUENCIA = odr["DES_TIPO_FRECUENCIA"].ToString();
                    lista.Add(frecuenciaPago);
                }
                //ELog.CloseConnection(odr);

                string[] frecuenciaExcProd = ELog.obtainConfig("freqRenovaction" + producto).Split(';');
                if (producto != 0)
                {
                    lista = lista.Where((n) => !(frecuenciaExcProd.Contains(n.COD_TIPO_FRECUENCIA.ToString()))).ToList();
                }
                else
                {
                    if (codrenovacion != 6 && codrenovacion != 7)
                    {
                        lista = lista.Where((n) => !(frecuenciaExcProd.Contains(n.COD_TIPO_FRECUENCIA.ToString()))).ToList();
                    }
                }
            }
            catch (Exception ex)
            {
                LogControl.save("GetFrecuenciaPago", ex.ToString(), "3");
            }
            finally
            {
                ELog.CloseConnection(odr);
            }

            return lista;
        }

        public List<AnnulmentVM> GetAnnulment()
        {
            List<OracleParameter> parameter = new List<OracleParameter>();
            List<AnnulmentVM> lista = new List<AnnulmentVM>();
            string storedProcedureName = ProcedureName.pkg_Poliza + ".REA_ANULACION";
            OracleDataReader odr = null;

            try
            {
                OracleParameter C_TABLE = new OracleParameter("C_TABLE", OracleDbType.RefCursor, lista, ParameterDirection.Output);
                parameter.Add(C_TABLE);
                odr = (OracleDataReader)this.ExecuteByStoredProcedureVT(storedProcedureName, parameter);
                while (odr.Read())
                {
                    AnnulmentVM motivoAnulacion = new AnnulmentVM();
                    motivoAnulacion.COD_ANULACION = Convert.ToInt32(odr["COD_ANULACION"]);
                    motivoAnulacion.DES_ANULACION = odr["DES_ANULACION"].ToString();
                    lista.Add(motivoAnulacion);
                }
                ELog.CloseConnection(odr);

            }
            catch (Exception ex)
            {
                LogControl.save("GetAnnulment", ex.ToString(), "3");
            }
            finally
            {
                ELog.CloseConnection(odr);
            }

            return lista;
        }

        public List<TypeEndoso> GetTypeEndoso()
        {
            List<OracleParameter> parameter = new List<OracleParameter>();
            List<TypeEndoso> lista = new List<TypeEndoso>();
            string storedProcedureName = ProcedureName.pkg_Poliza + ".REA_TIPO_ENDOSO";
            OracleDataReader odr = null;

            try
            {
                OracleParameter C_TABLE = new OracleParameter("C_TABLE", OracleDbType.RefCursor, lista, ParameterDirection.Output);
                parameter.Add(C_TABLE);
                odr = (OracleDataReader)this.ExecuteByStoredProcedureVT(storedProcedureName, parameter);
                while (odr.Read())
                {
                    TypeEndoso typeEndoso = new TypeEndoso();
                    typeEndoso.TYPE_ENDOSO = Convert.ToInt32(odr["TYPE_ENDOSO"]);
                    typeEndoso.DES_TYPE_ENDOSO = odr["DES_TYPE_ENDOSO"].ToString();
                    lista.Add(typeEndoso);
                }
                odr.Close();
            }
            catch (Exception ex)
            {
                LogControl.save("GetTypeEndoso", ex.ToString(), "3");
            }
            finally
            {
                ELog.CloseConnection(odr);
            }

            return lista;
        }

        public SalidadPolizaEmit SavePolizaEmitFile(SavePolicyEmit request, List<IFormFile> files)
        {
            SalidadPolizaEmit response = null;
            var rutaFinal = String.Format(ELog.obtainConfig("pathPrincipal"), ELog.obtainConfig("pathPoliza") + request.P_NID_COTIZACION + "\\" + ELog.obtainConfig("pathAdjuntos") + "\\" + ELog.obtainConfig("movimiento1") + "\\");

            try
            {
                request.SRUTA = rutaFinal;
                response = SavePolizaEmit(request);
                UpdateQuotationRmvFromPolicyEmission(request, response);

                guardarArchivos(rutaFinal, files);
            }
            catch (Exception ex)
            {
                LogControl.save("SavePolizaEmitFile", ex.ToString(), "3");
            }

            return response;
        }

        private void guardarArchivos(string ruta, List<IFormFile> files)
        {
            if (files != null)
            {
                if (!Directory.Exists(ruta))
                {
                    Directory.CreateDirectory(ruta);
                }

                foreach (var item in files)
                {
                    string filePath = Path.Combine(ruta, item.FileName);
                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        item.CopyTo(stream);
                    }
                }
            }
        }

        public SalidadPolizaEmit SavePolizaEmit(SavePolicyEmit policyEmit)
        {
            List<OracleParameter> parameter = new List<OracleParameter>();
            SalidadPolizaEmit resultPackage = new SalidadPolizaEmit();
            string storedProcedureName = ProcedureName.pkg_Poliza + ".INS_EMITIR_POLIZA";
            OracleDataReader odr = null;

            try
            {
                //INPUT
                parameter.Add(new OracleParameter("P_NID_COTIZACION", OracleDbType.Int32, policyEmit.P_NID_COTIZACION, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NID_PROC", OracleDbType.Varchar2, policyEmit.P_NID_PROC, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NBRANCH", OracleDbType.Int32, policyEmit.P_NBRANCH, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NPRODUCT", OracleDbType.Int32, policyEmit.P_NPRODUCT, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_SCOLTIMRE", OracleDbType.Char, policyEmit.P_SCOLTIMRE, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_DSTARTDATE", OracleDbType.Varchar2, policyEmit.P_DSTARTDATE, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_DEXPIRDAT", OracleDbType.Varchar2, policyEmit.P_DEXPIRDAT, ParameterDirection.Input));
                //parameter.Add(new OracleParameter("P_DSTARTDATE", OracleDbType.Date, Convert.ToDateTime(policyEmit.P_DSTARTDATE), ParameterDirection.Input));
                //parameter.Add(new OracleParameter("P_DEXPIRDAT", OracleDbType.Date, Convert.ToDateTime(policyEmit.P_DEXPIRDAT), ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NPAYFREQ", OracleDbType.Int32, policyEmit.P_NPAYFREQ, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_FACT_MES_VENCIDO", OracleDbType.Int32, policyEmit.P_FACT_MES_VENCIDO, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_SFLAG_FAC_ANT", OracleDbType.Char, policyEmit.P_SFLAG_FAC_ANT, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NPREM_NETA", OracleDbType.Decimal, policyEmit.P_NPREM_NETA, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_SRUTA", OracleDbType.Char, policyEmit.SRUTA, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_IGV", OracleDbType.Decimal, policyEmit.P_IGV, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NPREM_BRU", OracleDbType.Decimal, policyEmit.P_NPREM_BRU, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NUSERCODE", OracleDbType.Int32, policyEmit.P_NUSERCODE, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_SCOMMENT", OracleDbType.Varchar2, policyEmit.P_SCOMMENT, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NIDPAYMENT", OracleDbType.Int32, policyEmit.P_NIDPAYMENT == null ? 0 : policyEmit.P_NIDPAYMENT, ParameterDirection.Input));

                //OUTPUT
                OracleParameter P_NPOLICY = new OracleParameter("P_NPOLICY", OracleDbType.Int64, 4000, resultPackage.P_NPOLICY, ParameterDirection.Output);
                OracleParameter P_MESSAGE = new OracleParameter("P_MESSAGE", OracleDbType.Varchar2, 4000, resultPackage.P_MESSAGE, ParameterDirection.Output);
                OracleParameter P_COD_ERR = new OracleParameter("P_COD_ERR", OracleDbType.Int32, resultPackage.P_COD_ERR, ParameterDirection.Output);
                OracleParameter P_NCONSTANCIA = new OracleParameter("P_NCONSTANCIA", OracleDbType.Int32, 4000, resultPackage.P_NCONSTANCIA, ParameterDirection.Output);

                parameter.Add(P_NPOLICY);
                parameter.Add(P_MESSAGE);
                parameter.Add(P_COD_ERR);
                parameter.Add(P_NCONSTANCIA);

                parameter.Add(new OracleParameter("P_NTYPE_TRANSAC", OracleDbType.Int32, 1, ParameterDirection.Input));                  //RI
                parameter.Add(new OracleParameter("P_NAMO_AFEC", OracleDbType.Decimal, policyEmit.P_NAMO_AFEC, ParameterDirection.Input));                  //RI
                parameter.Add(new OracleParameter("P_NIVA", OracleDbType.Decimal, policyEmit.P_NIVA, ParameterDirection.Input));                            //RI
                parameter.Add(new OracleParameter("P_NAMOUNT", OracleDbType.Decimal, policyEmit.P_NAMOUNT, ParameterDirection.Input));                      //RI
                parameter.Add(new OracleParameter("P_NDE", OracleDbType.Decimal, policyEmit.P_NDE, ParameterDirection.Input));                              //RI
                parameter.Add(new OracleParameter("P_DSTARTDATE_ASE", OracleDbType.Date, policyEmit.P_DSTARTDATE_ASE, ParameterDirection.Input));           //RI
                parameter.Add(new OracleParameter("P_DEXPIRDAT_ASE", OracleDbType.Date, policyEmit.P_DEXPIRDAT_ASE, ParameterDirection.Input));             //RI
                //parameter.Add(new OracleParameter("P_STIPO_APP ", OracleDbType.Varchar2, policyEmit.P_STIPO_APP, ParameterDirection.Input));           //RI
                parameter.Add(new OracleParameter("P_NCOT_MIXTA", OracleDbType.Int32, policyEmit.P_NCOT_MIXTA, ParameterDirection.Input)); // poliza mixta sctr
                parameter.Add(new OracleParameter("P_NCOT_NC", OracleDbType.Int32, policyEmit.P_NCOT_NC, ParameterDirection.Input)); //pry nc AVS 17/03/2023
                parameter.Add(new OracleParameter("P_AMBOS_PRODUCTOS_SCTR", OracleDbType.Int32, policyEmit.P_AMBOS_PRODUCTOS_SCTR, ParameterDirection.Input)); // ED 07/07/2023 
                parameter.Add(new OracleParameter("P_NIDCLIENTLOCATION", OracleDbType.Varchar2, policyEmit.P_NIDCLIENTLOCATION, ParameterDirection.Input));

                parameter.Add(new OracleParameter("P_FACT_ACUMULADA", OracleDbType.Int32, policyEmit.P_FACT_ACUMULADA, ParameterDirection.Input)); //SCTR-1325
                parameter.Add(new OracleParameter("P_FACT_MIXTA", OracleDbType.Int32, policyEmit.P_FACT_MIXTA, ParameterDirection.Input)); //SCTR-1325

                odr = (OracleDataReader)this.ExecuteByStoredProcedureVT(storedProcedureName, parameter);

                resultPackage.P_COD_ERR = Convert.ToInt32(P_COD_ERR.Value.ToString());
                resultPackage.P_MESSAGE = P_MESSAGE.Value.ToString();
                resultPackage.P_NPOLICY = resultPackage.P_COD_ERR == 0 ? Convert.ToInt64(P_NPOLICY.Value.ToString()) : 0;
                resultPackage.P_NCONSTANCIA = resultPackage.P_COD_ERR == 0 ? Convert.ToInt32(P_NCONSTANCIA.Value.ToString()) : 0;
            }
            catch (Exception ex)
            {
                resultPackage.P_COD_ERR = 1;
                resultPackage.P_MESSAGE = ex.ToString();
                LogControl.save("SavePolizaEmit", ex.ToString(), "3");
            }
            finally
            {
                ELog.CloseConnection(odr);
            }

            return resultPackage;
        }

        public async Task<QuotationDetailVM> GetPolizaEmitCab(string nroCotizacion, string typeMovement, int userCode, int FlagNoCIP = 0, string stransac = null, int cot_detalle = 0)
        {
            var genericPackage = new QuotationDetailVM();
            List<OracleParameter> parameter = new List<OracleParameter>();

            string storedProcedureName = ProcedureName.pkg_Cotizacion + ".REA_COT_EMI_CAB";
            OracleDataReader odr = null;
            try
            {
                parameter.Add(new OracleParameter("P_NID_COTIZACION", OracleDbType.Int32, nroCotizacion, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NTYPE_MOVEMENT", OracleDbType.Varchar2, typeMovement, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NUSERCODE", OracleDbType.Int32, userCode, ParameterDirection.Input));

                OracleParameter C_TABLE = new OracleParameter("C_TABLE", OracleDbType.RefCursor, genericPackage.GenericResponse, ParameterDirection.Output);
                parameter.Add(C_TABLE);
                parameter.Add(new OracleParameter("P_FLAGNOCIP", OracleDbType.Int32, FlagNoCIP, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_STYPE_TRANSAC", OracleDbType.Varchar2, stransac, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_COT_DETALLE", OracleDbType.Int32, cot_detalle, ParameterDirection.Input));
                odr = (OracleDataReader)this.ExecuteByStoredProcedureVT(storedProcedureName, parameter);
                if (odr.HasRows)
                {
                    odr.Read();
                    genericPackage.GenericResponse.MENSAJE = odr["MENSAJE"].ToString();
                    genericPackage.GenericResponse.COD_ERR = odr["COD_ERR"].ToString();

                    if (genericPackage.GenericResponse.COD_ERR != "1")
                    {
                        genericPackage.GenericResponse.NID_COTIZACION = nroCotizacion;
                        genericPackage.GenericResponse.EFECTO_COTIZACION = String.Format("{0:MM/dd/yyyy}", odr["EFECTO_COTIZACION"]);
                        genericPackage.GenericResponse.EXPIRACION_COTIZACION = String.Format("{0:MM/dd/yyyy}", odr["EXPIRACION_COTIZACION"]);
                        genericPackage.GenericResponse.TIPO_DOCUMENTO = odr["TIPO_DOCUMENTO"].ToString();
                        genericPackage.GenericResponse.TIPO_DES_DOCUMENTO = odr["TIPO_DES_DOCUMENTO"].ToString().Trim();
                        genericPackage.GenericResponse.NUM_DOCUMENTO = odr["NUM_DOCUMENTO"].ToString();
                        genericPackage.GenericResponse.SCLIENT = odr["SCLIENT"].ToString();
                        genericPackage.GenericResponse.COD_TIPO_PERSONA = odr["COD_TIPO_PERSONA"].ToString();
                        genericPackage.GenericResponse.DES_TIPO_PERSONA = odr["DES_TIPO_PERSONA"].ToString();
                        genericPackage.GenericResponse.NOMBRE_RAZON = odr["NOMBRE_RAZON"].ToString();
                        genericPackage.GenericResponse.COD_MONEDA = odr["COD_MONEDA"].ToString();
                        genericPackage.GenericResponse.DES_MONEDA = odr["DES_MONEDA"].ToString();
                        genericPackage.GenericResponse.DIRECCION = odr["DIRECCION"].ToString();
                        genericPackage.GenericResponse.CORREO = odr["CORREO"].ToString();
                        genericPackage.GenericResponse.COD_TIPO_SEDE = odr["COD_TIPO_SEDE"].ToString();
                        genericPackage.GenericResponse.DES_TIPO_SEDE = odr["DES_SEDE"].ToString();
                        genericPackage.GenericResponse.COD_ACT_ECONOMICA = odr["COD_ACT_ECONOMICA"].ToString();
                        genericPackage.GenericResponse.DES_ACT_ECONOMICA = odr["DES_ACT_ECONOMICA"].ToString();
                        genericPackage.GenericResponse.COD_DEPARTAMENTO = odr["COD_DEPARTAMENTO"].ToString();
                        genericPackage.GenericResponse.DES_DEPARTAMENTO = odr["DES_DEPARTAMENTO"].ToString();
                        genericPackage.GenericResponse.COD_PROVINCIA = odr["COD_PROVINCIA"].ToString();
                        genericPackage.GenericResponse.DES_PROVINCIA = odr["DES_PROVINCIA"].ToString();
                        genericPackage.GenericResponse.COD_DISTRITO = odr["COD_DISTRITO"].ToString();
                        genericPackage.GenericResponse.DES_DISTRITO = odr["DES_DISTRITO"].ToString();
                        genericPackage.GenericResponse.MINA = odr["MINA"].ToString();
                        genericPackage.GenericResponse.POLIZA_MATRIZ = odr["POLIZA_MATRIZ"].ToString();
                        genericPackage.GenericResponse.COD_TIPO_FACTURACION = odr["COD_TIPO_FACTURACION"].ToString(); //accper
                        genericPackage.GenericResponse.DES_TIPO_FACTURACION = odr["DES_TIPO_FACTURACION"].ToString(); //accper
                        genericPackage.GenericResponse.FACTURA_ANTICIPADA = odr["FACTURA_ANTICIPADA"].ToString();
                        genericPackage.GenericResponse.SIN_TRAMA = odr["SIN_TRAMA"].ToString(); //RQ-2024-332 10/07/2024
                        genericPackage.GenericResponse.COBERTURA_ADICIONAL = odr["COBERTURA_ADICIONAL"].ToString();
                        genericPackage.GenericResponse.DELIMITACION = odr["DELIMITACION"].ToString();
                        genericPackage.GenericResponse.ACT_TECNICA = odr["ACT_TECNICA"].ToString();
                        genericPackage.GenericResponse.DES_ACT_TECNICA = odr["DES_ACT_TECNICA"].ToString();
                        genericPackage.GenericResponse.MIN_SALUD = odr["MIN_SALUD"].ToString();
                        genericPackage.GenericResponse.MIN_SALUD_PR = odr["MIN_SALUD_PR"].ToString();
                        genericPackage.GenericResponse.MIN_SALUD_AUT = odr["MIN_SALUD_AUT"].ToString();
                        genericPackage.GenericResponse.MIN_PENSION = odr["MIN_PENSION"].ToString();
                        genericPackage.GenericResponse.MIN_PENSION_PR = odr["MIN_PENSION_PR"].ToString();
                        genericPackage.GenericResponse.MIN_PENSION_AUT = odr["MIN_PENSION_AUT"].ToString();
                        genericPackage.GenericResponse.COD_SEDE = odr["ID_SEDE"].ToString();
                        genericPackage.GenericResponse.DES_SEDE = odr["DES_SEDE"].ToString();
                        genericPackage.GenericResponse.ESTADO_COT = odr["SSTATREGT"].ToString();
                        genericPackage.GenericResponse.NTEMPORALITY = odr["NTEMPORALITY"].ToString(); //accper
                        genericPackage.GenericResponse.NSCOPE = odr["NSCOPE"].ToString(); //accper
                        genericPackage.GenericResponse.NTYPE_LOCATION = odr["NTYPE_LOCATION"].ToString(); //accper
                        genericPackage.GenericResponse.NLOCATION = odr["NLOCATION"].ToString(); //accper
                        genericPackage.GenericResponse.NMODULEC_TARIFARIO = odr["NMODULEC_TARIFARIO"].ToString(); //accper
                        genericPackage.GenericResponse.SDESCRIPT_TARIFARIO = odr["SDESCRIPT_TARIFARIO"].ToString(); //accper
                        genericPackage.GenericResponse.NTYPE_TRANSAC = odr["NTYPE_TRANSAC"].ToString();
                        /* Reglas Tarifario */
                        genericPackage.GenericResponse.NFLAG_COVERS = !String.IsNullOrEmpty(odr["NFLAG_COVERS"].ToString()) ? odr["NFLAG_COVERS"].ToString() == "1" ? true : false : false;
                        genericPackage.GenericResponse.NFLAG_BENEFITS = true; // !String.IsNullOrEmpty(odr["NFLAG_BENEFITS"].ToString()) ? odr["NFLAG_BENEFITS"].ToString() == "1" ? true : false : false;
                        genericPackage.GenericResponse.NFLAG_ASSIST = true; //  !String.IsNullOrEmpty(odr["NFLAG_ASSIST"].ToString()) ? odr["NFLAG_ASSIST"].ToString() == "1" ? true : false : false;
                        genericPackage.GenericResponse.NFLAG_SINIEST = !String.IsNullOrEmpty(odr["NFLAG_SINIEST"].ToString()) ? odr["NFLAG_SINIEST"].ToString() == "1" ? true : false : false;
                        genericPackage.GenericResponse.NFLAG_ALCANC = !String.IsNullOrEmpty(odr["NFLAG_ALCANC"].ToString()) ? odr["NFLAG_ALCANC"].ToString() == "1" ? true : false : false;
                        genericPackage.GenericResponse.NFLAG_TEMPOR = !String.IsNullOrEmpty(odr["NFLAG_TEMPOR"].ToString()) ? odr["NFLAG_TEMPOR"].ToString() == "1" ? true : false : false;
                        genericPackage.GenericResponse.SID_TARIFARIO = odr["SID_TARIFARIO"].ToString();
                        genericPackage.GenericResponse.NVERSION_TARIFARIO = odr["NVERSION_TARIFARIO"].ToString();
                        genericPackage.GenericResponse.SNAME_TARIFARIO = odr["SNAME_TARIFARIO"].ToString();
                        genericPackage.GenericResponse.NCOT_TARIFARIO = odr["NCOT_TARIFARIO"].ToString();
                        genericPackage.GenericResponse.NMONTO_PLANILLA = odr["NMONTO_PLANILLA"] == DBNull.Value ? 0 : Convert.ToDecimal(odr["NMONTO_PLANILLA"].ToString());
                        genericPackage.GenericResponse.NTOT_ASEGURADOS = odr["NTOT_ASEGURADOS"] == DBNull.Value ? 0 : Convert.ToInt32(odr["NTOT_ASEGURADOS"].ToString());
                        genericPackage.GenericResponse.SVALIDA_TRAMA = odr["SVALIDA_TRAMA"].ToString();
                        genericPackage.GenericResponse.STIPO_COTIZACION = odr["STIPO_COTIZACION"].ToString();
                        genericPackage.GenericResponse.NPENSIONES_RE = odr["NPENSIONES_RE"] == DBNull.Value ? 0 : Convert.ToInt32(odr["NPENSIONES_RE"].ToString());
                        genericPackage.GenericResponse.NASIG_COLEGIO = odr["NASIG_COLEGIO"] == DBNull.Value ? 0 : Convert.ToInt32(odr["NASIG_COLEGIO"].ToString());
                        genericPackage.GenericResponse.NTASA_CALCULADA = odr["NTASA_CALCULADA"].ToString();
                        genericPackage.GenericResponse.NTASA_PROP = odr["NTASA_PROP"].ToString();
                        genericPackage.GenericResponse.NTASA_AUTOR = odr["NTASA_AUTOR"].ToString();
                        /*VIDA LEY*/
                        // desgravament 
                        genericPackage.GenericResponse.SCLIENT_PROVIDER = odr["SCLIENT_PROVIDER"].ToString();
                        genericPackage.GenericResponse.NNUM_CREDIT = odr["NNUM_CREDIT"].ToString();
                        genericPackage.GenericResponse.NNUM_CUOTA = odr["NNUM_CUOTA"].ToString();
                        genericPackage.GenericResponse.DFEC_OTORGAMIENTO = String.Format("{0:MM/dd/yyyy}", odr["DFEC_OTORGAMIENTO"]);
                        genericPackage.GenericResponse.NCAPITAL = odr["NCAPITAL"].ToString();
                        /*VIDA LEY*/
                        genericPackage.GenericResponse.MIN_VIDALEY = odr["MIN_VIDALEY"].ToString();
                        genericPackage.GenericResponse.MIN_VIDALEY_PR = odr["MIN_VIDALEY_PR"].ToString();
                        genericPackage.GenericResponse.MIN_VIDALEY_AUT = odr["MIN_VIDALEY_AUT"].ToString();
                        genericPackage.GenericResponse.TIP_RENOV = odr["NTIP_RENOV"].ToString();
                        genericPackage.GenericResponse.DES_TIP_RENOV = odr["DES_TIP_RENOV"].ToString();
                        genericPackage.GenericResponse.NID_TYPE_PROFILE = odr["NTYPE_PROFILE"].ToString();
                        genericPackage.GenericResponse.SDES_TYPE_PROFILE = odr["DES_TYPE_PROFILE"].ToString();
                        genericPackage.GenericResponse.NID_TYPE_PRODUCT = odr["NTYPE_PRODUCT"].ToString();
                        genericPackage.GenericResponse.SDES_TYPE_PRODUCT = odr["DES_TYPE_PRODUCT"].ToString();
                        genericPackage.GenericResponse.NID_TYPE_MODALITY = odr["NTYPE_MODALITY"].ToString();
                        genericPackage.GenericResponse.DES_TYPE_MODALITY = odr["DES_TYPE_MODALITY"].ToString();
                        genericPackage.GenericResponse.NPOLICY = odr["NPOLICY"].ToString();
                        genericPackage.GenericResponse.FREQ_PAGO = odr["NPAYFREQ"].ToString();
                        genericPackage.GenericResponse.DES_FREQ_PAGO = odr["DES_FREQ_PAGO"].ToString();
                        genericPackage.GenericResponse.ACT_TEC_VL = odr["ACT_TECNICA_VL"].ToString();
                        genericPackage.GenericResponse.DES_ACT_TEC_VL = odr["DES_ACT_TECNICA_VL"].ToString();
                        genericPackage.GenericResponse.ACT_ECO_VL = odr["ACT_ECONOMICA_VL"].ToString();
                        genericPackage.GenericResponse.DES_ACT_ECO_VL = odr["DES_ACT_ECONOMICA_VL"].ToString();
                        genericPackage.GenericResponse.TIP_COMISS = odr["NTIP_NCOMISSION"].ToString();
                        genericPackage.GenericResponse.DES_TIP_COMISS = odr["SDES_NCOMISSION"].ToString();
                        genericPackage.GenericResponse.EFECTO_COTIZACION_VL = String.Format("{0:MM/dd/yyyy}", odr["EFECTO_COTIZACION"]);
                        genericPackage.GenericResponse.EXPIRACION_COTIZACION_VL = String.Format("{0:MM/dd/yyyy}", odr["EXPIRACION_COTIZACION"]);
                        genericPackage.GenericResponse.DSTARTDATE_ASEG_VL = String.Format("{0:MM/dd/yyyy}", odr["DSTARTDATE_ASEG_VL"]);
                        genericPackage.GenericResponse.EFECTO_ASEGURADOS = String.Format("{0:MM/dd/yyyy}", odr["EFECTO_ASEGURADOS"]);
                        genericPackage.GenericResponse.EXPIRACION_ASEGURADOS = String.Format("{0:MM/dd/yyyy}", odr["EXPIRACION_ASEGURADOS"]);

                        //Exclusion
                        genericPackage.GenericResponse.FECHA_EXCLUSION = String.Format("{0:MM/dd/yyyy}", odr["FECHA_EXCLUSION"]);

                        genericPackage.GenericResponse.NID_PROC = odr["NID_PROC"].ToString();
                        genericPackage.GenericResponse.FECHA_REGISTRO = String.Format("{0:MM/dd/yyyy}", odr["FECHA_REGISTRO"]);
                        genericPackage.GenericResponse.NBRANCH = odr["NBRANCH"] == DBNull.Value ? 0 : int.Parse(odr["NBRANCH"].ToString());
                        genericPackage.GenericResponse.NPRODUCT = odr["NPRODUCT"] == DBNull.Value ? 0 : int.Parse(odr["NPRODUCT"].ToString());
                        genericPackage.GenericResponse.NCOMISION_SAL_PR = odr["NCOMISION_SAL_PR"] == DBNull.Value ? 0 : double.Parse(odr["NCOMISION_SAL_PR"].ToString());

                        if (odr["EFECTO_COT"].ToString() != null && odr["EFECTO_COT"].ToString().Trim() != "") genericPackage.GenericResponse.FECHA = Convert.ToDateTime(odr["EFECTO_COT"].ToString());
                        else genericPackage.GenericResponse.FECHA = null;

                        genericPackage.GenericResponse.COMENTARIO = odr["COMENTARIO"].ToString();

                        /* Mapfre */
                        genericPackage.GenericResponse.NCOMPANY_LNK = odr["NCOMPANY_LNK"] == DBNull.Value ? null : odr["NCOMPANY_LNK"].ToString(); // JDD
                        genericPackage.GenericResponse.SDES_COMPANY_LNK = odr["SDES_COMPANY_LNK"] == DBNull.Value ? null : odr["SDES_COMPANY_LNK"].ToString(); // JDD
                        genericPackage.GenericResponse.SCOTIZA_LNK = odr["SCOTIZA_LNK"] == DBNull.Value ? null : odr["SCOTIZA_LNK"].ToString(); // JDD
                        genericPackage.GenericResponse.SPOLICY_MPE = odr["SPOLICY_MPE"] == DBNull.Value ? null : odr["SPOLICY_MPE"].ToString(); // JDD

                        genericPackage.GenericResponse.NIDPLAN = odr["NIDPLAN"] == DBNull.Value ? "" : odr["NIDPLAN"].ToString(); // COVID
                        genericPackage.GenericResponse.SDES_PLAN = odr["SDES_PLAN"] == DBNull.Value ? "" : odr["SDES_PLAN"].ToString(); // COVID

                        genericPackage.GenericResponse.NREM_EXC = odr["NREM_EXC"] == DBNull.Value ? 0 : Convert.ToInt32(odr["NREM_EXC"].ToString()); // rq Exc EH
                        genericPackage.GenericResponse.NTYPE_END = odr["NTYPE_END"] == DBNull.Value ? 0 : Convert.ToInt32(odr["NTYPE_END"].ToString()); // RQ MEJORAS ENDOSO EHH

                        genericPackage.GenericResponse.NID_TRAMITE = odr["NID_TRAMITE"] == DBNull.Value ? 0 : Convert.ToInt32(odr["NID_TRAMITE"].ToString());
                        genericPackage.GenericResponse.SMAIL_EJECCOM = odr["SMAIL_EJECCOM"] == DBNull.Value ? "" : odr["SMAIL_EJECCOM"].ToString();
                        genericPackage.GenericResponse.SDEVOLPRI = odr["SDEVOLPRI"] == DBNull.Value ? 0 : Convert.ToInt32(odr["SDEVOLPRI"].ToString());
                        genericPackage.GenericResponse.NFLAG_PAY_DIRECTO = odr["NFLAG_PAY_DIRECTO"] == DBNull.Value ? 0 : Convert.ToInt32(odr["NFLAG_PAY_DIRECTO"].ToString());
                        genericPackage.GenericResponse.DEFFECDATE = String.Format("{0:MM/dd/yyyy}", odr["DEFFECDATE"]); // RI - FechaEfecto
                        genericPackage.GenericResponse.SPOL_ESTADO = odr["SPOL_ESTADO"] == DBNull.Value ? 0 : Convert.ToInt32(odr["SPOL_ESTADO"].ToString());
                        genericPackage.GenericResponse.SPOL_MATRIZ = odr["SPOL_MATRIZ"] == DBNull.Value ? 0 : Convert.ToInt32(odr["SPOL_MATRIZ"].ToString());
                        genericPackage.GenericResponse.APROB_CLI = odr["APROB_CLI"] == DBNull.Value ? 0 : Convert.ToInt32(odr["APROB_CLI"].ToString());
                        genericPackage.GenericResponse.NCOT_MIXTA = odr["NCOT_MIXTA"] == DBNull.Value ? 0 : Convert.ToInt32(odr["NCOT_MIXTA"].ToString());
                        genericPackage.GenericResponse.NCIP_STATUS_PEN = odr["NCIP_STATUS_PEN"] == DBNull.Value ? 0 : Convert.ToInt32(odr["NCIP_STATUS_PEN"].ToString());
                        genericPackage.GenericResponse.SCIP_NUMBER_PEN = odr["SCIP_NUMBER_PEN"] == DBNull.Value ? 0 : Convert.ToInt64(odr["SCIP_NUMBER_PEN"].ToString());
                        genericPackage.GenericResponse.NCIP_STATUS_EPS = odr["NCIP_STATUS_EPS"] == DBNull.Value ? 0 : Convert.ToInt32(odr["NCIP_STATUS_EPS"].ToString());
                        genericPackage.GenericResponse.SCIP_NUMBER_EPS = odr["SCIP_NUMBER_EPS"] == DBNull.Value ? 0 : Convert.ToInt64(odr["SCIP_NUMBER_EPS"].ToString());
                        genericPackage.GenericResponse.NID_PROC_SCTR = odr["NID_PROC_SCTR"] == DBNull.Value ? "" : odr["NID_PROC_SCTR"].ToString();
                        genericPackage.GenericResponse.NID_PROC_EPS = odr["NID_PROC_EPS"] == DBNull.Value ? "" : odr["NID_PROC_EPS"].ToString();
                        genericPackage.GenericResponse.NTYPE_PROCESO = odr["NTYPE_PROCESO"] == DBNull.Value ? 0 : Convert.ToInt32(odr["NTYPE_PROCESO"].ToString()); // GCAA 18072024
                        genericPackage.GenericResponse.ESTADO_MSG = odr["ESTADO_MSG"] == DBNull.Value ? null : odr["ESTADO_MSG"].ToString(); //AVS - EPS
                        genericPackage.GenericResponse.FLAG_IGV_AP_VG = odr["FLAG_IGV_AP_VG"] == DBNull.Value ? 0 : Convert.ToInt32(odr["FLAG_IGV_AP_VG"].ToString()); //AVS - COMISION PROPUESTA
                        genericPackage.GenericResponse.L_FLAG_PAGO_ADEL = odr["L_FLAG_PAGO_ADEL"] == DBNull.Value ? 0 : Convert.ToInt32(odr["L_FLAG_PAGO_ADEL"].ToString());
                        genericPackage.GenericResponse.P_NFLAG_DOC = odr["L_FLAG_SECCION_DOC"] == DBNull.Value ? 0 : Convert.ToInt32(odr["L_FLAG_SECCION_DOC"].ToString());
                        genericPackage.GenericResponse.P_NCARGA_ASEG = odr["NCARGA_ASEG"] == DBNull.Value ? 0 : Convert.ToInt32(odr["NCARGA_ASEG"].ToString());
                        genericPackage.GenericResponse.NFLAG_RMV = odr["NFLAG_RMV"] == DBNull.Value ? 0 : Convert.ToInt32(odr["NFLAG_RMV"].ToString());
                        genericPackage.GenericResponse.NTYPE_RMV = odr["NTYPE_RMV"] == DBNull.Value ? 0 : Convert.ToInt32(odr["NTYPE_RMV"].ToString());

                        try
                        {
                            genericPackage.GenericResponse.RUTAS = sharedMethods.GetFilePathList(String.Format(ELog.obtainConfig("pathPrincipal"), odr["RUTA"].ToString()));
                        }
                        catch (ArgumentNullException)
                        {
                            genericPackage.GenericResponse.RUTAS = new List<string>();
                        }
                        catch (ArgumentException)
                        {
                            genericPackage.GenericResponse.RUTAS = new List<string>();
                        }
                        catch (System.IO.DirectoryNotFoundException)    //Si la ruta no fue encontrada, debemos enviar un mensaje de error
                        {
                            genericPackage.StatusCode = 0;
                            //genericPackage.GenericResponse = polizaEmit;
                            genericPackage.GenericResponse.RUTAS = new List<string>();
                        }

                    }

                    genericPackage.StatusCode = 0;
                    genericPackage.SuccessMessageList = new List<string>(new string[] { "Operación exitosa." });
                    //genericPackage.GenericResponse = polizaEmit;

                }
            }
            catch (Exception ex)
            {
                genericPackage.StatusCode = 1;
                genericPackage.GenericResponse.MENSAJE = "Cotización no existe.";
                genericPackage.GenericResponse.COD_ERR = "1";
                //genericPackage.GenericResponse = polizaEmit;
                LogControl.save("GetPolizaEmitCab", ex.ToString(), "3");
            }
            finally
            {
                ELog.CloseConnection(odr);
            }

            return genericPackage;
        }

        public async Task<string> invocarServicioConsultaDPS(string id, string token)
        {
            var sTariffResult = string.Empty;

            try
            {
                var mToken = "";
                using (HttpClient client = new HttpClient())
                {
                    var response = await client.GetAsync(ELog.obtainConfig("authDPS"));
                    mToken = await response.Content.ReadAsStringAsync();
                }

                if (string.IsNullOrEmpty(mToken))
                {
                    throw new Exception(ELog.obtainConfig("errorTarifario"));
                }
                else
                {
                    var tariffToken = JsonHelper.Deserialize<quotationVM.AuthTariffResult>(mToken);

                    using (HttpClient client = new HttpClient())
                    {
                        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", tariffToken.token);
                        var response = await client.GetAsync(ELog.obtainConfig("consultaDPS") + "/" + token);
                        sTariffResult = await response.Content.ReadAsStringAsync();
                        //sTariffResult = "";
                    }
                }
            }
            catch (Exception ex)
            {
                LogControl.save("invocarServicioConsultaDPS", ex.ToString(), "3");
            }

            return await Task.FromResult(sTariffResult);
        }

        public List<PolizaEmitComer> GetPolizaEmitComer(int nroCotizacion, int isCotizacion, string stransac = null)
        {
            List<OracleParameter> parameter = new List<OracleParameter>();
            List<PolizaEmitComer> lista = new List<PolizaEmitComer>();
            string storedProcedureName = ProcedureName.pkg_Cotizacion + ".REA_COT_EMI_COMER";
            OracleDataReader odr = null;

            try
            {
                parameter.Add(new OracleParameter("P_NID_COTIZACION", OracleDbType.Int32, nroCotizacion, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NIS_COTIZACION", OracleDbType.Int32, isCotizacion, ParameterDirection.Input));

                //OUTPUT
                OracleParameter C_TABLE = new OracleParameter("C_TABLE", OracleDbType.RefCursor, lista, ParameterDirection.Output);
                parameter.Add(C_TABLE);

                parameter.Add(new OracleParameter("P_STYPE_TRANSAC", OracleDbType.Varchar2, stransac, ParameterDirection.Input));

                odr = (OracleDataReader)this.ExecuteByStoredProcedureVT(storedProcedureName, parameter);
                while (odr.Read())
                {
                    PolizaEmitComer polizaEmitComer = new PolizaEmitComer();
                    polizaEmitComer.TYPE_DOC_COMER = odr["TYPE_DOC_COMER"] == DBNull.Value ? 0 : Convert.ToInt32(odr["TYPE_DOC_COMER"]);
                    polizaEmitComer.DES_DOC_COMER = odr["DES_DOC_COMER"] == DBNull.Value ? "" : odr["DES_DOC_COMER"].ToString();
                    polizaEmitComer.DOC_COMER = odr["DOC_COMER"] == DBNull.Value ? "" : odr["DOC_COMER"].ToString();
                    polizaEmitComer.COMERCIALIZADOR = odr["COMERCIALIZADOR"] == DBNull.Value ? "" : odr["COMERCIALIZADOR"].ToString();
                    polizaEmitComer.COMISION_SALUD = odr["COMISION_SALUD"] == DBNull.Value ? "" : odr["COMISION_SALUD"].ToString();
                    polizaEmitComer.COMISION_SALUD_PRO = odr["COMISION_SALUD_PRO"] == DBNull.Value ? "" : odr["COMISION_SALUD_PRO"].ToString();
                    polizaEmitComer.COMISION_SALUD_AUT = odr["COMISION_SALUD_AUT"] == DBNull.Value ? "" : odr["COMISION_SALUD_AUT"].ToString();
                    polizaEmitComer.COMISION_PENSION = odr["COMISION_PENSION"] == DBNull.Value ? "" : odr["COMISION_PENSION"].ToString();
                    polizaEmitComer.COMISION_PENSION_PRO = odr["COMISION_PENSION_PRO"] == DBNull.Value ? "" : odr["COMISION_PENSION_PRO"].ToString();
                    polizaEmitComer.COMISION_PENSION_AUT = odr["COMISION_PENSION_AUT"] == DBNull.Value ? "" : odr["COMISION_PENSION_AUT"].ToString();
                    polizaEmitComer.PRINCIPAL = odr["PRINCIPAL"] == DBNull.Value ? 0 : Convert.ToInt32(odr["PRINCIPAL"].ToString());
                    polizaEmitComer.TIPO_CANAL = odr["TIPO_CANAL"] == DBNull.Value ? "" : odr["TIPO_CANAL"].ToString();
                    polizaEmitComer.CANAL = odr["CANAL_BR"] == DBNull.Value ? "" : odr["CANAL_BR"].ToString();
                    polizaEmitComer.SCLIENT = odr["CLIENT_CAN_BR"] == DBNull.Value ? "" : odr["CLIENT_CAN_BR"].ToString();
                    polizaEmitComer.NSHARE = odr["NSHARE"] == DBNull.Value ? "" : odr["NSHARE"].ToString();
                    polizaEmitComer.TYPE_INTERMEDIARY = odr["TYPE_INTERMEDIARY"] == DBNull.Value ? "" : odr["TYPE_INTERMEDIARY"].ToString();
                    polizaEmitComer.CODE_SBS = odr["CODE_SBS"] == DBNull.Value ? "" : odr["CODE_SBS"].ToString();
                    polizaEmitComer.NLOCAL = odr["NLOCAL"] == DBNull.Value ? "" : odr["NLOCAL"].ToString();
                    polizaEmitComer.NIDTYPECHANNEL = odr["NIDTYPECHANNEL"] == DBNull.Value ? "" : odr["NIDTYPECHANNEL"].ToString();
                    polizaEmitComer.NTIP_NCOMISSION = odr["NTIP_NCOMISSION"] == DBNull.Value ? "" : odr["NTIP_NCOMISSION"].ToString();
                    polizaEmitComer.NCORREDOR = odr["NCORREDOR"] == DBNull.Value ? "" : odr["NCORREDOR"].ToString();
                    polizaEmitComer.NINTERTYP = odr["NINTERTYP"] == DBNull.Value ? "" : odr["NINTERTYP"].ToString();
                    polizaEmitComer.NTYPE_PROCESO = odr["NTYPE_PROCESO"] == DBNull.Value ? "" : odr["NTYPE_PROCESO"].ToString();
                    polizaEmitComer.NINTERMED = odr["NINTERMED"] == DBNull.Value ? "" : odr["NINTERMED"].ToString();
                    //polizaEmitComer.DFIN_BROKER_REL = odr["DFIN_BROKER_REL"] == DBNull.Value ? "" : odr["DFIN_BROKER_REL"].ToString();
                    lista.Add(polizaEmitComer);
                }
                //ELog.CloseConnection(odr);

            }
            catch (Exception ex)
            {
                LogControl.save("GetPolizaEmitComer", ex.ToString(), "3");
            }
            finally
            {
                ELog.CloseConnection(odr);
            }

            return lista;
        }

        public List<PolizaEmitDet> GetPolizaEmitDet(int nroCotizacion, int? userCode)
        {
            List<OracleParameter> parameter = new List<OracleParameter>();
            List<PolizaEmitDet> lista = new List<PolizaEmitDet>();
            string storedProcedureName = ProcedureName.pkg_Cotizacion + ".REA_COT_EMI_DET";
            OracleDataReader odr = null;

            try
            {
                parameter.Add(new OracleParameter("P_NID_COTIZACION", OracleDbType.Int32, nroCotizacion, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NUSERCODE", OracleDbType.Int32, userCode, ParameterDirection.Input));

                //OUTPUT
                OracleParameter C_TABLE = new OracleParameter("C_TABLE", OracleDbType.RefCursor, lista, ParameterDirection.Output);
                parameter.Add(C_TABLE);

                odr = (OracleDataReader)this.ExecuteByStoredProcedureVT(storedProcedureName, parameter);

                while (odr.Read())
                {
                    PolizaEmitDet polizaEmitDet = new PolizaEmitDet();
                    polizaEmitDet.ID_PRODUCTO = odr["ID_PRODUCTO"].ToString();
                    polizaEmitDet.NBRANCH = odr["NBRANCH"].ToString();
                    polizaEmitDet.NOMBRE_PRODUCT = odr["NOMBRE_PRODUCT"].ToString();
                    polizaEmitDet.TIP_RIESGO = odr["TIP_RIESGO"].ToString();
                    polizaEmitDet.DES_RIESGO = MapDetailInfo(odr["DES_RIESGO"].ToString(), polizaEmitDet.NBRANCH);
                    polizaEmitDet.NUM_TRABAJADORES = odr["NTOTAL_TRABAJADORES"] == DBNull.Value ? "0" : odr["NTOTAL_TRABAJADORES"].ToString();
                    polizaEmitDet.MONTO_PLANILLA = odr["MONTO_PLANILLA"] == DBNull.Value ? "0" : odr["MONTO_PLANILLA"].ToString();
                    polizaEmitDet.TASA_CALC = odr["TASA_CALC"] == DBNull.Value ? "0" : odr["TASA_CALC"].ToString();
                    polizaEmitDet.TASA_PRO = odr["TASA_PRO"] == DBNull.Value ? "0" : odr["TASA_PRO"].ToString();
                    polizaEmitDet.TASA = odr["TASA_AUTO"] == DBNull.Value ? "0" : odr["TASA_AUTO"].ToString();
                    polizaEmitDet.PRIMA = odr["PRIMA"] == DBNull.Value ? "0" : odr["PRIMA"].ToString();
                    polizaEmitDet.FACTOR_IGV = odr["FACTOR_IGV"] == DBNull.Value ? "0" : odr["FACTOR_IGV"].ToString();
                    polizaEmitDet.PRIMA_MIN = odr["PRIMA_MIN"] == DBNull.Value ? "0" : odr["PRIMA_MIN"].ToString();
                    polizaEmitDet.PRIMA_MIN_PRO = odr["PRIMA_MIN_PRO"] == DBNull.Value ? "0" : odr["PRIMA_MIN_PRO"].ToString();
                    polizaEmitDet.PRIMA_MIN_AUT = odr["PRIMA_MIN_AUT"] == DBNull.Value ? "0" : odr["PRIMA_MIN_AUT"].ToString();
                    polizaEmitDet.TASA_RIESGO = odr["NRATE"] == DBNull.Value ? "0" : odr["NRATE"].ToString();
                    polizaEmitDet.DESCUENTO = odr["NDISCOUNT"] == DBNull.Value ? "0" : odr["NDISCOUNT"].ToString();
                    polizaEmitDet.VARIACION_TASA = odr["NACTIVITYVARIATION"] == DBNull.Value ? "0" : odr["NACTIVITYVARIATION"].ToString();
                    polizaEmitDet.AUT_PRIMA = odr["AUT_PREMIUM"] == DBNull.Value ? "0" : odr["AUT_PREMIUM"].ToString();
                    polizaEmitDet.PRIMA_END = odr["NPREMIUM_END"] == DBNull.Value ? "0" : odr["NPREMIUM_END"].ToString();
                    polizaEmitDet.NSUM_PREMIUMN = odr["NSUM_PREMIUMN"] == DBNull.Value ? "0" : odr["NSUM_PREMIUMN"].ToString();
                    polizaEmitDet.NSUM_IGV = odr["NSUM_IGV"] == DBNull.Value ? "0" : odr["NSUM_IGV"].ToString();
                    polizaEmitDet.NSUM_PREMIUM = odr["NSUM_PREMIUM"] == DBNull.Value ? "0" : odr["NSUM_PREMIUM"].ToString();
                    polizaEmitDet.NTASA_SEGURO = odr["NTASA_SEGURO"] == DBNull.Value ? "0" : odr["NTASA_SEGURO"].ToString();
                    polizaEmitDet.NTASA_AHORRO = odr["NTASA_AHORRO"] == DBNull.Value ? "0" : odr["NTASA_AHORRO"].ToString();
                    polizaEmitDet.NCUMULO_MAX = odr["NCUMULO_MAX"] == DBNull.Value ? "0" : odr["NCUMULO_MAX"].ToString();
                    polizaEmitDet.SRANGO_EDAD = odr["SRANGO_EDAD"].ToString();
                    lista.Add(polizaEmitDet);
                }
                //ELog.CloseConnection(odr);

                //  SCTR
                sumPremium(lista);
                lista = UpdateStatusAndSort(lista);

            }
            catch (Exception ex)
            {
                LogControl.save("GetPolizaEmitDet", ex.ToString(), "3");
            }
            finally
            {
                ELog.CloseConnection(odr);
            }

            return lista;
        }

        private List<PolizaEmitDet> UpdateStatusAndSort(List<PolizaEmitDet> data)
        {
            if (data.Count == 0 || data[0].NBRANCH != "77")
                return data;

            return data.OrderBy(r => GetPriorityOrder(r.DES_RIESGO)).ToList();
        }
        public int GetPriorityOrder(string description)
        {
            var priorityOrder = new Dictionary<string, int>
            {
                { "Riesgo Alto", 0 },
                { "Riesgo Medio", 1 },
                { "Riesgo Bajo", 2 },
                { "Medio", 3 }
            };

            return priorityOrder.TryGetValue(description, out var order) ? order : int.MaxValue;
        }
        private void sumPremium(List<PolizaEmitDet> data)
        {
            if (data.Count == 0 || data[0].NBRANCH != "77")
                return;

            // Group data by product ID and calculate premiums
            var premiumSumsAut = data
                .GroupBy(x => x.ID_PRODUCTO)
                .ToDictionary(g => g.Key, g => g.Sum(x => Convert.ToDecimal(x.AUT_PRIMA)));

            // Group data by product ID and calculate premiums
            var premiumSums = data
                .GroupBy(x => x.ID_PRODUCTO)
                .ToDictionary(g => g.Key, g => g.Sum(x => Convert.ToDecimal(x.PRIMA)));


            // Update NSUM_PREMIUMNPRE for each item based on its product ID
            foreach (var item in data)
            {

                UpdatePremiums(item, premiumSumsAut, premiumSums);
                UpdateMontoPlanilla(item, data);

            }
        }

        private void UpdatePremiums(PolizaEmitDet item, Dictionary<string, decimal> premiumSumsAut, Dictionary<string, decimal> premiumSums)
        {
            if (premiumSumsAut.TryGetValue(item.ID_PRODUCTO, out var sumPremiumAut))
            {
                item.NSUM_PREMIUMNPRE = sumPremiumAut;
                item.NSUM_IGVPRE = RoundFix(item.NSUM_PREMIUMNPRE * (GetIgvValue(item.NBRANCH, item.ID_PRODUCTO, "I") - 1), 2);
                item.NSUM_PREMIUMTPRE = RoundFix(item.NSUM_PREMIUMNPRE + item.NSUM_IGVPRE, 2);
            }

            if (premiumSums.TryGetValue(item.ID_PRODUCTO, out var sumPremium))
            {
                item.NSUM_PREMIUMNPRO = sumPremium > Convert.ToDecimal(item.PRIMA_MIN_AUT) ? sumPremium : Convert.ToDecimal(item.PRIMA_MIN_AUT);
                item.NSUM_IGVPRO = RoundFix(item.NSUM_PREMIUMNPRO * (GetIgvValue(item.NBRANCH, item.ID_PRODUCTO, "I") - 1), 2);
                item.NSUM_PREMIUMTPRO = RoundFix(item.NSUM_PREMIUMNPRO + item.NSUM_IGVPRO, 2);
            }
        }

        private void UpdateMontoPlanilla(PolizaEmitDet item, List<PolizaEmitDet> data)
        {
            var montoPlanillaMirror = data.FirstOrDefault(x => x.TIP_RIESGO == item.TIP_RIESGO && x.ID_PRODUCTO != item.ID_PRODUCTO);

            item.MONTO_PLANILLA_PEN = item.ID_PRODUCTO == "1" ? item.MONTO_PLANILLA : montoPlanillaMirror?.MONTO_PLANILLA ?? "0";
            item.MONTO_PLANILLA_SAL = item.ID_PRODUCTO == "2" ? item.MONTO_PLANILLA : montoPlanillaMirror?.MONTO_PLANILLA ?? "0";
        }

        private decimal RoundFix(decimal value, int numDecimal)
        {
            return Math.Round(value, numDecimal, MidpointRounding.AwayFromZero);
        }

        private decimal GetIgvValue(string nbranch, string product, string tipoRec)
        {
            return Convert.ToDecimal(new QuotationDA().GetIgv(new QuotationIGVBM()
            {
                P_NBRANCH = Convert.ToInt32(nbranch),
                P_NPRODUCT = Convert.ToInt32(product),
                P_TIPO_REC = tipoRec
            }));


        }
        private string MapDetailInfo(string description, string nbranch)
        {
            if (nbranch != "77")
                return description;

            var desc = description.ToUpper();

            //if (desc.Contains("ALTO")) return "Riesgo Alto";
            //if (desc.Contains("BAJO")) return "Riesgo Bajo";
            //if (desc.Contains("FLAT")) return "Riesgo Medio";
            ////if (desc.Contains("OBRERO")) return "Riesgo Medio";

            if (desc.Contains("ALTO")) return "Obrero Alto Riesgo";
            if (desc.Contains("BAJO")) return "Administrativo";
            if (desc.Contains("MEDIO")) return "Obrero";
            if (desc.Contains("FLAT")) return "Flat";
            return description;
        }

        public List<PolicyDetVM> GetPolizaCot(int nroCotizacion, int nroTransac = 0, int tipo = 0)
        {
            List<OracleParameter> parameter = new List<OracleParameter>();
            List<PolicyDetVM> result = new List<PolicyDetVM>();
            OracleDataReader odr = null;

            try
            {
                //INPUT
                parameter.Add(new OracleParameter("P_NID_COTIZACION", OracleDbType.Int32, nroCotizacion, ParameterDirection.Input));

                OracleParameter C_TABLE = new OracleParameter("C_TABLE", OracleDbType.RefCursor, result, ParameterDirection.Output);
                parameter.Add(C_TABLE);

                parameter.Add(new OracleParameter("P_NTYPE_TRANSAC", OracleDbType.Int32, nroTransac, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_TIPO", OracleDbType.Int32, tipo, ParameterDirection.Input));

                odr = (OracleDataReader)this.ExecuteByStoredProcedureVT(ProcedureName.pkg_Cotizacion + ".REA_COT_POL", parameter);

                while (odr.Read())
                {
                    PolicyDetVM polizaDet = new PolicyDetVM();
                    polizaDet.TIP_RENOV = odr["TIP_RENOV"].ToString();
                    polizaDet.DESDE = odr["DESDE"].ToString();
                    polizaDet.HASTA = odr["HASTA"].ToString();
                    polizaDet.DESDE_ASEG = odr["DESDE_ASEG"].ToString();
                    polizaDet.HASTA_ASEG = odr["HASTA_ASEG"].ToString();
                    polizaDet.FREC_PAGO = odr["FREC_PAGO"].ToString();
                    polizaDet.FACT_MES_VENC = odr["FACT_MES_VENC"].ToString();
                    polizaDet.FACT_ANTI = odr["FACT_ANTI"].ToString();
                    polizaDet.POL_PEN = odr["POL_PEN"].ToString();
                    polizaDet.POL_SAL = odr["POL_SAL"].ToString();
                    polizaDet.FACT_ACUM = odr["FACT_ACUM"] == DBNull.Value ? 0 : Convert.ToInt32(odr["FACT_ACUM"].ToString());
                    polizaDet.FACT_MIXTA = odr["FACT_MIXTA"] == DBNull.Value ? 0 : Convert.ToInt32(odr["FACT_MIXTA"].ToString());
                    result.Add(polizaDet);
                }
                //ELog.CloseConnection(odr);
            }
            catch (Exception ex)
            {
                LogControl.save("GetPolizaCot", ex.ToString(), "3");
            }
            finally
            {
                ELog.CloseConnection(odr);
            }

            return result;
        }

        public List<TypeTrabajadorVM> GetListTypeTrabajador(Int64 request)
        {
            var sPackageName = ProcedureName.pkg_SedesCliente + ".SEL_LIST_TYPE_TRABAJ";
            List<OracleParameter> parameter = new List<OracleParameter>();
            List<TypeTrabajadorVM> ListTypeTrabajador = new List<TypeTrabajadorVM>();
            OracleDataReader dr = null;

            try
            {
                //OUTPUT
                parameter.Add(new OracleParameter("P_COTIZACION", OracleDbType.Int64, request, ParameterDirection.Input));
                parameter.Add(new OracleParameter("C_TABLE", OracleDbType.RefCursor, ParameterDirection.Output));

                using (dr = (OracleDataReader)this.ExecuteByStoredProcedureVT(sPackageName, parameter))
                {
                    ListTypeTrabajador = dr.ReadRowsList<TypeTrabajadorVM>();
                    //ELog.CloseConnection(dr);

                }
            }
            catch (Exception ex)
            {
                LogControl.save("GetListTypeTrabajador", ex.ToString(), "3");
            }
            finally
            {
                ELog.CloseConnection(dr);
            }

            return ListTypeTrabajador;
        }

        public List<SedeVM> GetListSede(string Client)
        {
            var sPackageName = ProcedureName.pkg_SedesCliente + ".SEL_CLIENTLOCATIONLIST";
            List<OracleParameter> parameter = new List<OracleParameter>();
            List<SedeVM> ListSede = new List<SedeVM>();
            OracleDataReader dr = null;

            try
            {
                parameter.Add(new OracleParameter("P_SCLIENT", OracleDbType.Varchar2, Client, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NLIMITPERPAGE", OracleDbType.Int64, 1000, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NPAGENUM", OracleDbType.Int64, 1, ParameterDirection.Input));
                OracleParameter NTOTALROWS = new OracleParameter("NTOTALROWS", OracleDbType.Int32, ParameterDirection.Output);
                OracleParameter C_TABLE = new OracleParameter("C_TABLE", OracleDbType.RefCursor, ParameterDirection.Output);

                NTOTALROWS.Size = 4000;

                parameter.Add(C_TABLE);
                parameter.Add(NTOTALROWS);

                using (dr = (OracleDataReader)this.ExecuteByStoredProcedureVT(sPackageName, parameter))
                {
                    ListSede = dr.ReadRowsList<SedeVM>();
                    //ELog.CloseConnection(dr);
                }
            }
            catch (Exception ex)
            {
                LogControl.save("GetListSede", ex.ToString(), "3");
            }
            finally
            {
                ELog.CloseConnection(dr);
            }

            return ListSede;
        }

        public SalidadPolizaEmit valTransactionPolicy(int nroCotizacion, int idTipo = 0, int perfil = 0, string origen = "COT")
        {
            List<OracleParameter> parameter = new List<OracleParameter>();
            SalidadPolizaEmit resultPackage = new SalidadPolizaEmit();
            string storedProcedureName = ProcedureName.pkg_Poliza + ".VAL_ANUL_POL";
            OracleDataReader odr = null;

            try
            {
                //INPUT
                parameter.Add(new OracleParameter("P_NID_COTIZACION", OracleDbType.Int32, nroCotizacion, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_ID_TIPO_TRANS", OracleDbType.Int32, idTipo, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_SORIGEN", OracleDbType.Varchar2, origen, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NPERFIL", OracleDbType.Int32, perfil, ParameterDirection.Input));

                //OUTPUT
                OracleParameter P_MESSAGE = new OracleParameter("P_MESSAGE", OracleDbType.Varchar2, resultPackage.P_MESSAGE, ParameterDirection.Output);
                OracleParameter P_COD_ERR = new OracleParameter("P_COD_ERR", OracleDbType.Int32, resultPackage.P_COD_ERR, ParameterDirection.Output);

                // CASUÍSTICA RMV
                OracleParameter P_FLAG_REVERSO = new OracleParameter("P_FLAG_REVERSO", OracleDbType.Int32, ParameterDirection.Output);
                // CASUÍSTICA RMV

                P_MESSAGE.Size = 4000;
                parameter.Add(P_MESSAGE);
                parameter.Add(P_COD_ERR);

                // CASUÍSTICA RMV
                parameter.Add(P_FLAG_REVERSO);
                // CASUÍSTICA RMV

                odr = (OracleDataReader)this.ExecuteByStoredProcedureVT(storedProcedureName, parameter);

                resultPackage.P_MESSAGE = P_MESSAGE.Value.ToString();
                resultPackage.P_COD_ERR = int.TryParse(P_COD_ERR?.Value?.ToString(), out var tmp) ? tmp : 0;

                // CASUÍSTICA RMV
                resultPackage.P_FLAG_REVERSO = int.TryParse(P_FLAG_REVERSO?.Value?.ToString(), out var flag) ? flag : 0;
                // CASUÍSTICA RMV

                //ELog.CloseConnection(odr);
            }
            catch (Exception ex)
            {
                //resultPackage.P_MESSAGE = ex.ToString();
                resultPackage.P_MESSAGE = "Hubo un error al validar. Favor de comunicarse con sistemas";
                resultPackage.P_COD_ERR = 1;
                LogControl.save("valTransactionPolicy", ex.ToString(), "3");
            }
            finally
            {
                ELog.CloseConnection(odr);
            }

            return resultPackage;
        }

        public List<ConfigVM> getDataConfig(string stype)
        {
            var sPackageName = ProcedureName.pkg_Poliza + ".REA_CONFIG";
            List<OracleParameter> parameter = new List<OracleParameter>();
            List<ConfigVM> configData = new List<ConfigVM>();
            OracleDataReader dr = null;

            try
            {
                parameter.Add(new OracleParameter("P_STYPE", OracleDbType.Varchar2, stype, ParameterDirection.Input));
                OracleParameter C_TABLE = new OracleParameter("C_TABLE", OracleDbType.RefCursor, ParameterDirection.Output);

                parameter.Add(C_TABLE);

                using (dr = (OracleDataReader)this.ExecuteByStoredProcedureVT(sPackageName, parameter))
                {
                    configData = dr.ReadRowsList<ConfigVM>();
                }
            }
            catch (Exception ex)
            {
                LogControl.save("getDataConfig", ex.ToString(), "3");
            }
            finally
            {
                ELog.CloseConnection(dr);
            }

            return configData;
        }

        public async Task<SalidadPolizaEmit> insertPrePayment(PrePaymentBM data)
        {
            //data.pathFile = String.Format(ELog.obtainConfig("pathPrincipal"), ELog.obtainConfig("pathPoliza") + data.quotationNumber + "\\" + ELog.obtainConfig("pathAdjuntos") + "\\" + ELog.obtainConfig("movimiento" + data.typeTransaction) + "\\" + DateTime.Now.ToString("yyyyMMddhhmmss") + "\\");
            List<OracleParameter> parameter = new List<OracleParameter>();
            SalidadPolizaEmit resultPackage = new SalidadPolizaEmit();
            string storedProcedureName = ProcedureName.pkg_Poliza + ".INS_POLIZA_PREPAY";
            OracleDataReader odr = null;
            //INI-Trazabilidad de Generación de CIP//
            //LogControl.save("GenerarCIPTransaccionesPD", $"insertPrePayment| Data: {JsonHelper.Serialize(data)}", "2");
            //FIN-Trazabilidad de Generación de CIP//
            try
            {
                //INPUT
                parameter.Add(new OracleParameter("P_NID_PROC", OracleDbType.Varchar2, data.idProcess, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NID_COTIZACION", OracleDbType.Int32, data.quotationNumber, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NTYPE_TRANSAC", OracleDbType.Int32, data.typeTransaction, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_SJSON_PRT", OracleDbType.Varchar2, data.jsonPrt, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_SJSON_LNK", OracleDbType.Varchar2, data.jsonLnk, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NUSERCODE", OracleDbType.Int32, data.userCode, ParameterDirection.Input));

                //OUTPUT
                OracleParameter P_MESSAGE = new OracleParameter("P_MESSAGE", OracleDbType.Varchar2, resultPackage.P_MESSAGE, ParameterDirection.Output);
                OracleParameter P_COD_ERR = new OracleParameter("P_COD_ERR", OracleDbType.Int32, resultPackage.P_COD_ERR, ParameterDirection.Output);

                P_MESSAGE.Size = 4000;
                parameter.Add(P_MESSAGE);
                parameter.Add(P_COD_ERR);

                odr = (OracleDataReader)this.ExecuteByStoredProcedureVT(storedProcedureName, parameter);

                resultPackage.P_MESSAGE = P_MESSAGE.Value.ToString();
                resultPackage.P_COD_ERR = Convert.ToInt32(P_COD_ERR.Value.ToString());
                //ELog.CloseConnection(odr);
                //guardarArchivos(data.pathFile, files);
            }
            catch (Exception ex)
            {
                resultPackage.P_COD_ERR = 1;
                resultPackage.P_MESSAGE = ex.ToString();
                //LogControl.save("insertPrePayment", ex.ToString(), "3");
                //INI-Trazabilidad de Generación de CIP//
                //LogControl.save("GenerarCIPTransaccionesPD", $"insertPrePayment 0 (Error) | Data: {JsonHelper.Serialize(data)} | ERROR: {ex.Message} | INNER: {ex.InnerException?.Message} | STACK: {ex.StackTrace}", "3");
                //FIN-Trazabilidad de Generación de CIP//
            }
            finally
            {
                ELog.CloseConnection(odr);
            }

            return await Task.FromResult(resultPackage);
        }

        public Entities.QuotationModel.ViewModel.QuotationResponseVM ProcesarEndosoVL(QuotationCabBM request, List<IFormFile> files = null)
        {
            var response = new Entities.QuotationModel.ViewModel.QuotationResponseVM();
            DbConnection DataConnection = ConnectionGet(enuTypeDataBase.OracleVTime);
            DbTransaction trx = null;

            try
            {
                files = files ?? new List<IFormFile>();
                ValFiles.ValidateFileFormatsOrThrow(files);

                string folderPath = files.Count > 0 ? ELog.obtainConfig("pathCotizacion") + request.NumeroCotizacion + "\\" + ELog.obtainConfig("movimiento") + "\\" + DateTime.Now.ToString("yyyyMMddhhmmss") + "\\" : string.Empty;
                request.P_SRUTA = folderPath;

                DataConnection.Open();
                trx = DataConnection.BeginTransaction();

                response.P_COD_ERR = 0;

                if (request.recotizacion == 1)
                {
                    response = QuotationDA.UpdateQuotationCab(request, DataConnection, trx);
                }

                if (response.P_COD_ERR == 0)
                {
                    response = AjusteEndoso(request, DataConnection, trx);
                }

                int valor = 1; // GCAA 24062024

                // Homologar de forma correcta por favor
                if (request.QuotationDet != null)
                {
                    foreach (var item in request.QuotationDet)
                    {
                        response = response.P_COD_ERR == 0 ? EndosoDet(request, item, DataConnection, trx) : response;
                    }

                    foreach (var item in request.QuotationDet)
                    {
                        // GCAA 28122023
                        if (response.P_MESSAGE == "3")
                        {
                            response = response.P_COD_ERR == 0 ? EndosoClose(request, DataConnection, trx, item.P_RANGO, request.QuotationDet.Count(), valor) : response;
                        }
                        valor += 1;
                    }
                }

                if (response.P_MESSAGE != "3")
                {
                    response = response.P_COD_ERR == 0 ? EndosoClose(request, DataConnection, trx) : response;
                }

                response = response.P_COD_ERR == 0 ? QuotationDA.UpdateCodQuotation(Convert.ToInt32(request.NumeroCotizacion), request.CodigoProceso, DataConnection, trx) : response;
                response = response.P_COD_ERR == 0 ? QuotationDA.ValRetroCotizacion(request, request.NumeroCotizacion.Value, DataConnection, trx) : response;
                response = response.P_COD_ERR == 0 ? QuotationDA.ValCotizacion(request.NumeroCotizacion.Value, request.P_NUSERCODE, 0, 0, DataConnection, trx) : response;

                if (files.Count > 0 && response.P_COD_ERR == 0)
                {
                    if (!Directory.Exists(String.Format(ELog.obtainConfig("pathPrincipal"), folderPath)))
                    {
                        Directory.CreateDirectory(String.Format(ELog.obtainConfig("pathPrincipal"), folderPath));
                    }

                    foreach (var file in files)
                    {
                        string filePath = String.Format(ELog.obtainConfig("pathPrincipal"), folderPath) + file.FileName;
                        using (var stream = new FileStream(filePath, FileMode.Create))
                        {
                            file.CopyTo(stream);
                        }
                    }
                }

            }
            catch (FileValidationException ex)
            {
                response.P_COD_ERR = 1;
                response.P_MESSAGE = ex.Message.ToString();
                LogControl.save("ProcesarEndosoVL", ex.ToString(), "3");
            }
            catch (Exception ex)
            {
                response.P_COD_ERR = 1;
                response.P_MESSAGE = ex.ToString();
                LogControl.save("ProcesarEndosoVL", ex.ToString(), "3");
            }
            finally
            {
                if (response.P_COD_ERR == 0)
                {
                    trx.Commit();
                }
                else
                {
                    if (trx.Connection != null) trx.Rollback();
                }
                if (trx.Connection != null) trx.Dispose();
                ELog.CloseConnection(DataConnection);
            }
            return response;
        }

        public SalidadPolizaEmit insertarHistorial(PolicyTransactionSaveBM data)
        {
            var response = new SalidadPolizaEmit();
            List<OracleParameter> parameter = new List<OracleParameter>();
            string storedProcedureName = ProcedureName.pkg_Cotizacion + ".INS_COTIZA_HIS";
            OracleDataReader odr = null;

            try
            {
                parameter.Add(new OracleParameter("P_NID_COTIZACION", OracleDbType.Int32, data.P_NID_COTIZACION, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_ESTADO", OracleDbType.Int32, 20, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NMOTIVO", OracleDbType.Int32, null, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NUSERCODE", OracleDbType.Int32, data.P_NUSERCODE, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_SCOMMENT", OracleDbType.Varchar2, data.P_SCOMMENT, ParameterDirection.Input));

                parameter.Add(new OracleParameter("P_SRUTA", OracleDbType.Varchar2, data.P_SRUTA, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NPRODUCT", OracleDbType.Int32, data.P_NPRODUCTO, ParameterDirection.Input));
                //parameter.Add(new OracleParameter("P_NBRANCH", OracleDbType.Int32, data.P_NBRANCH, ParameterDirection.Input));

                parameter.Add(new OracleParameter("P_NGLOSS_COT", OracleDbType.Int32, null, ParameterDirection.Input)); // Mejora SCTR
                parameter.Add(new OracleParameter("P_SGLOSS_COT", OracleDbType.Varchar2, null, ParameterDirection.Input)); // Mejora SCTR
                                                                                                                           //OUTPUT
                OracleParameter P_COD_ESTADO = new OracleParameter("P_COD_ESTADO", OracleDbType.Int32, null, ParameterDirection.Output);
                OracleParameter P_MENSAJE = new OracleParameter("P_MENSAJE", OracleDbType.Varchar2, null, ParameterDirection.Output);
                OracleParameter P_DDATEAPROB = new OracleParameter("P_DDATEAPROB", OracleDbType.Date, DBNull.Value, ParameterDirection.Output);

                P_MENSAJE.Size = 4000;
                parameter.Add(P_COD_ESTADO);
                parameter.Add(P_MENSAJE);
                parameter.Add(P_DDATEAPROB);

                odr = (OracleDataReader)this.ExecuteByStoredProcedureVT(storedProcedureName, parameter);

                response.P_COD_ERR = Convert.ToInt32(P_COD_ESTADO.Value.ToString());
                response.P_MESSAGE = P_MENSAJE.Value.ToString();
            }
            catch (Exception ex)
            {
                response.P_COD_ERR = 3;
                response.P_MESSAGE = ex.ToString();
                LogControl.save("insertarHistorial", ex.ToString(), "3");
            }
            finally
            {
                ELog.CloseConnection(odr);
            }

            return response;
        }

        public Entities.QuotationModel.ViewModel.QuotationResponseVM EndosoDet(QuotationCabBM request, QuotationDetBM request2, DbConnection connection, DbTransaction trx)
        {
            var response = new Entities.QuotationModel.ViewModel.QuotationResponseVM();
            var sPackageName = ProcedureName.pkg_Cotizacion + ".INSUPD_ENDOSO_DET_VL";
            List<OracleParameter> parameter = new List<OracleParameter>();
            try
            {
                //INPUT
                parameter.Add(new OracleParameter("P_NID_COTIZACION", OracleDbType.Int32, request2.P_NID_COTIZACION, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NMODULEC", OracleDbType.Varchar2, request2.P_NMODULEC, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NPREMIUM_MENSUAL", OracleDbType.Decimal, request2.P_NPREMIUM_MENSUAL, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NSUM_PREMIUMN", OracleDbType.Decimal, request2.P_NSUM_PREMIUMN, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NSUM_IGV", OracleDbType.Decimal, request2.P_NSUM_IGV, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NSUM_PREMIUM", OracleDbType.Decimal, request2.P_NSUM_PREMIUM, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NMONTO_PLANILLA", OracleDbType.Decimal, request2.P_NMONTO_PLANILLA, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_DEFFECDATE", OracleDbType.Date, request.P_DSTARTDATE_ASE, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NUSERCODE", OracleDbType.Int32, request.P_NUSERCODE, ParameterDirection.Input));

                //OUTPUT
                OracleParameter P_MESSAGE = new OracleParameter("P_MESSAGE", OracleDbType.Varchar2, null, ParameterDirection.Output);
                OracleParameter P_COD_ERR = new OracleParameter("P_COD_ERR", OracleDbType.Int32, null, ParameterDirection.Output);

                P_MESSAGE.Size = 9000;

                parameter.Add(P_MESSAGE);
                parameter.Add(P_COD_ERR);

                parameter.Add(new OracleParameter("P_NAMO_AFEC", OracleDbType.Decimal, request2.P_NAMO_AFEC, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NIVA", OracleDbType.Decimal, request2.P_NIVA, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NAMOUNT", OracleDbType.Decimal, request2.P_NAMOUNT, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NNUM_TRABAJADORES_END", OracleDbType.Decimal, request2.P_NTOTAL_TRABAJADORES, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_RANGO", OracleDbType.Varchar2, request2.P_RANGO, ParameterDirection.Input)); // gcaa 26122023

                this.ExecuteByStoredProcedureVT_TRX(sPackageName, parameter, connection, trx);
                response.P_MESSAGE = P_MESSAGE.Value.ToString();
                response.P_COD_ERR = Convert.ToInt32(P_COD_ERR.Value.ToString());
            }
            catch (Exception ex)
            {
                response.P_COD_ERR = 1;
                response.P_MESSAGE = ex.ToString();
                LogControl.save("EndosoDet", ex.ToString(), "3");
            }
            return response;
        }

        public Entities.QuotationModel.ViewModel.QuotationResponseVM AjusteEndoso(QuotationCabBM request, DbConnection connection, DbTransaction trx)
        {
            var response = new Entities.QuotationModel.ViewModel.QuotationResponseVM();
            List<OracleParameter> parameter = new List<OracleParameter>();
            string storeprocedure = ProcedureName.sp_AjusteEndoso;

            try
            {
                response.P_COD_ERR = 0;
                response.P_MESSAGE = String.Empty;
                parameter.Add(new OracleParameter("P_NID_PROC", OracleDbType.Varchar2, request.CodigoProceso, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NID_COTIZACION", OracleDbType.Int32, request.NumeroCotizacion, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_DEFFECDATE", OracleDbType.Date, request.P_DSTARTDATE_ASE, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NTYPE_ENDOSO", OracleDbType.Int32, request.TipoEndoso, ParameterDirection.Input));


                this.ExecuteByStoredProcedureVT_TRX(storeprocedure, parameter, connection, trx);
            }
            catch (Exception ex)
            {
                response.P_COD_ERR = 1;
                response.P_MESSAGE = ex.ToString();
                LogControl.save("AjusteEndoso", ex.ToString(), "3");
            }
            return response;
        }
        public Entities.QuotationModel.ViewModel.QuotationResponseVM EndosoClose(QuotationCabBM request, DbConnection connection, DbTransaction trx, string srango_edad = null, int total = 0, int valor = 0)
        {
            var response = new Entities.QuotationModel.ViewModel.QuotationResponseVM();
            List<OracleParameter> parameter = new List<OracleParameter>();
            string storeprocedure = ProcedureName.pkg_Cotizacion + ".INSUPD_ENDOSO_CLOSE";

            try
            {
                // INPUT ENDOSO TECNICA JTV 23122022
                response.P_COD_ERR = 0;
                response.P_MESSAGE = string.Empty;

                parameter.Add(new OracleParameter("P_NID_COTIZACION", OracleDbType.Int32, request.NumeroCotizacion, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_DEFFECDATE", OracleDbType.Date, request.P_DSTARTDATE_ASE, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NUSERCODE", OracleDbType.Int32, request.P_NUSERCODE, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NTYPE_END", OracleDbType.Int32, request.TipoEndoso, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_SCOMMENT", OracleDbType.Varchar2, request.P_SCOMMENT, ParameterDirection.Input)); //recotizacion
                parameter.Add(new OracleParameter("P_SRUTA", OracleDbType.Varchar2, request.P_SRUTA, ParameterDirection.Input)); //recotizacion
                parameter.Add(new OracleParameter("P_RANGO", OracleDbType.Varchar2, srango_edad, ParameterDirection.Input)); // GCAA 28122023
                parameter.Add(new OracleParameter("P_TOTAL", OracleDbType.Varchar2, total, ParameterDirection.Input)); // GCAA 28122023
                parameter.Add(new OracleParameter("P_VALOR", OracleDbType.Varchar2, valor, ParameterDirection.Input)); // GCAA 28122023
                this.ExecuteByStoredProcedureVT_TRX(storeprocedure, parameter, connection, trx);
            }
            catch (Exception ex)
            {
                response.P_COD_ERR = 1;
                response.P_MESSAGE = ex.ToString();
                LogControl.save("EndosoClose", ex.ToString(), "3"); // ENDOSO TECNICA JTV 23122022
            }
            return response;
        }

        public SalidadPolizaEmit UpdateNLocalBroker(WSPlataforma.Entities.TransactModel.DepBroker BrkList, PolicyTransactionSaveBM requestProtecta) //SCTR-1199
        {
            List<OracleParameter> parameter = new List<OracleParameter>();
            ResponseVM resultPackage = new ResponseVM();
            string storedProcedureName = ProcedureName.pkg_Cotizacion + ".UPD_BROKER_NLOCAL";
            var response = new SalidadPolizaEmit();
            OracleDataReader odr = null;

            try
            {
                //INPUT
                parameter.Add(new OracleParameter("P_NID_COTIZACION", OracleDbType.Int32, BrkList.P_NID_COTIZACION, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_SCLIENT_COMER", OracleDbType.Varchar2, BrkList.P_SCLIENT_COMER, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NLOCAL", OracleDbType.Int32, BrkList.P_NLOCAL, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NUSERCODE", OracleDbType.Int32, requestProtecta.P_NUSERCODE, ParameterDirection.Input)); //SCTR-1199

                //OUTPUT
                OracleParameter P_COD_ERR = new OracleParameter("P_ERROR", OracleDbType.Int32, ParameterDirection.Output);
                OracleParameter P_MESSAGE = new OracleParameter("P_MESSAGE", OracleDbType.Varchar2, ParameterDirection.Output);

                parameter.Add(new OracleParameter("P_NID_PROC", OracleDbType.Varchar2, requestProtecta.P_NID_PROC, ParameterDirection.Input)); //SCTR-1199

                P_COD_ERR.Size = 9000;
                P_MESSAGE.Size = 9000;

                parameter.Add(P_COD_ERR);
                parameter.Add(P_MESSAGE);


                odr = (OracleDataReader)this.ExecuteByStoredProcedureVT(storedProcedureName, parameter);

                response.P_MESSAGE = P_MESSAGE.Value.ToString();
                response.P_COD_ERR = Convert.ToInt32(P_COD_ERR.Value.ToString());
                //ELog.CloseConnection(odr);
            }
            catch (Exception ex)
            {
                response.P_COD_ERR = 1;
                response.P_MESSAGE = "Error en el servidor. " + ex.Message;
                LogControl.save("UpdateNLocalBroker", ex.ToString(), "3");
            }
            finally
            {
                ELog.CloseConnection(odr);
            }

            return response;
        }

        public Entities.QuotationModel.ViewModel.QuotationResponseVM ProcesarTramaEstado(QuotationCabBM request, List<IFormFile> files = null)
        {
            var response = new Entities.QuotationModel.ViewModel.QuotationResponseVM();
            DbConnection DataConnection = ConnectionGet(enuTypeDataBase.OracleVTime);
            DbTransaction trx = null;
            DataConnection.Open();
            trx = DataConnection.BeginTransaction();

            var FlagList = new List<Entities.QuotationModel.ViewModel.QuotationResponseVM>();

            try
            {
                files = files ?? new List<IFormFile>();
                ValFiles.ValidateFileFormatsOrThrow(files);

                string folderPath = files.Count > 0 ? ELog.obtainConfig("pathCotizacion") + request.NumeroCotizacion + "\\" + ELog.obtainConfig("movimiento") + "\\" + DateTime.Now.ToString("yyyyMMddhhmmss") + "\\" : String.Empty;
                request.P_SRUTA = folderPath;
                response.P_COD_ERR = 0;

                QuotationCabBM requestEC = new QuotationCabBM()
                {
                    NumeroCotizacion = request.NumeroCotizacion,
                    P_ESTADO = 5,
                    P_NUSERCODE = request.P_NUSERCODE,
                    P_SCOMMENT = request.P_SCOMMENT,
                    TrxCode = "EC",
                    P_DSTARTDATE = request.P_DSTARTDATE,
                    P_DEXPIRDAT = request.P_DEXPIRDAT,
                    P_NTIP_RENOV = Convert.ToInt32(request.P_NTIP_RENOV),
                    P_DSTARTDATE_ASE = request.P_DSTARTDATE_ASE,
                    P_DEXPIRDAT_ASE = request.P_DEXPIRDAT_ASE,
                    P_NPAYFREQ = request.P_NPAYFREQ,
                    P_SRUTA = request.P_SRUTA,
                    planId = request.planId
                };

                response = QuotationDA.ApproveQuotation(requestEC, DataConnection, trx); // inserta mov EC en cotiza_his

                if (request.QuotationDet != null)
                {
                    foreach (var item in request.QuotationDet)
                    {
                        item.P_NID_COTIZACION = Convert.ToInt32(request.NumeroCotizacion);
                        response = QuotationDA.InsertQuotationDet(request, item, DataConnection, trx);
                        FlagList.Add(response);
                    }
                }

                if (response.P_COD_ERR == 0)
                {
                    response = QuotationDA.UpdateQuotationDetPremium(request, request.NumeroCotizacion, DataConnection, trx);
                }

                if (response.P_COD_ERR == 0)
                {
                    response = QuotationDA.UpdateCodQuotation(request.NumeroCotizacion.Value, request.CodigoProceso, DataConnection, trx);

                    try
                    {
                        ValidaTramaBM trama = new ValidaTramaBM()
                        {
                            NID_COTIZACION = request.NumeroCotizacion.Value,
                            NTYPE_TRANSAC = "14",
                            NID_PROC = request.CodigoProceso
                        };
                        new QuotationDA().insertHistTrama(trama, DataConnection, trx);

                    }
                    catch (Exception ex)
                    {
                        response.P_COD_ERR = 1;
                        response.P_MESSAGE = ex.ToString();
                    }

                    response = QuotationDA.ValRetroCotizacion(request, request.NumeroCotizacion.Value, DataConnection, trx);
                    response = QuotationDA.ValCotizacion(request.NumeroCotizacion.Value, request.P_NUSERCODE, 0, 0, DataConnection, trx);

                }

                if (files.Count > 0 && response.P_COD_ERR == 0)
                {
                    if (!Directory.Exists(String.Format(ELog.obtainConfig("pathPrincipal"), folderPath)))
                    {
                        Directory.CreateDirectory(String.Format(ELog.obtainConfig("pathPrincipal"), folderPath));
                    }

                    foreach (var file in files)
                    {
                        string filePath = String.Format(ELog.obtainConfig("pathPrincipal"), folderPath) + file.FileName;
                        using (var stream = new FileStream(filePath, FileMode.Create))
                        {
                            file.CopyTo(stream);
                        }
                    }
                }
            }
            catch (FileValidationException ex)
            {
                response = new quotationVM.QuotationResponseVM();
                response.P_COD_ERR = 1;
                response.P_MESSAGE = ex.Message.ToString();
                LogControl.save("ProcesarTramaEstado", ex.ToString(), "3");
            }
            catch (Exception ex)
            {
                response = new quotationVM.QuotationResponseVM();
                response.P_COD_ERR = 1;
                response.P_MESSAGE = ex.ToString();
                LogControl.save("ProcesarTramaEstado", ex.ToString(), "3");
            }
            finally
            {
                if (response.P_COD_ERR == 0)
                {
                    trx.Commit();
                }
                else
                {
                    if (trx.Connection != null) trx.Rollback();
                }

                if (trx.Connection != null) trx.Dispose();
                ELog.CloseConnection(DataConnection);
            }
            return response;
        }

        public SalidadPolizaEmit regBIO(int nidcotizacion, string nrodoc, string nrocli, string algoritmo, string porcsimil, string urlImagen, string fechaeval, string tipoval, string codigoverif)
        {
            SalidadPolizaEmit response = new SalidadPolizaEmit();
            List<OracleParameter> parameter = new List<OracleParameter>();
            string storeprocedure = ProcedureName.pkg_ReaDataAP + ".INS_BIOMETRICO_COT";

            DbConnection connection = ConnectionGet(enuTypeDataBase.OracleVTime);
            connection.Open();
            DbTransaction trx = connection.BeginTransaction();

            try
            {
                parameter.Add(new OracleParameter("P_NID_COTIZACION", OracleDbType.Int32, nidcotizacion, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NUM_DOC", OracleDbType.Varchar2, nrodoc, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NOM_CLI", OracleDbType.Varchar2, nrocli, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_ALGORITMO", OracleDbType.Varchar2, algoritmo, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_PORC_SIMIL", OracleDbType.Double, porcsimil, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_URL_IMG", OracleDbType.Varchar2, urlImagen, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_FECHA_EVAL", OracleDbType.Varchar2, fechaeval, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_TIPO_VAL", OracleDbType.Int32, tipoval, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_COD_VER", OracleDbType.Varchar2, codigoverif, ParameterDirection.Input));

                OracleParameter P_COD_ERR = new OracleParameter("P_ERROR", OracleDbType.Int32, ParameterDirection.Output);
                OracleParameter P_MESSAGE = new OracleParameter("P_MESSAGE", OracleDbType.Varchar2, ParameterDirection.Output);

                P_COD_ERR.Size = 9000;
                P_MESSAGE.Size = 9000;

                parameter.Add(P_COD_ERR);
                parameter.Add(P_MESSAGE);

                this.ExecuteByStoredProcedureVT_TRX(storeprocedure, parameter, connection, trx);

                response.P_COD_ERR = Convert.ToInt32(P_COD_ERR.Value.ToString());
                response.P_MESSAGE = Convert.ToString(P_MESSAGE.Value.ToString());
            }
            catch (Exception ex)
            {
                response.P_COD_ERR = 1;
                response.P_MESSAGE = ex.ToString();
                LogControl.save("regBIO", ex.ToString(), "3");
            }
            finally
            {
                if (response.P_COD_ERR == 0)
                {
                    trx.Commit();
                }
                else
                {
                    if (trx.Connection != null) trx.Rollback();
                }

                if (trx.Connection != null) trx.Dispose();
                ELog.CloseConnection(connection);
            }
            return response;
        }


        public SalidadPolizaEmit UpdateDatosPer(string sclient, string sproteg, DbConnection connection = null, DbTransaction trx = null)
        {
            var sPackageName = ProcedureName.pkg_ReaDataAP + ".UPD_SPROTEG_DATOS_IND";
            List<OracleParameter> parameter = new List<OracleParameter>();
            SalidadPolizaEmit result = new SalidadPolizaEmit();

            try
            {
                //INPUT
                parameter.Add(new OracleParameter("P_SCLIENT", OracleDbType.Varchar2, sclient, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_SPROTEG_DATOS_IND", OracleDbType.Varchar2, sproteg, ParameterDirection.Input));

                //OUTPUT
                OracleParameter P_COD_ERR = new OracleParameter("P_NERROR", OracleDbType.Int32, result.P_COD_ERR, ParameterDirection.Output);
                OracleParameter P_MESSAGE = new OracleParameter("P_SMENSAJE", OracleDbType.Varchar2, result.P_MESSAGE, ParameterDirection.Output);

                P_MESSAGE.Size = 9000;

                parameter.Add(P_COD_ERR);
                parameter.Add(P_MESSAGE);

                if (connection == null)
                {
                    this.ExecuteByStoredProcedureVT(sPackageName, parameter);
                    result.P_COD_ERR = Convert.ToInt32(P_COD_ERR.Value.ToString());
                    result.P_MESSAGE = P_MESSAGE.Value.ToString();
                }
                else
                {
                    this.ExecuteByStoredProcedureVT_TRX(sPackageName, parameter, connection, trx);
                    result.P_COD_ERR = Convert.ToInt32(P_COD_ERR.Value.ToString());
                    result.P_MESSAGE = P_MESSAGE.Value.ToString();
                }
            }
            catch (Exception ex)
            {
                result.P_COD_ERR = 1;
                result.P_MESSAGE = ex.ToString();
                LogControl.save("UpdateDatosPer", ex.ToString(), "3");
            }

            return result;
        }

        public void ValCotizaDet(string nidCotizacion)
        {
            List<OracleParameter> parameter = new List<OracleParameter>();
            var errorCode = new ErrorCode();
            DateTime fechaActual = DateTime.Now.Date;
            string storedProcedureName = "SP_INS_COTIZACION_DET_PROCESS";
            OracleDataReader odr = null;

            try
            {
                parameter.Add(new OracleParameter("P_NID_COTIZACION", OracleDbType.Int64, nidCotizacion, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_DSTARTDATE", OracleDbType.Date, fechaActual, ParameterDirection.Input));

                OracleParameter P_COD_ERR = new OracleParameter("P_NCODE", OracleDbType.Int32, errorCode.P_COD_ERR, ParameterDirection.Output);
                OracleParameter P_MESSAGE = new OracleParameter("P_SMESSAGE", OracleDbType.Varchar2, 9000, errorCode.P_MESSAGE, ParameterDirection.Output);

                P_COD_ERR.Size = 9000;
                P_MESSAGE.Size = 9000;

                parameter.Add(P_COD_ERR);
                parameter.Add(P_MESSAGE);

                odr = (OracleDataReader)this.ExecuteByStoredProcedureVT(storedProcedureName, parameter);

                errorCode.P_COD_ERR = Convert.ToInt32(P_COD_ERR.Value.ToString());
                errorCode.P_MESSAGE = Convert.ToString(P_MESSAGE.Value.ToString());
            }
            catch (Exception ex)
            {
                errorCode.P_COD_ERR = 1;
                errorCode.P_MESSAGE = ex.ToString();
                LogControl.save("ValCotizaDet", ex.ToString(), "3");
            }
            finally
            {
                ELog.CloseConnection(odr);
            }

        }

        public CommissionVLVM getCommissionVL(CommissionVLBM data)
        {
            CommissionVLVM commissionVLVM = new CommissionVLVM();
            List<OracleParameter> parameter = new List<OracleParameter>();
            string storedProcedureName = ProcedureName.sp_LeerComisionTramite;
            OracleDataReader odr = null;

            try
            {
                //INPUT
                parameter.Add(new OracleParameter("P_NID_COTIZACION", OracleDbType.Int32, data.NID_COTIZACION, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NBRANCH", OracleDbType.Int32, data.NBRANCH, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NPRODUCT", OracleDbType.Int32, data.NPRODUCT, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NID_TRAMITE", OracleDbType.Int32, data.NID_TRAMITE, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NTYPE_TRANSAC", OracleDbType.Int32, data.NTYPE_TRANSAC, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NTIP_NCOMMISSION", OracleDbType.Int32, data.NTIP_NCOMMISSION, ParameterDirection.Input));

                //OUTPUT
                OracleParameter P_COMMISIONVL = new OracleParameter("P_SCOMMISSION_VL", OracleDbType.Varchar2, 4000, commissionVLVM.commisionVL, ParameterDirection.Output);
                OracleParameter P_MESSAGE = new OracleParameter("P_MESSAGE", OracleDbType.Varchar2, 4000, commissionVLVM.P_MESSAGE, ParameterDirection.Output);
                OracleParameter P_COD_ERR = new OracleParameter("P_COD_ERR", OracleDbType.Int32, commissionVLVM.P_COD_ERR, ParameterDirection.Output);
                parameter.Add(P_COMMISIONVL);
                parameter.Add(P_MESSAGE);
                parameter.Add(P_COD_ERR);

                odr = (OracleDataReader)this.ExecuteByStoredProcedureVT(storedProcedureName, parameter);
                commissionVLVM.P_COD_ERR = Convert.ToInt32(P_COD_ERR.Value.ToString());
                commissionVLVM.P_MESSAGE = P_MESSAGE.Value.ToString();
                commissionVLVM.commisionVL = P_COMMISIONVL.Value.ToString();

                //ELog.CloseConnection(odr);

            }
            catch (Exception ex)
            {
                commissionVLVM.P_COD_ERR = 1;
                commissionVLVM.P_MESSAGE = "Erro al obtener la comision";
                LogControl.save("getCommissionVL", ex.ToString(), "3");
            }
            finally
            {
                ELog.CloseConnection(odr);
            }

            return commissionVLVM;
        }

        public ResponseVM relanzarDocumento(RelanzarDocumentoVM data)
        {
            var response = new ResponseVM();

            using (OracleConnection cn = new OracleConnection(AppConfigHelper.GetConnectionString("cnxStringOracleTIMEP")))
            {
                using (OracleCommand cmd = new OracleCommand())
                {
                    try
                    {
                        OracleDataReader dr;

                        cmd.Connection = cn;
                        cmd.CommandText = ProcedureName.sp_RelanzarDocumentos;
                        cmd.CommandType = CommandType.StoredProcedure;

                        cmd.Parameters.Add(new OracleParameter("P_NPOLICY", OracleDbType.Int64, data.npolicy, ParameterDirection.Input));
                        cmd.Parameters.Add(new OracleParameter("P_NBRANCH", OracleDbType.Int32, data.nbranch, ParameterDirection.Input));
                        cmd.Parameters.Add(new OracleParameter("P_NPRODUCT", OracleDbType.Int32, data.nproduct, ParameterDirection.Input));
                        cmd.Parameters.Add(new OracleParameter("P_NIDHEADERPROC", OracleDbType.Int64, data.nidheaderproc, ParameterDirection.Input));
                        cmd.Parameters.Add(new OracleParameter("P_NUSERCODE", OracleDbType.Int32, data.suser, ParameterDirection.Input));

                        // OUTPUT
                        OracleParameter P_NCODE = new OracleParameter("P_NCODE", OracleDbType.Int32, 4000, response.P_NCODE, ParameterDirection.Output);
                        OracleParameter P_SMESSAGE = new OracleParameter("P_SMESSAGE", OracleDbType.Varchar2, 4000, response.P_SMESSAGE, ParameterDirection.Output);

                        cmd.Parameters.Add(P_NCODE);
                        cmd.Parameters.Add(P_SMESSAGE);

                        cn.Open();
                        dr = cmd.ExecuteReaderSafe(CommandBehavior.CloseConnection);

                        response.P_NCODE = P_NCODE.Value.ToString();
                        response.P_SMESSAGE = P_SMESSAGE.Value.ToString();

                        ELog.CloseConnection(dr);
                    }
                    catch (Exception ex)
                    {
                        response.P_NCODE = "1";
                        response.P_SMESSAGE = ex.Message;
                        LogControl.save("relanzarDocumento", ex.ToString(), "3");
                    }
                    finally
                    {
                        if (cn.State == ConnectionState.Open) cn.Close();
                    }
                }

            }

            return response;
        }

        public ErrorCode UdpJsonCIP(string sjson, int cotizacion, string nid_proc, string tipoPago = null)
        {
            var response = new ErrorCode();
            var sPackageName = ProcedureName.pkg_EPS + ".SP_UDP_CIP_CLOB";
            List<OracleParameter> parameters = new List<OracleParameter>();
            OracleDataReader odr = null;

            try
            {

                parameters.Add(new OracleParameter("P_SJSON_CIP", OracleDbType.Clob, sjson, ParameterDirection.Input));
                parameters.Add(new OracleParameter("P_NID_COTIZACION", OracleDbType.Int32, cotizacion, ParameterDirection.Input));
                parameters.Add(new OracleParameter("P_NID_PROC_EPS", OracleDbType.Varchar2, nid_proc, ParameterDirection.Input));
                parameters.Add(new OracleParameter("P_NTIPO_PAGO_KUSHKI", OracleDbType.Varchar2, tipoPago, ParameterDirection.Input));

                // OUTPUT
                OracleParameter P_COD_ERR = new OracleParameter("P_NCODE", OracleDbType.Int32, ParameterDirection.Output);
                OracleParameter P_MESSAGE = new OracleParameter("P_MESSAGE", OracleDbType.Varchar2, ParameterDirection.Output);

                P_COD_ERR.Size = 200;
                P_MESSAGE.Size = 4000;

                parameters.Add(P_COD_ERR);
                parameters.Add(P_MESSAGE);


                odr = (OracleDataReader)this.ExecuteByStoredProcedureVT(sPackageName, parameters);

                response.P_COD_ERR = Convert.ToInt32(P_COD_ERR.Value.ToString());
                response.P_MESSAGE = P_MESSAGE.Value.ToString();
            }
            catch (Exception ex)
            {
                response.P_COD_ERR = 1;
                response.P_MESSAGE = ex.ToString();
                LogControl.save("UdpJsonCIP", ex.ToString(), "3");
            }
            finally
            {
                ELog.CloseConnection(odr);
            }

            return response;
        }

        // INI GCAA 22012024
        public string getDatos_Procesar_Cobertura(int cotizacion)
        {
            List<OracleParameter> parameter = new List<OracleParameter>();
            string storedProcedureName = "GETDATOS_PROCESAR_COBERTURA";
            OracleDataReader odr = null;

            try
            {
                List<listaDatosConsultaPesos> ListFinal = new List<listaDatosConsultaPesos>();

                //INPUT
                parameter.Add(new OracleParameter("P_NID_COTIZACION", OracleDbType.Int64, cotizacion, ParameterDirection.Input));
                OracleParameter table = new OracleParameter("C_TABLE", OracleDbType.RefCursor, ParameterDirection.Output);
                parameter.Add(table);

                odr = (OracleDataReader)this.ExecuteByStoredProcedureVT(storedProcedureName, parameter);

                while (odr.Read())
                {
                    var item = new listaDatosConsultaPesos();
                    item.NBRANCH = Convert.ToInt32(odr["NBRANCH"].ToString());
                    item.NPRODUCT = Convert.ToInt32(odr["NPRODUCT"].ToString());
                    item.NMODULEC = Convert.ToInt32(odr["NMODULEC_FINAL"].ToString());
                    item.DEFFECDATE = Convert.ToDateTime(odr["DEFFECDATE"].ToString());
                    item.SDESCRIPT = odr["SDESCRIPT"].ToString();
                    ListFinal.Add(item);
                }
                ELog.CloseConnection(odr);

                foreach (var ite in ListFinal)
                {
                    getListaCoberturas(ite.NBRANCH, ite.NPRODUCT, ite.NMODULEC, ite.DEFFECDATE, cotizacion, ite.SDESCRIPT);
                }
            }
            catch (Exception ex)
            {
                LogControl.save("GETDATOS_PROCESAR_COBERTURA", ex.ToString(), "3");
            }
            finally
            {
                ELog.CloseConnection(odr);
            }

            return "";
        }

        public List<ListaCobertura> getListaCoberturas(int P_NBRANCH, int P_NPRODUCT, int P_NMODULEC, DateTime P_DEFFECDATE, int cotizacion, string CATEGORIA)
        {
            List<OracleParameter> parameter = new List<OracleParameter>();
            List<ListaCobertura> resultPackage = new List<ListaCobertura>();
            EntityCobertura respuesta = new EntityCobertura();
            OracleDataReader odr = null;

            string storedProcedureName = ProcedureName.pkg_GeneraTransac + ".SP_LIST_COVER_";
            try
            {
                //INPUT
                parameter.Add(new OracleParameter("P_NBRANCH", OracleDbType.Int64, P_NBRANCH, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NPRODUCT", OracleDbType.Int64, P_NPRODUCT, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NMODULEC", OracleDbType.Int64, P_NMODULEC, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_DEFFECDATE", OracleDbType.Date, P_DEFFECDATE, ParameterDirection.Input));

                OracleParameter table = new OracleParameter("P_C_COVER", OracleDbType.RefCursor, ParameterDirection.Output);
                parameter.Add(table);

                odr = (OracleDataReader)this.ExecuteByStoredProcedureVT(storedProcedureName, parameter);

                string coverageCode = "";
                ListaCobertura item = new ListaCobertura();

                item.coverageCodeList = new List<string>();

                while (odr.Read())
                {
                    coverageCode = odr["NCOVER"].ToString();
                    item.coverageCodeList.Add(coverageCode);
                }

                ELog.CloseConnection(odr);

                resultPackage.Add(item);


                LogControl.save("getListaCoberturas-GCAA-1", JsonHelper.Serialize(resultPackage.ToList()), "2");


                if (resultPackage.ToList().Count > 0)
                {
                    // se arma el json de coberturas para consultar al devmente
                    string jsonx = JsonHelper.Serialize(resultPackage.ToList());
                    // se quita los []
                    string resultado = jsonx.Substring(1, jsonx.Length - 2);
                    // se obtiene el resultado de cobertura devueltas por devmente

                    LogControl.save("getListaCoberturas-GCAA-2", JsonHelper.Serialize(resultado), "2");
                    respuesta = new WebApiDevmente().ConsultarCobertura(resultado);

                    // enviamos cobertura por cobertura para actualizar
                    foreach (var ite in respuesta.data)
                    {
                        new PolicyDA().Actualizar_proceso_cobertura(
                            cotizacion,
                            Convert.ToInt32(ite.coverageCode),
                            ite.weight,
                            P_NMODULEC,
                            Convert.ToInt32(ite.isPrincipal),
                            CATEGORIA.Trim(),
                            "PD",
                            "",
                            "1",
                            "");
                    }
                }
            }
            catch (Exception ex)
            {
                LogControl.save("getListaCoberturas", ex.ToString(), "3");
            }
            finally
            {
                ELog.CloseConnection(odr);
            }

            return resultPackage.ToList();
        }

        public string Actualizar_proceso_cobertura(int P_NID_COTIZACION, int P_NCOVER, double P_NRATECOVE,
            int P_NMODULEC, int P_NMAIN, string P_SDESCRIPTION,
            string P_SORIGEN, string P_SRANGO_EDAD, string option, string idPlan)
        {
            var response = new ErrorCode();
            var sPackageName = ProcedureName.pkg_GeneraTransac + ".SP_SET_NCOVER_BY_MODULE";
            List<OracleParameter> parameters = new List<OracleParameter>();
            OracleDataReader odr = null;

            try
            {
                parameters.Add(new OracleParameter("P_NID_COTIZACION", OracleDbType.Int32, P_NID_COTIZACION, ParameterDirection.Input));
                parameters.Add(new OracleParameter("P_NCOVER", OracleDbType.Int32, P_NCOVER, ParameterDirection.Input));
                parameters.Add(new OracleParameter("P_NRATECOVE", OracleDbType.Double, Math.Round(P_NRATECOVE, 6), ParameterDirection.Input));
                parameters.Add(new OracleParameter("P_NMODULEC", OracleDbType.Int32, P_NMODULEC, ParameterDirection.Input));
                parameters.Add(new OracleParameter("P_NMAIN", OracleDbType.Double, P_NMAIN, ParameterDirection.Input));
                parameters.Add(new OracleParameter("P_SDESCRIPTION", OracleDbType.Varchar2, P_SDESCRIPTION, ParameterDirection.Input));
                parameters.Add(new OracleParameter("P_SORIGEN", OracleDbType.Varchar2, P_SORIGEN, ParameterDirection.Input));
                parameters.Add(new OracleParameter("P_SRANGO_EDAD", OracleDbType.Varchar2, P_SRANGO_EDAD, ParameterDirection.Input));
                parameters.Add(new OracleParameter("P_TYPE_PROCESO", OracleDbType.Varchar2, option, ParameterDirection.Input));
                parameters.Add(new OracleParameter("P_PLAN", OracleDbType.Varchar2, idPlan, ParameterDirection.Input));

                odr = (OracleDataReader)this.ExecuteByStoredProcedureVT(sPackageName, parameters);

                LogControl.save("Actualizar_proceso_cobertura-GCAA-4", "", "2");

            }
            catch (Exception ex)
            {
                response.P_COD_ERR = 1;
                response.P_MESSAGE = ex.ToString();
                LogControl.save("Actualizar_proceso_cobertura-" + P_NID_COTIZACION, ex.ToString(), "3");
            }
            finally
            {
                ELog.CloseConnection(odr);
            }

            return "";
        }

        public ErrorCode Actualizar_proceso_cobertura(coverUpdateRequest coverUpdate)
        {
            var response = new ErrorCode();

            List<OracleParameter> parameters = new List<OracleParameter>();
            OracleDataReader odr = null;

            try
            {
                parameters.Add(new OracleParameter("P_NID_COTIZACION", OracleDbType.Int32, coverUpdate.ncotizacion, ParameterDirection.Input));
                parameters.Add(new OracleParameter("P_NMODULEC", OracleDbType.Int32, coverUpdate.ncategoria, ParameterDirection.Input));
                parameters.Add(new OracleParameter("P_NMAIN", OracleDbType.Double, coverUpdate.nmain, ParameterDirection.Input));
                parameters.Add(new OracleParameter("P_SDESCRIPTION", OracleDbType.Varchar2, coverUpdate.sdescripcion, ParameterDirection.Input));
                parameters.Add(new OracleParameter("P_SORIGEN", OracleDbType.Varchar2, coverUpdate.sorigen, ParameterDirection.Input));
                parameters.Add(new OracleParameter("P_SRANGO_EDAD", OracleDbType.Varchar2, coverUpdate.srango, ParameterDirection.Input));
                parameters.Add(new OracleParameter("P_TYPE_PROCESO", OracleDbType.Varchar2, coverUpdate.nopcion, ParameterDirection.Input));
                parameters.Add(new OracleParameter("P_PLAN", OracleDbType.Varchar2, coverUpdate.nplan, ParameterDirection.Input));
                parameters.Add(new OracleParameter("P_SJSON", OracleDbType.Varchar2, coverUpdate.json, ParameterDirection.Input));

                var P_COD_ERR = new OracleParameter("P_NERROR", OracleDbType.Int32, ParameterDirection.Output);
                var P_MESSAGE = new OracleParameter("P_SMESSAGE", OracleDbType.Varchar2, ParameterDirection.Output);
                P_MESSAGE.Size = 4000;

                parameters.Add(P_COD_ERR);
                parameters.Add(P_MESSAGE);

                odr = (OracleDataReader)this.ExecuteByStoredProcedureVT(ProcedureName.sp_InsCoverByModule, parameters);

                response.P_COD_ERR = Convert.ToInt32(P_COD_ERR.Value.ToString());
                response.P_MESSAGE = P_MESSAGE.Value.ToString();

                LogControl.save("UpdateStatusQuotationVidaLey-" + coverUpdate.ncotizacion, "Paso X - Se ejecutó: " + ProcedureName.sp_InsCoverByModule + " . Response: " + JsonHelper.Serialize(response), "1");
            }
            catch (Exception ex)
            {
                response.P_COD_ERR = 1;
                response.P_MESSAGE = ex.ToString();
                LogControl.save("Actualizar_proceso_cobertura-" + coverUpdate.ncotizacion, ex.ToString(), "3");
            }
            finally
            {
                ELog.CloseConnection(odr);
            }

            return response;
        }

        public int Udp_link_kushki(string id_sctr, string id_eps, string id_link_sctr, string id_link_eps, string id_tipo_pago_sctr, string id_tipo_pago_eps, string mensaje)
        {
            var sPackageName = ProcedureName.pkg_EPS + ".SP_UDP_LINK_KUSHKI";
            int result = 0;
            List<OracleParameter> parameters = new List<OracleParameter>();
            OracleDataReader odr = null;

            try
            {
                parameters.Add(new OracleParameter("P_ID_SCTR", OracleDbType.Varchar2, id_sctr, ParameterDirection.Input));
                parameters.Add(new OracleParameter("P_ID_EPS", OracleDbType.Varchar2, id_eps, ParameterDirection.Input));
                parameters.Add(new OracleParameter("P_SLINK_PEN", OracleDbType.Varchar2, id_link_sctr, ParameterDirection.Input));
                parameters.Add(new OracleParameter("P_SLINK_SAL", OracleDbType.Varchar2, id_link_eps, ParameterDirection.Input));
                parameters.Add(new OracleParameter("P_STIPO_PAGO_PEN", OracleDbType.Varchar2, id_tipo_pago_sctr, ParameterDirection.Input));
                parameters.Add(new OracleParameter("P_STIPO_PAGO_SAL", OracleDbType.Varchar2, id_tipo_pago_eps, ParameterDirection.Input));
                parameters.Add(new OracleParameter("P_MENSAJE", OracleDbType.Varchar2, mensaje, ParameterDirection.Input));

                OracleParameter P_COD_ERR = new OracleParameter("P_NCODE", OracleDbType.Int64, result, ParameterDirection.Output);

                P_COD_ERR.Size = 200;

                parameters.Add(P_COD_ERR);

                odr = (OracleDataReader)this.ExecuteByStoredProcedureVT(sPackageName, parameters);

                result = Convert.ToInt32(P_COD_ERR.Value.ToString());
            }
            catch (Exception ex)
            {
                result = 1;
                LogControl.save("SP_UDP_LINK_KUSHKI", ex.ToString(), "3");
            }
            finally
            {
                ELog.CloseConnection(odr);
            }

            return result;
        }


        public QuotationDetailVM validarPendienteCIP(PolizaEmitCAB generic, string nroCotizacion, string typeMovement, int flagNoCIP, QuotationDetailVM response)
        {
            using (OracleConnection cn = new OracleConnection(AppConfigHelper.GetConnectionString("cnxStringOracleTIMEP")))
            {
                using (OracleCommand cmd = new OracleCommand())
                {
                    try
                    {
                        OracleDataReader dr;

                        cmd.Connection = cn;
                        cmd.CommandText = ProcedureName.sp_ValidarPendienteCIP;
                        cmd.CommandType = CommandType.StoredProcedure;

                        cmd.Parameters.Add(new OracleParameter("P_NID_COTIZACION", OracleDbType.Int64, nroCotizacion, ParameterDirection.Input));
                        cmd.Parameters.Add(new OracleParameter("P_NBRANCH", OracleDbType.Int32, generic.NBRANCH, ParameterDirection.Input));
                        cmd.Parameters.Add(new OracleParameter("P_NPRODUCT", OracleDbType.Int32, generic.NPRODUCT, ParameterDirection.Input));
                        cmd.Parameters.Add(new OracleParameter("P_NTYPE_MOVEMENT", OracleDbType.Int32, typeMovement, ParameterDirection.Input));
                        cmd.Parameters.Add(new OracleParameter("P_SCOMMENT", OracleDbType.Varchar2, generic.MENSAJE, ParameterDirection.Input));
                        cmd.Parameters.Add(new OracleParameter("P_FLAGNOCIP", OracleDbType.Int32, flagNoCIP, ParameterDirection.Input));

                        var P_COD_ERR = new OracleParameter("P_COD_ERR", OracleDbType.Int32, ParameterDirection.Output);
                        var P_MESSAGE = new OracleParameter("P_SERROR", OracleDbType.Varchar2, ParameterDirection.Output);
                        //var P_NPRIMA = new OracleParameter("P_NPRIMA", OracleDbType.Double, ParameterDirection.Output);

                        P_MESSAGE.Size = 4000;

                        cmd.Parameters.Add(P_COD_ERR);
                        cmd.Parameters.Add(P_MESSAGE);
                        //cmd.Parameters.Add(P_NPRIMA);

                        cn.Open();
                        dr = cmd.ExecuteReaderSafe(CommandBehavior.CloseConnection);

                        response.GenericResponse.COD_ERR = P_COD_ERR.Value.ToString();
                        response.GenericResponse.MENSAJE = P_MESSAGE.Value.ToString() != "null" ? P_MESSAGE.Value.ToString() : null;
                        //response.PRIMA = Convert.ToDouble(P_NPRIMA.Value.ToString());

                        ELog.CloseConnection(dr);
                    }
                    catch (Exception ex)
                    {
                        response.GenericResponse.COD_ERR = "1";
                        response.GenericResponse.MENSAJE = ex.ToString();
                        LogControl.save("InsertInsuredCotRentEst", ex.ToString(), "3");
                    }
                    finally
                    {
                        if (cn.State == ConnectionState.Open) cn.Close();
                    }
                }
            }

            return response;
        }

        public async Task<ErrorCode> UpdateNstatePrepay(PrePaymentErrorBM prePayment)
        {
            List<OracleParameter> parameter = new List<OracleParameter>();
            ErrorCode resultPackage = new ErrorCode();
            string storedProcedureName = ProcedureName.pkg_EPS + ".SP_UPD_NSTATE_PREPAY";
            OracleDataReader odr = null;

            try
            {
                //INPUT
                parameter.Add(new OracleParameter("P_NID_COTIZACION", OracleDbType.Int32, prePayment.P_NID_COTIZACION, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NID_PROC", OracleDbType.Varchar2, prePayment.P_NID_PROC, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NSTATE_PREPAY", OracleDbType.Int32, prePayment.P_NSTATE_PREPAY, ParameterDirection.Input));

                //OUTPUT
                OracleParameter P_COD_ERR = new OracleParameter("P_COD_ERR", OracleDbType.Int32, resultPackage.P_COD_ERR, ParameterDirection.Output);
                OracleParameter P_MESSAGE = new OracleParameter("P_MESSAGE", OracleDbType.Varchar2, resultPackage.P_MESSAGE, ParameterDirection.Output);

                P_MESSAGE.Size = 4000;
                parameter.Add(P_COD_ERR);
                parameter.Add(P_MESSAGE);

                odr = (OracleDataReader)this.ExecuteByStoredProcedureVT(storedProcedureName, parameter);

                resultPackage.P_COD_ERR = Convert.ToInt32(P_COD_ERR.Value.ToString());
                resultPackage.P_MESSAGE = P_MESSAGE.Value.ToString();
            }
            catch (Exception ex)
            {
                resultPackage.P_COD_ERR = 1;
                resultPackage.P_MESSAGE = ex.ToString();
                LogControl.save("UpdNstatePrepay", ex.ToString(), "3");
            }
            finally
            {
                ELog.CloseConnection(odr);
            }

            return await Task.FromResult(resultPackage);
        }

        public async Task<SalidadPolizaEmit> insertPrePayment_log(PrePaymentLogBM data)
        {
            //data.pathFile = String.Format(ELog.obtainConfig("pathPrincipal"), ELog.obtainConfig("pathPoliza") + data.quotationNumber + "\\" + ELog.obtainConfig("pathAdjuntos") + "\\" + ELog.obtainConfig("movimiento" + data.typeTransaction) + "\\" + DateTime.Now.ToString("yyyyMMddhhmmss") + "\\");
            List<OracleParameter> parameter = new List<OracleParameter>();
            SalidadPolizaEmit resultPackage = new SalidadPolizaEmit();
            string storedProcedureName = ProcedureName.pkg_Poliza + ".INS_POLIZA_PREPAY_LOG";
            OracleDataReader odr = null;

            try
            {
                //INPUT
                parameter.Add(new OracleParameter("P_NID_PROC", OracleDbType.Varchar2, data.idProcess, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NID_COTIZACION", OracleDbType.Int32, data.quotationNumber, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NTYPE_TRANSAC", OracleDbType.Int32, data.typeTransaction, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_SJSON_PRT", OracleDbType.Varchar2, data.jsonPrt, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_SJSON_LNK", OracleDbType.Varchar2, data.jsonLnk, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NUSERCODE", OracleDbType.Int32, data.userCode, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_SJSON_CIP", OracleDbType.Clob, data.jsonCip, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NTIPO_PAGO_KUSHKI", OracleDbType.Varchar2, data.tipoPago, ParameterDirection.Input));

                //OUTPUT
                OracleParameter P_MESSAGE = new OracleParameter("P_MESSAGE", OracleDbType.Varchar2, resultPackage.P_MESSAGE, ParameterDirection.Output);
                OracleParameter P_COD_ERR = new OracleParameter("P_COD_ERR", OracleDbType.Int32, resultPackage.P_COD_ERR, ParameterDirection.Output);

                P_MESSAGE.Size = 4000;
                parameter.Add(P_MESSAGE);
                parameter.Add(P_COD_ERR);

                odr = (OracleDataReader)this.ExecuteByStoredProcedureVT(storedProcedureName, parameter);

                resultPackage.P_MESSAGE = P_MESSAGE.Value.ToString();
                resultPackage.P_COD_ERR = Convert.ToInt32(P_COD_ERR.Value.ToString());
            }
            catch (Exception ex)
            {
                resultPackage.P_COD_ERR = 1;
                resultPackage.P_MESSAGE = ex.ToString();
                LogControl.save("insertPrePayment_log", ex.ToString(), "3");
            }
            finally
            {
                ELog.CloseConnection(odr);
            }

            return await Task.FromResult(resultPackage);
        }

        public void SaveLog(LogFrontend data)
        {
            OracleDataReader odr = null;
            List<OracleParameter> parameter = new List<OracleParameter>();
            string storedProcedureName = "SP_INS_TBL_PD_CONTROL_POINT";

            data.text2 = Regex.Replace(data.text2 ?? "", @"\s+", " ").Trim();

            if (data.text2.Length > 4000) data.text2 = data.text2.Substring(0, 4000);

            try
            {
                parameter.Add(new OracleParameter("P_TEXT1", OracleDbType.Varchar2, data.text1, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_TEXT2", OracleDbType.Varchar2, data.text2, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_FECHA", OracleDbType.Date, Convert.ToDateTime(DateTime.Now.ToString("dd/MM/yyyy hh:mm:ss", CultureInfo.InvariantCulture)), ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_ORDEN", OracleDbType.Int32, data.order, ParameterDirection.Input));

                odr = (OracleDataReader)this.ExecuteByStoredProcedureVT(storedProcedureName, parameter);
            }
            catch (Exception ex)
            {
                LogControl.save("SaveLog - LogFrontend", ex.ToString(), "3");
            }
            finally
            {
                ELog.CloseConnection(odr);
                LogControl.save(data.text1, data.text2, "", "PDFRONTEND");
            }

        }
        public void SaveFilesDerivation(SaveFilesPolicyBM data, List<IFormFile> files)
        {
            if (files != null && files.Count > 0)
            {
                string rutaFinal = "";

                if (data.typeTransac == "EM")
                {
                    rutaFinal = String.Format(ELog.obtainConfig("pathPrincipal"), ELog.obtainConfig("pathPoliza") + data.nidCotizacion + "\\" + ELog.obtainConfig("pathAdjuntos") + "\\" + ELog.obtainConfig("movimiento1") + "\\");
                }
                else
                {
                    if (data.typeTransac == "IN")
                    {
                        rutaFinal = String.Format(ELog.obtainConfig("pathPrincipal"), ELog.obtainConfig("pathPoliza") + data.nidCotizacion + "\\" + ELog.obtainConfig("pathAdjuntos") + "\\" + ELog.obtainConfig("movimiento2") + "\\" + data.nidProc + "\\");
                    }
                    else if (data.typeTransac == "EX")
                    {
                        rutaFinal = String.Format(ELog.obtainConfig("pathPrincipal"), ELog.obtainConfig("pathPoliza") + data.nidCotizacion + "\\" + ELog.obtainConfig("pathAdjuntos") + "\\" + ELog.obtainConfig("movimiento3") + "\\" + data.nidProc + "\\");
                    }
                    else if (data.typeTransac == "RE")
                    {
                        rutaFinal = String.Format(ELog.obtainConfig("pathPrincipal"), ELog.obtainConfig("pathPoliza") + data.nidCotizacion + "\\" + ELog.obtainConfig("pathAdjuntos") + "\\" + ELog.obtainConfig("movimiento4") + "\\" + data.nidProc + "\\");
                    }
                    else if (data.typeTransac == "AN")
                    {
                        rutaFinal = String.Format(ELog.obtainConfig("pathPrincipal"), ELog.obtainConfig("pathPoliza") + data.nidCotizacion + "\\" + ELog.obtainConfig("pathAdjuntos") + "\\" + ELog.obtainConfig("movimiento7") + "\\" + data.nidProc + "\\");
                    }
                    else
                    {
                        rutaFinal = ELog.obtainConfig("pathCotizacion") + data.nidCotizacion + "\\" + ELog.obtainConfig("movimiento") + "\\" + DateTime.Now.ToString("yyyyMMddhhmmss") + "\\";
                    }
                }
                try
                {
                    InsRouteTransacDerivation(data, rutaFinal);
                    guardarArchivos(rutaFinal, files);
                }
                catch (Exception ex)
                {
                    LogControl.save("SaveFilesDerivation", ex.ToString(), "3");
                }
            }

        }

        public void InsRouteTransacDerivation(SaveFilesPolicyBM data, string routeTransac)
        {
            ListResponseObject respuesta = new ListResponseObject();
            string storedProcedureName = ProcedureName.pkg_EPS + ".SP_INS_TBL_PD_COT_TRANSAC_ROUTE";
            try
            {
                List<OracleParameter> parameter = new List<OracleParameter>();

                //INPUT
                parameter.Add(new OracleParameter("P_NID_COTIZACION", OracleDbType.Varchar2, data.nidCotizacion, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NBRANCH", OracleDbType.Int64, 77, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NTYPE_TRANSAC", OracleDbType.Varchar2, data.typeTransac, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NID_PROC", OracleDbType.Varchar2, data.nidProc, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_SCOMMENT", OracleDbType.Varchar2, "", ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_SRUTA", OracleDbType.Varchar2, routeTransac, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NUSERCODE", OracleDbType.Int64, 999, ParameterDirection.Input));

                //OUTPUT
                OracleParameter P_NCODE = new OracleParameter("P_NCODE", OracleDbType.Int32, ParameterDirection.Output);
                OracleParameter P_SMESSAGE = new OracleParameter("P_SMESSAGE", OracleDbType.Varchar2, ParameterDirection.Output);

                P_SMESSAGE.Size = 9000;
                parameter.Add(P_NCODE);
                parameter.Add(P_SMESSAGE);

                this.ExecuteByStoredProcedureVT(storedProcedureName, parameter);

                respuesta.NID_CODE = P_NCODE.Value.ToString() != null ? int.Parse(P_NCODE.Value.ToString()) : 0;
                respuesta.SMESSAGE = P_SMESSAGE.Value.ToString() == null ? null : P_SMESSAGE.Value.ToString();

            }
            catch (Exception ex)
            {
                respuesta.NID_CODE = 1;
                respuesta.SMESSAGE = ex.ToString();
                LogControl.save("InsRouteTransacDerivation", ex.ToString(), "3");

            }
        }

        public InsuredReportObj GetDataInsured(InsuredReportIn data)
        {
            InsuredReportObj respuesta = new InsuredReportObj();
            List<OracleParameter> parameter = new List<OracleParameter>();
            List<InsuredReportData> lista = new List<InsuredReportData>();
            OracleDataReader odr = null;
            string storedProcedureName = ProcedureName.pkg_Poliza + ".SP_GET_INSURED_REPORT";

            try
            {
                //INPUT
                parameter.Add(new OracleParameter("P_NPOLICY", OracleDbType.Int64, data.NPOLICY, ParameterDirection.Input));

                OracleParameter table = new OracleParameter("C_TABLE", OracleDbType.RefCursor, ParameterDirection.Output);

                parameter.Add(table);

                odr = (OracleDataReader)this.ExecuteByStoredProcedureVT(storedProcedureName, parameter);

                while (odr.Read())
                {
                    InsuredReportData item = new InsuredReportData();
                    item.NPOLICY = odr["POLICY"] != DBNull.Value ? odr["POLICY"].ToString().Trim() : "";
                    item.SCLIENAME = odr["SCLIENAME"] != DBNull.Value ? odr["SCLIENAME"].ToString().Trim() : "";
                    item.SASEG_NAME = odr["SASEG_NAME"] != DBNull.Value ? odr["SASEG_NAME"].ToString().Trim() : "";
                    item.SLAST_NAME = odr["SLAST_NAME"] != DBNull.Value ? odr["SLAST_NAME"].ToString().Trim() : "";
                    item.SLAST_NAME2 = odr["SLAST_NAME2"] != DBNull.Value ? odr["SLAST_NAME2"].ToString().Trim() : "";
                    item.SFIRST_NAME = odr["SFIRST_NAME"] != DBNull.Value ? odr["SFIRST_NAME"].ToString().Trim() : "";
                    item.SGENDER = odr["SGENDER"] != DBNull.Value ? odr["SGENDER"].ToString().Trim() : "";
                    item.STYPE_DOCUMENT = odr["STYPE_DOCUMENT"] != DBNull.Value ? odr["STYPE_DOCUMENT"].ToString().Trim() : "";
                    item.NID_DOCUMENT = odr["NID_DOCUMENT"] != DBNull.Value ? odr["NID_DOCUMENT"].ToString().Trim() : "";
                    item.DBIRTHDAY = odr["DBIRTHDAY"] != DBNull.Value ? DateTime.Parse(odr["DBIRTHDAY"].ToString()).ToShortDateString().ToString().Trim() : "";
                    item.DINI_VIG = odr["DINI_VIG"] != DBNull.Value ? DateTime.Parse(odr["DINI_VIG"].ToString()).ToShortDateString().ToString().Trim() : "";
                    item.DEND_VIG = odr["DEND_VIG"] != DBNull.Value ? DateTime.Parse(odr["DEND_VIG"].ToString()).ToShortDateString().ToString().Trim() : "";
                    item.SSALARY = odr["SSALARY"] != DBNull.Value ? odr["SSALARY"].ToString().Trim() : "";
                    item.NCERTIFICAT = odr["NCERTIFICAT"] != DBNull.Value ? int.Parse(odr["NCERTIFICAT"].ToString().Trim()) : 0;
                    item.STASA_CERTIFICAT = odr["STASA_CERTIFICAT"] != DBNull.Value ? double.Parse(odr["STASA_CERTIFICAT"].ToString()) : 0;
                    item.STYPE_WORKER = odr["STYPE_WORKER"] != DBNull.Value ? odr["STYPE_WORKER"].ToString().Trim() : "";
                    item.DSTART_DATE_POLICY = odr["DSTARDATE_POLICY"] != DBNull.Value ? DateTime.Parse(odr["DSTARDATE_POLICY"].ToString()).ToShortDateString().ToString().Trim() : "";
                    item.DEXPIRT_DATE_POLICY = odr["DEXPIRDATE_POLICY"] != DBNull.Value ? DateTime.Parse(odr["DEXPIRDATE_POLICY"].ToString()).ToShortDateString().ToString().Trim() : "";
                    lista.Add(item);
                }

                var first = lista.FirstOrDefault();

                respuesta.NCODE = 0;
                respuesta.MESSAGE = "todo correcto";
                respuesta.POLICY = first?.NPOLICY?.Trim() ?? "";
                respuesta.SCLIENAME = first?.SCLIENAME?.Trim() ?? "";
                respuesta.POLICY_VIGENCY = first != null ? $"{first.DSTART_DATE_POLICY?.Trim()} AL {first.DEXPIRT_DATE_POLICY?.Trim()}" : "";
                respuesta.DATA = lista;
            }
            catch (Exception ex)
            {
                respuesta.NCODE = 1;
                respuesta.MESSAGE = ex.ToString();
                respuesta.POLICY = "";
                respuesta.SCLIENAME = "";
                respuesta.DATA = null;
                LogControl.save("GetDataInsured", $"Error en consulta policy {data.NPOLICY}=> " + ex.ToString(), "3");

            }
            finally
            {
                ELog.CloseConnection(odr);
            }
            return respuesta;

        }

        public InsuredReportResponse insuredPolicyReportExcel(InsuredReportObj objEnvio, ref InsuredReportResponse resultado)
        {
            string templatePath = ELog.obtainConfig("pathInsuredPolicyReport");

            try
            {
                if (!File.Exists(templatePath))
                {
                    resultado.NCODE = 1;
                    resultado.MESSAGE = $"No se encontró el archivo de plantilla: {templatePath}";
                    return resultado;
                }

                using (var workbook = new XLWorkbook(templatePath))
                {
                    var worksheet = workbook.Worksheet(1); // Selecciona la primera hoja
                    int row = 10;

                    if (objEnvio?.DATA != null)
                    {
                        foreach (InsuredReportData item in objEnvio.DATA)
                        {
                            worksheet.Cell(row, 1).Value = item.NPOLICY;          // A
                            worksheet.Cell(row, 2).Value = item.SCLIENAME;        // B
                            worksheet.Cell(row, 3).Value = item.STYPE_DOCUMENT;   // C
                            worksheet.Cell(row, 4).Value = item.NID_DOCUMENT;     // D
                            worksheet.Cell(row, 5).Value = item.SASEG_NAME;       // E
                            worksheet.Cell(row, 6).Value = item.SGENDER;          // F
                            worksheet.Cell(row, 7).Value = item.DBIRTHDAY;        // G
                            worksheet.Cell(row, 8).Value = item.DINI_VIG;         // H
                            worksheet.Cell(row, 9).Value = item.DEND_VIG;         // I
                            worksheet.Cell(row, 10).Value = item.SSALARY;         // J
                            worksheet.Cell(row, 11).Value = item.STASA_CERTIFICAT;// K
                            worksheet.Cell(row, 12).Value = item.STYPE_WORKER;    // L
                            worksheet.Cell(row, 13).Value = item.NCERTIFICAT;     // M
                            row++;
                        }
                    }

                    using (var ms = new MemoryStream())
                    {
                        workbook.SaveAs(ms);
                        ms.Flush(); // Vuelca completamente los datos antes de convertir a Base64
                        resultado.NCODE = 0;
                        resultado.MESSAGE = "Ok";
                        resultado.BASE64_EXCEL = Convert.ToBase64String(ms.ToArray());
                    }
                }
            }
            catch (Exception ex)
            {
                LogControl.save("insuredPolicyReportExcel", $"Error en consulta, Policy {objEnvio?.POLICY} => " + ex.ToString(), "3");
                resultado.NCODE = 1;
                resultado.MESSAGE = $"Error {ex}";
                throw;
            }

            return resultado;
        }


        public List<KushkiResponse> GetLinkKushki(string id_sctr, string id_eps)
        {
            var sPackageName = ProcedureName.pkg_EPS + ".SP_GET_LINK_KUSHKI";
            string result = string.Empty;
            List<OracleParameter> parameters = new List<OracleParameter>();
            List<KushkiResponse> list = new List<KushkiResponse>();
            OracleDataReader odr = null;

            try
            {
                parameters.Add(new OracleParameter("P_ID_SCTR", OracleDbType.Varchar2, id_sctr, ParameterDirection.Input));
                parameters.Add(new OracleParameter("P_ID_EPS", OracleDbType.Varchar2, id_eps, ParameterDirection.Input));
                parameters.Add(new OracleParameter("C_TABLE", OracleDbType.RefCursor, ParameterDirection.Output));

                odr = (OracleDataReader)this.ExecuteByStoredProcedureVT(sPackageName, parameters);

                if (odr.HasRows)
                {
                    while (odr.Read())
                    {
                        string json_response = odr["JSON_RESPONSE"] != DBNull.Value ? odr["JSON_RESPONSE"].ToString() : string.Empty;
                        int product = odr["PRODUCTO"] != DBNull.Value ? int.Parse(odr["PRODUCTO"].ToString()) : 0;

                        if (!string.IsNullOrEmpty(json_response))
                        {
                            try
                            {
                                var json = JObject.Parse(json_response);

                                string urlObtenida = json["pdfUrl"]?.ToString() ?? json["smartLinkUrl"]?.ToString() ?? string.Empty;

                                KushkiResponse obj = new KushkiResponse
                                {
                                    link = urlObtenida,
                                    product = product
                                };

                                list.Add(obj);
                            }
                            catch (Exception parseEx)
                            {
                                LogControl.save("GetLinkKushki - JSON Parse Error", parseEx.ToString(), "3");
                            }
                        }

                    }

                }
            }
            catch (Exception ex)
            {
                LogControl.save("GetLinkKushki", ex.ToString(), "3");
            }
            finally
            {
                ELog.CloseConnection(odr);
            }

            return list;
        }


        public int get_Kushki_Error()
        {
            List<OracleParameter> parameter = new List<OracleParameter>();
            int result = 0;
            OracleDataReader odr = null;

            try
            {
                OracleParameter Result = new OracleParameter("P_NSTATE", OracleDbType.Int32, result, ParameterDirection.Output);
                parameter.Add(Result);

                odr = (OracleDataReader)this.ExecuteByStoredProcedureVT(ProcedureName.pkg_EPS + ".KUSHKI_ERROR", parameter);

                result = Convert.ToInt32(Result.Value.ToString());
            }
            catch (Exception ex)
            {
                LogControl.save("get_Kushki_Error", ex.ToString(), "3");
            }
            finally
            {
                ELog.CloseConnection(odr);
            }

            return result;
        }

        public void valTramaAseg(ErrorDataQuality item_val, ref InsuredDataQuality errorList)
        {
            var existingItem = errorList.insuredErrorList.FirstOrDefault(x => x.NID_REG == item_val.NID_REG);

            if (existingItem != null)
            {
                valErrorType(existingItem, item_val);
                valMensajeError(existingItem, item_val);

                existingItem.SLASTNAME_FIX = existingItem.SLASTNAME_FIX ?? item_val.SLASTNAME_FIX;
                existingItem.SLASTNAME2_FIX = existingItem.SLASTNAME2_FIX ?? item_val.SLASTNAME2_FIX;
                existingItem.SFIRSTNAME_FIX = existingItem.SFIRSTNAME_FIX ?? item_val.SFIRSTNAME_FIX;
                existingItem.DBIRTHDAT_FIX = existingItem.DBIRTHDAT_FIX ?? item_val.DBIRTHDAT_FIX;
                existingItem.NID_PROC = existingItem.NID_PROC ?? item_val.NID_PROC;

                if (string.IsNullOrWhiteSpace(existingItem.SSEXCLIEN_FIX))
                {
                    existingItem.SSEXCLIEN_FIX = getSexStringVal(item_val.SSEXCLIEN_FIX);
                }
            }
            else
            {
                item_val.SSEXCLIEN_FIX = getSexStringVal(item_val.SSEXCLIEN_FIX);
                errorList.insuredErrorList.Add(item_val);
            }
        }

        private string getSexStringVal(object ssexclien)
        {
            if (ssexclien == null) return null;

            string value = ssexclien.ToString().Trim().ToUpper();
            if (string.IsNullOrEmpty(value)) return null;

            if (value == "M" || value == "F") return value;

            if (int.TryParse(value, out int numericVal))
            {
                switch (numericVal)
                {
                    case 1: return "F";
                    case 2: return "M";
                    case 3: return "NO DEFINIDO";
                }
            }
            return value;
        }


        private void valErrorType(ErrorDataQuality existingItem, ErrorDataQuality item_val)
        {
            if (string.IsNullOrWhiteSpace(item_val.SERROR_TYPE)) return;

            string newType = item_val.SERROR_TYPE.Trim();
            string current = existingItem.SERROR_TYPE;

            if (string.IsNullOrEmpty(current))
            {
                existingItem.SERROR_TYPE = newType;
                return;
            }

            if (current.IndexOf(newType, StringComparison.OrdinalIgnoreCase) < 0)
            {
                existingItem.SERROR_TYPE = $"{current} / {newType}";
            }
        }

        public void valMensajeError(ErrorDataQuality existingItem, ErrorDataQuality item_val)
        {
            string nuevo = item_val.SERROR_MESSAGE?.Trim();
            if (string.IsNullOrEmpty(nuevo)) return;

            if (string.IsNullOrEmpty(existingItem.SERROR_MESSAGE))
            {
                existingItem.SERROR_MESSAGE = nuevo;
                return;
            }

            if (existingItem.SERROR_MESSAGE.IndexOf(nuevo, StringComparison.OrdinalIgnoreCase) < 0)
            {
                existingItem.SERROR_MESSAGE += "\n" + nuevo;
            }
        }


        public ErrorCode getValidacionPerfil(obtValidacionPerfil data)
        {
            ErrorCode response = new ErrorCode();
            List<OracleParameter> parameter = new List<OracleParameter>();
            string storedProcedureName = ProcedureName.pkg_Poliza + ".SP_GET_VAL_PERFIL";
            OracleDataReader odr = null;

            try
            {
                //INPUT
                parameter.Add(new OracleParameter("P_PROFILE", OracleDbType.Int32, data.perfil, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NBRANCH", OracleDbType.Int32, data.ramo, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_STYPE", OracleDbType.Varchar2, data.tipo, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NID_COTIZACION", OracleDbType.Int32, data.nid_cotizacion, ParameterDirection.Input));

                //OUTPUT
                OracleParameter P_COD_ERR = new OracleParameter("P_COD_ERR", OracleDbType.Int32, response.P_COD_ERR, ParameterDirection.Output);
                OracleParameter P_MESSAGE = new OracleParameter("P_MESSAGE", OracleDbType.Varchar2, response.P_MESSAGE, ParameterDirection.Output);
                OracleParameter P_ORDER = new OracleParameter("P_ORDER", OracleDbType.Int32, response.P_ORDER, ParameterDirection.Output);

                P_COD_ERR.Size = 9000;
                P_MESSAGE.Size = 9000;
                P_ORDER.Size = 9000;

                parameter.Add(P_COD_ERR);
                parameter.Add(P_MESSAGE);
                parameter.Add(P_ORDER);

                odr = (OracleDataReader)this.ExecuteByStoredProcedureVT(storedProcedureName, parameter);

                response.P_COD_ERR = int.TryParse(P_COD_ERR?.Value?.ToString(), out var cod) ? cod : 0;
                response.P_MESSAGE = P_MESSAGE.Value.ToString();
                response.P_ORDER = int.TryParse(P_ORDER?.Value?.ToString(), out var flag) ? flag : 0;
            }
            catch (Exception ex)
            {
                response.P_ORDER = 0;
                response.P_COD_ERR = 1;
                response.P_MESSAGE = ex.ToString();
                LogControl.save("getValidacionPerfil", ex.ToString(), "3");
            }
            finally
            {
                ELog.CloseConnection(odr);
            }

            return response;
        }
        //INI- CREA MOVIMIENTO DE APROBACION VL--
        public SalidadPolizaEmit insertarAprobCotiza(PolicyTransactionSaveBM data, int P_ESTADO, string P_NMOTIVO)
        {
            var response = new SalidadPolizaEmit();
            List<OracleParameter> parameter = new List<OracleParameter>();
            string storedProcedureName = ProcedureName.pkg_Cotizacion + ".INS_COTIZA_HIS";
            OracleDataReader odr = null;

            try
            {
                parameter.Add(new OracleParameter("P_NID_COTIZACION", OracleDbType.Int32, data.P_NID_COTIZACION, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_ESTADO", OracleDbType.Int32, P_ESTADO, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NMOTIVO", OracleDbType.Int32, P_NMOTIVO, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NUSERCODE", OracleDbType.Int32, data.P_NUSERCODE, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_SCOMMENT", OracleDbType.Varchar2, data.P_SCOMMENT, ParameterDirection.Input));

                parameter.Add(new OracleParameter("P_SRUTA", OracleDbType.Varchar2, data.P_SRUTA, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NPRODUCT", OracleDbType.Int32, data.P_NPRODUCTO, ParameterDirection.Input));
                //parameter.Add(new OracleParameter("P_NBRANCH", OracleDbType.Int32, data.P_NBRANCH, ParameterDirection.Input));

                parameter.Add(new OracleParameter("P_NGLOSS_COT", OracleDbType.Int32, null, ParameterDirection.Input)); // Mejora SCTR
                parameter.Add(new OracleParameter("P_SGLOSS_COT", OracleDbType.Varchar2, null, ParameterDirection.Input)); // Mejora SCTR
                                                                                                                           //OUTPUT
                OracleParameter P_COD_ESTADO = new OracleParameter("P_COD_ESTADO", OracleDbType.Int32, null, ParameterDirection.Output);
                OracleParameter P_MENSAJE = new OracleParameter("P_MENSAJE", OracleDbType.Varchar2, null, ParameterDirection.Output);
                OracleParameter P_DDATEAPROB = new OracleParameter("P_DDATEAPROB", OracleDbType.Date, DBNull.Value, ParameterDirection.Output);

                P_MENSAJE.Size = 4000;
                parameter.Add(P_COD_ESTADO);
                parameter.Add(P_MENSAJE);
                parameter.Add(P_DDATEAPROB);

                odr = (OracleDataReader)this.ExecuteByStoredProcedureVT(storedProcedureName, parameter);

                response.P_COD_ERR = Convert.ToInt32(P_COD_ESTADO.Value.ToString());
                response.P_MESSAGE = P_MENSAJE.Value.ToString();
            }
            catch (Exception ex)
            {
                response.P_COD_ERR = 3;
                response.P_MESSAGE = ex.ToString();
                //LogControl.save("insertarHistorial", ex.ToString(), "3");
            }
            finally
            {
                ELog.CloseConnection(odr);
            }

            return response;
        }
        //FIN- CREA MOVIMIENTO DE APROBACION VL--
        public async Task<ErrorCode> getExistsCupon(string nid_proc)
        {
            var response = new ErrorCode();
            var sPackageName = ProcedureName.pkg_Poliza + ".SP_VAL_EXISTS_CUPON";
            List<OracleParameter> parameter = new List<OracleParameter>();
            OracleDataReader odr = null;

            try
            {
                parameter.Add(new OracleParameter("P_NID_PROC", OracleDbType.Varchar2, nid_proc, ParameterDirection.Input));

                OracleParameter P_FLAG = new OracleParameter("P_FLAG", OracleDbType.Int32, ParameterDirection.Output);
                OracleParameter P_COD_ERR = new OracleParameter("P_COD_ERR", OracleDbType.Int32, ParameterDirection.Output);
                OracleParameter P_SMESSAGE = new OracleParameter("P_SMESSAGE", OracleDbType.Varchar2, 4000, null, ParameterDirection.Output);

                parameter.Add(P_FLAG);
                parameter.Add(P_COD_ERR);
                parameter.Add(P_SMESSAGE);

                odr = (OracleDataReader)this.ExecuteByStoredProcedureVT(sPackageName, parameter);

                response.P_ORDER = P_FLAG.Value != null ? Convert.ToInt32(P_FLAG.Value.ToString()) : 0;
                response.P_COD_ERR = P_COD_ERR.Value != null ? Convert.ToInt32(P_COD_ERR.Value.ToString()) : 0;
                response.P_MESSAGE = P_SMESSAGE.Value != null ? P_SMESSAGE.Value.ToString() : "";
            }
            catch (Exception ex)
            {
                response.P_COD_ERR = 1;
                response.P_MESSAGE = "Ocurrió un error al consultar la validación del cupón.";
                LogControl.save("getExistsCupon", ex.ToString(), "3");
            }
            finally
            {
                ELog.CloseConnection(odr);
            }

            return await Task.FromResult(response);
        }
        public async Task<CipInfoObj> GetInfoCip(string idProcess, string idProcess_EPS)
        {
            CipInfoObj respuesta = new CipInfoObj();
            List<OracleParameter> parameter = new List<OracleParameter>();
            List<CipInfoData> lista = new List<CipInfoData>();
            OracleDataReader odr = null;

            string storedProcedureName = ProcedureName.pkg_EPS + ".SP_GET_INFO_CIP";

            try
            {
                // INPUT
                parameter.Add(new OracleParameter("P_NID_PROC_SCTR", OracleDbType.Varchar2, idProcess, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NID_PROC_EPS", OracleDbType.Varchar2, idProcess_EPS, ParameterDirection.Input));

                OracleParameter pNCode = new OracleParameter("P_NCODE", OracleDbType.Int32, ParameterDirection.Output);
                OracleParameter pSMessage = new OracleParameter("P_SMESSAGE", OracleDbType.Varchar2, 4000, "", ParameterDirection.Output);
                OracleParameter table = new OracleParameter("C_TABLE", OracleDbType.RefCursor, ParameterDirection.Output);

                parameter.Add(pNCode);
                parameter.Add(pSMessage);
                parameter.Add(table);

                odr = (OracleDataReader)this.ExecuteByStoredProcedureVT(storedProcedureName, parameter);

                while (odr.Read())
                {
                    CipInfoData item = new CipInfoData();

                    item.SLINK_PEN = odr["SLINK_PEN"] != DBNull.Value ? odr["SLINK_PEN"].ToString().Trim() : "";
                    item.SLINK_SAL = odr["SLINK_SAL"] != DBNull.Value ? odr["SLINK_SAL"].ToString().Trim() : "";

                    item.NIDPAYMENT_PEN = odr["NIDPAYMENT_PEN"] != DBNull.Value ? (long?)Convert.ToInt64(odr["NIDPAYMENT_PEN"].ToString().Trim()) : null;
                    item.NIDPAYMENT_SAL = odr["NIDPAYMENT_SAL"] != DBNull.Value ? (long?)Convert.ToInt64(odr["NIDPAYMENT_SAL"].ToString().Trim()) : null;

                    lista.Add(item);
                }

                respuesta.NCODE = pNCode.Value != DBNull.Value ? Convert.ToInt32(pNCode.Value.ToString()) : 0;
                respuesta.MESSAGE = pSMessage.Value != DBNull.Value ? pSMessage.Value.ToString() : "todo correcto";
                respuesta.DATA = lista;
            }
            catch (Exception ex)
            {
                respuesta.NCODE = 1;
                respuesta.MESSAGE = ex.ToString();
                respuesta.DATA = null;

                LogControl.save("GetInfoCip", $"Error en consulta CIP para NID_PROC_SCTR: {idProcess} => " + ex.ToString(), "3");
            }
            finally
            {
                ELog.CloseConnection(odr);
            }

            return respuesta;
        }

        public ValPolicy GetValFact(ValPolicy data)
        {

            ValPolicy response = new ValPolicy();
            List<OracleParameter> parameter = new List<OracleParameter>();
            string storedProcedureName = ProcedureName.pkg_ValidaReglas + ".SPS_VAL_FACT";
            OracleDataReader odr = null;

            try
            {
                parameter.Add(new OracleParameter("P_NPOLICY", OracleDbType.Varchar2, data.P_NPOLICY, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NBRANCH", OracleDbType.Varchar2, data.P_NBRANCH, ParameterDirection.Input));

                OracleParameter P_VAL = new OracleParameter("P_VAL", OracleDbType.Int32, response.P_VAL, ParameterDirection.Output);

                parameter.Add(P_VAL);
                odr = (OracleDataReader)this.ExecuteByStoredProcedureVT(storedProcedureName, parameter);

                response.P_VAL = Convert.ToInt32(P_VAL.Value.ToString());
            }
            catch (Exception ex)
            {
                LogControl.save("GetValFact", ex.ToString(), "3");
            }
            finally
            {
                ELog.CloseConnection(odr);
            }

            return response;
        }

        public string GetPolicyTransactionAllListExcel(PolicyTransactionAllSearchBM data)
        {
            var lista = this.GetPolicyTransactionAllList(data);

            if (lista == null || lista.Count == 0)
            {
                return string.Empty;
            }

            string templatePath = lista[0].NFLAG_EXTERNO == 1
                ? "D:/doc_templates/reportes/dev/Template_policy-ext.xlsx"
                : "D:/doc_templates/reportes/dev/Template_policy.xlsx";

            try
            {
                byte[] templateBytes = File.ReadAllBytes(templatePath);

                using var ms = new MemoryStream(templateBytes);
                using var wb = new XLWorkbook(ms);

                var ws = wb.Worksheet(1);

                ws.Cell("B2").Value = data.DINI;
                ws.Cell("B3").Value = data.DFIN;

                int rowIndex = 8;

                foreach (var item in lista)
                {
                    int colIndex = 1;

                    // ws.Cell(Fila, Columna).Value
                    ws.Cell(rowIndex, colIndex++).Value = item.SRAMO;
                    ws.Cell(rowIndex, colIndex++).Value = item.SPRODUCTO;
                    ws.Cell(rowIndex, colIndex++).Value = item.NPOLIZA;
                    ws.Cell(rowIndex, colIndex++).Value = item.SCOTIZACION;
                    ws.Cell(rowIndex, colIndex++).Value = item.SCONTRATANTE;
                    ws.Cell(rowIndex, colIndex++).Value = item.SBROKER;

                    if (item.NFLAG_EXTERNO == 0)
                    {
                        ws.Cell(rowIndex, colIndex++).Value = item.SDESCRIPT_SEG;
                    }

                    ws.Cell(rowIndex, colIndex++).Value = item.DFECHA_EMISION;
                    ws.Cell(rowIndex, colIndex++).Value = item.DINICIO_VIGENCIA;
                    ws.Cell(rowIndex, colIndex++).Value = item.DFIN_VIGENCIA;
                    ws.Cell(rowIndex, colIndex++).Value = item.DINICIO_VIGENCIA_ASEG;
                    ws.Cell(rowIndex, colIndex++).Value = item.DFIN_VIGENCIA_ASEG;

                    rowIndex++;
                }

                using var msOut = new MemoryStream();
                wb.SaveAs(msOut);

                return Convert.ToBase64String(msOut.ToArray());
            }
            catch (Exception ex)
            {
                LogControl.save("GetPolicyTransactionAllListExcel", ex.ToString(), "3");
                throw;
            }
        }

        public ResponseVM valBilling(ValBillingBM data)
        {
            List<OracleParameter> parameter = new List<OracleParameter>();
            ResponseVM result = new ResponseVM();
            string storedProcedureName = ProcedureName.pkg_ValidaReglas + ".SPS_VAL_GENERATE_FACT";
            OracleDataReader odr = null;

            try
            {
                //INPUT
                parameter.Add(new OracleParameter("P_NID_COTIZACION", OracleDbType.Int32, data.P_NID_COTIZACION, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NMOVEMENT", OracleDbType.Int32, data.P_NMOVEMENT, ParameterDirection.Input));

                //OUTPUT
                OracleParameter P_NCODE = new OracleParameter("P_NCODE", OracleDbType.Varchar2, result.P_NCODE, ParameterDirection.Output);
                OracleParameter P_SMESSAGE = new OracleParameter("P_SMESSAGE", OracleDbType.Varchar2, result.P_SMESSAGE, ParameterDirection.Output);

                P_NCODE.Size = 4000;
                P_SMESSAGE.Size = 4000;
                parameter.Add(P_NCODE);
                parameter.Add(P_SMESSAGE);

                odr = (OracleDataReader)this.ExecuteByStoredProcedureVT(storedProcedureName, parameter);

                result.P_NCODE = P_NCODE.Value.ToString();
                result.P_SMESSAGE = P_SMESSAGE.Value.ToString();
                //ELog.CloseConnection(odr);
            }
            catch (Exception ex)
            {
                result.P_NCODE = "1";
                result.P_SMESSAGE = ex.ToString();
                LogControl.save("valBilling", ex.ToString(), "3");
            }
            finally
            {
                ELog.CloseConnection(odr);
            }

            return result;
        }

        public InsuredPolicyResponse GetInsuredForTransactionPolicy(PolicyInsuredFilter _data)
        {
            var response = new InsuredPolicyResponse();
            response.inrureds = new List<InruredList>();

            Entities.PolicyModel.ViewModel.GenericPackageVM package = new Entities.PolicyModel.ViewModel.GenericPackageVM();
            List<OracleParameter> parameter = new List<OracleParameter>();

            string storedProcedureName = ProcedureName.pkg_Poliza + ".REA_INSURED_POLICY";
            OracleDataReader odr = null;

            try
            {
                //INPUT
                parameter.Add(new OracleParameter("P_NID_COTIZACION", OracleDbType.Int32, _data.NRO_COTIZACION, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NTYPE_TRANSACTION", OracleDbType.Int32, _data.NTYPE_TRANSAC, ParameterDirection.Input));
                parameter.Add(new OracleParameter("DFECHA_MOVIMIENTO", OracleDbType.Date, _data.DFECHA_MOVIMIENTO, ParameterDirection.Input));
                //OUTPU
                OracleParameter C_TABLE = new OracleParameter("C_TABLE", OracleDbType.RefCursor, ParameterDirection.Output);
                OracleParameter P_COD_ERR = new OracleParameter("P_NCODE", OracleDbType.Int32, ParameterDirection.Output);
                parameter.Add(C_TABLE);
                parameter.Add(P_COD_ERR);

                odr = (OracleDataReader)this.ExecuteByStoredProcedureVT(storedProcedureName, parameter);

                response.validation = Convert.ToString(P_COD_ERR.Value.ToString());

                if (response.validation == "0")
                {
                    while (odr.Read())
                    {
                        InruredList item = new InruredList();
                        item.nombres = odr["INSURED_NAME"].ToString();
                        item.nroDocumento = odr["SIDDOC"].ToString();
                        item.fechaNacimiento = odr["DBIRTHDAT"].ToString();
                        item.sclient = odr["SCLIENT"].ToString();
                        item.tipoDocumento = Convert.ToInt32(odr["NIDDOC_TYPE"].ToString());
                        item.nidProc = odr["NID_PROC"].ToString();
                        response.inrureds.Add(item);
                    }
                }

            }
            catch (Exception ex)
            {
                LogControl.save("GetInsuredForTransactionPolicy", ex.ToString(), "3");
                response = new InsuredPolicyResponse();
            }
            finally
            {
                ELog.CloseConnection(odr);
            }

            return response;
        }

        public ResponseVM UpdateInsuredPolicy(UpdateInsuredPolicy request)
        {
            ResponseVM response = new ResponseVM();
            List<OracleParameter> parameter = new List<OracleParameter>();
            string storeprocedure = ProcedureName.pkg_Poliza + ".UPD_INSURED_POLICY";

            DbConnection connection = ConnectionGet(enuTypeDataBase.OracleVTime);
            connection.Open();
            DbTransaction trx = connection.BeginTransaction();

            try
            {
                parameter.Add(new OracleParameter("P_NID_PROC", OracleDbType.Varchar2, request.nidProc, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_SCLIENT", OracleDbType.Varchar2, request.sclient, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_SCLIENT_NEW", OracleDbType.Varchar2, request.updateSclient, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_SIDDOC", OracleDbType.Varchar2, request.nroDoc, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NIDDOC_TYPE", OracleDbType.Int32, Convert.ToInt32(request.typeDoc), ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NPOLICY", OracleDbType.Double, request.npolicy, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NIDHEADERPROC", OracleDbType.Int64, request.nidheaderproc, ParameterDirection.Input));

                OracleParameter P_COD_ERR = new OracleParameter("P_NCODE", OracleDbType.Int32, ParameterDirection.Output);
                OracleParameter P_MESSAGE = new OracleParameter("P_MESSAGE", OracleDbType.Varchar2, ParameterDirection.Output);

                P_COD_ERR.Size = 9000;
                P_MESSAGE.Size = 9000;

                parameter.Add(P_COD_ERR);
                parameter.Add(P_MESSAGE);

                this.ExecuteByStoredProcedureVT_TRX(storeprocedure, parameter, connection, trx);

                response.P_NCODE = Convert.ToString(P_COD_ERR.Value.ToString());
                response.P_SMESSAGE = Convert.ToString(P_MESSAGE.Value.ToString());
            }
            catch (Exception ex)
            {
                response.P_NCODE = "1";
                response.P_SMESSAGE = ex.ToString();
                LogControl.save("UPD_INSURED_POLICY", ex.ToString(), "3");
            }
            finally
            {
                if (response.P_NCODE == "0")
                {
                    trx.Commit();
                }
                else
                {
                    if (trx.Connection != null) trx.Rollback();
                }

                if (trx.Connection != null) trx.Dispose();
                ELog.CloseConnection(connection);
            }
            return response;
        }
    }
}
