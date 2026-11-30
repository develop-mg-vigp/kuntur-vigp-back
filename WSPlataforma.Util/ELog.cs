using Microsoft.AspNetCore.Http;
using Oracle.ManagedDataAccess.Client;
using Serilog.Context;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Xml.Linq;

namespace WSPlataforma.Util
{
    public class ELog
    {
        public static string obtainConfig(string value)
        {
            if (string.IsNullOrWhiteSpace(value)) return string.Empty;

            try
            {
                string filePath = Path.Combine(AppContext.BaseDirectory, "appConfig.xml");
                if (!File.Exists(filePath))
                {
                    filePath = Path.Combine(Directory.GetCurrentDirectory(), "appConfig.xml");
                }

                if (!File.Exists(filePath))
                {
                    Console.WriteLine($"[ELog.obtainConfig] ERROR CRÍTICO: No se encontró 'appConfig.xml' en ninguna ruta.");
                    return string.Empty;
                }

                var doc = XDocument.Load(filePath);
                var element = doc.Descendants()
                    .FirstOrDefault(x => x.Name.LocalName.Equals("add", StringComparison.OrdinalIgnoreCase) &&
                                         string.Equals(x.Attribute("key")?.Value, value, StringComparison.OrdinalIgnoreCase));

                if (element != null && element.Attribute("value") != null)
                {
                    return element.Attribute("value").Value.Trim();
                }

                Console.WriteLine($"[ELog.obtainConfig] ADVERTENCIA: La clave '{value}' no existe en appConfig.xml");
                return string.Empty;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ELog.obtainConfig] Excepción leyendo '{value}': {ex.Message}");
                return string.Empty;
            }
        }

        public static string generarCodigo(object usuario, string different = "")
        {
            var result = string.Empty;

            try
            {
                StringBuilder token = new StringBuilder();
                const string alfabeto = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ1234567890";
                Random rnd = new Random();

                for (int i = 0; i < 8; i++)
                {
                    int indice = rnd.Next(alfabeto.Length);
                    token.Append(alfabeto[indice]);
                }

                result = (different + usuario.ToString() + token.ToString() + DateTime.Now.ToString("yyyyMMddHHmmss")).PadLeft(30, '0');
            }
            catch (Exception ex)
            {
                LogControl.save("generarCodigo", ex.ToString(), "3");
            }

            return result;
        }

        public static void CloseConnection(OracleDataReader dataConnection)
        {
            if (dataConnection != null)
            {
                dataConnection.Close();
                dataConnection.Dispose();
            }
        }

        public static void CloseConnection(DbConnection dataConnection)
        {
            if (dataConnection != null)
            {
                if (dataConnection.State == ConnectionState.Open)
                {
                    dataConnection.Close();
                    //dataConnection.Dispose();
                }
            }
        }

    }

    public class Interconnection : ConnectionBase
    {

        public DbDataReader excecuteProcedure(string nameStore,
                IEnumerable<DbParameter> parameters = null,
                enuTypeDataBase typeDataBase = enuTypeDataBase.OracleVTime,
                enuTypeExecute typeExecute = enuTypeExecute.ExecuteReader)
        {
            return this.ExecuteByStoredProcedureVT(nameStore, parameters, typeDataBase, typeExecute);
        }
    }
    public class LogControl
    {
        private static readonly object _lockObj = new();

        /// <summary>
        /// Se guarda log de forma detallada, 
        /// se coloca el campo de tipo log con el fin de tener detalle de este (1: seguimiento (Comentarios) / 2: json (request / response) / 3: error)
        /// </summary>
        public static void save(string method, string message, string typeLog, string provider = "PD")
        {
            try
            {
                typeLog = typeLog == "1" ? "2" : typeLog;
                string fecha = DateTime.Now.ToString("yyyyMMdd");
                string hora = DateTime.Now.ToString("HH:mm:ss:ffff");

                string pathMain = provider == "PDFRONTEND"
                    ? ELog.obtainConfig("logPathFrontend")
                    : ELog.obtainConfig("pathMain" + typeLog);

                if (string.IsNullOrWhiteSpace(pathMain))
                {
                    pathMain = ELog.obtainConfig("pathMain");
                }

                if (string.IsNullOrWhiteSpace(pathMain))
                {
                    Console.WriteLine($"[LogControl.save] CANCELADO: 'pathMain{typeLog}' devolvió vacío para el método '{method}'.");
                    return;
                }

                pathMain = pathMain.Trim().Replace('/', Path.DirectorySeparatorChar);
                string directoryPath = Path.Combine(pathMain, fecha);

                if (!Directory.Exists(directoryPath))
                {
                    Directory.CreateDirectory(directoryPath);
                }

                provider = string.IsNullOrEmpty(provider) ? "PD" : provider;
                string providerSuffix = ELog.obtainConfig("provider" + provider);
                string fileName = $"{method}{providerSuffix}.txt";
                string fullPath = Path.Combine(directoryPath, fileName);

                string contenido = $"{method} - {hora}\r\n{message}\r\n=====================================================================================\r\n";

                lock (_lockObj)
                {
                    using var stream = new FileStream(fullPath, FileMode.Append, FileAccess.Write, FileShare.ReadWrite);
                    using var writer = new StreamWriter(stream, Encoding.UTF8);
                    writer.Write(contenido);
                }
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"[LogControl.save ERROR EN DISCO] Fallo al escribir en '{method}': {ex.Message}");
            }
        }

        public static void SaveMonitor(
          string level,
          string message,
          string exception = null,
          long? entityId = null,
          int? jobId = null,
          string job = null,
          int? apiCodeId = null,
          string api = null,
          string procedure = null
        )
        {
            string storeProcedure = "MONITORPKG.INSERT_LOG_SP";
            OracleDataReader odr = null;
            List<OracleParameter> parameters = new List<OracleParameter>();

            Interconnection connection = new Interconnection();

            try
            {
                parameters.Add(new OracleParameter("P_NID_ENTITY", OracleDbType.Int64, entityId, ParameterDirection.Input));
                parameters.Add(new OracleParameter("P_NID_JOB", OracleDbType.Int32, jobId, ParameterDirection.Input));
                parameters.Add(new OracleParameter("P_SJOB", OracleDbType.Varchar2, job, ParameterDirection.Input));
                parameters.Add(new OracleParameter("P_NID_API_CODE", OracleDbType.Int32, apiCodeId, ParameterDirection.Input));
                parameters.Add(new OracleParameter("P_SAPI", OracleDbType.Varchar2, api, ParameterDirection.Input));
                parameters.Add(new OracleParameter("P_SPROCEDURE", OracleDbType.Varchar2, procedure, ParameterDirection.Input));
                parameters.Add(new OracleParameter("P_SEXCEPTION_LEVEL", OracleDbType.Varchar2, level, ParameterDirection.Input));
                parameters.Add(new OracleParameter("P_SMESSAGE", OracleDbType.Varchar2, message, ParameterDirection.Input));
                parameters.Add(new OracleParameter("P_SSTACKTRACE", OracleDbType.Varchar2, exception, ParameterDirection.Input));


                odr = (OracleDataReader)connection.excecuteProcedure(storeProcedure, parameters);

            }
            catch (Exception)
            {
                throw;
            }
            finally
            {
                ELog.CloseConnection(odr);
            }
        }

        public static int GetApiCode()
        {
            string storeProcedure = "MONITORPKG.GET_MAX_API_CODE_MNTR";
            int apiCodeId = 0;
            OracleDataReader odr = null;
            List<OracleParameter> parameters = new List<OracleParameter>();
            Interconnection connection = new Interconnection();

            try
            {
                OracleParameter P_MAX_API_CODE = new OracleParameter("P_MAX_API_CODE", OracleDbType.Int64, apiCodeId, ParameterDirection.Output);
                parameters.Add(P_MAX_API_CODE);

                odr = (OracleDataReader)connection.excecuteProcedure(storeProcedure, parameters);

                apiCodeId = Convert.ToInt32(P_MAX_API_CODE.Value.ToString()) + 1;

            }
            catch (Exception)
            {
                throw;
            }
            finally
            {
                ELog.CloseConnection(odr);
            }
            return apiCodeId;
        }
    }

    public class Generic
    {
        public static double ToDoubleSafe(object value)
        {
            return double.TryParse(
                value?.ToString(),
                NumberStyles.Any,
                CultureInfo.InvariantCulture,
                out var result)
                ? result
                : 0;
        }

        public static DateTime? ValidFormatDate(string texto)
        {
            try
            {
                return Convert.ToDateTime(texto);
            }
            catch (Exception)
            {
                try
                {
                    return DateTime.ParseExact(texto, "yyyyMMdd", CultureInfo.InvariantCulture);
                }
                catch (Exception)
                {
                    return null;
                }

            }
        }


        public string GetParamConfig(string param)
        {
            string result = string.Empty;

            using (OracleConnection cn = new OracleConnection(AppConfigHelper.GetConnectionString("cnxStringOracleTIMEP")))
            {
                using (OracleCommand cmd = new OracleCommand())
                {
                    try
                    {
                        OracleDataReader dr;

                        cmd.Connection = cn;
                        cmd.CommandText = "SP_REA_PARAM_CONFIG";
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.Parameters.Add(new OracleParameter("P_STYPE", OracleDbType.Varchar2, param, ParameterDirection.Input));
                        var P_SDATA = new OracleParameter("P_SDATA", OracleDbType.Varchar2, null, ParameterDirection.Output);
                        P_SDATA.Size = 100;
                        cmd.Parameters.Add(P_SDATA);

                        cn.Open();
                        dr = cmd.ExecuteReader(CommandBehavior.CloseConnection);
                        result = P_SDATA.Value.ToString();
                        dr.Close();
                    }
                    catch (Exception ex)
                    {
                        result = string.Empty;
                        LogControl.save("GetParamConfig", ex.ToString(), "3");
                    }
                    finally
                    {
                        if (cn.State == ConnectionState.Open) cn.Close();
                    }
                }
            }

            return result;
        }
    }

    public class ValFiles
    {
        public static void ValidateFileFormatsOrThrow(List<IFormFile> files)
        {
            var maxSizeIMG = new Generic().GetParamConfig("SIZE_IMG");
            var maxSizeDOC = new Generic().GetParamConfig("SIZE_DOC");

            long maxImgBytes = MbToBytesOrDefault(maxSizeIMG, defaultMb: 1);
            long maxDocBytes = MbToBytesOrDefault(maxSizeDOC, defaultMb: 1);

            if (files == null || files.Count == 0)
            {
                return;
            }

            foreach (var file in files)
            {
                if (file == null)
                {
                    throw new FileValidationException("Archivo inválido.");
                }

                var fileName = Path.GetFileName(file.FileName);
                var extension = Path.GetExtension(fileName);

                if (string.IsNullOrWhiteSpace(extension) || !AllowedExtensions.Contains(extension))
                {
                    throw new FileValidationException($"Formato de archivo no permitido: {extension}");
                }

                long sizeBytes = file.Length;

                if (ImageExtensions.Contains(extension))
                {
                    if (sizeBytes > maxImgBytes)
                        throw new FileValidationException(
                            $"Imagen demasiado pesada. Máximo permitido: {BytesToMb(maxImgBytes)} MB. " +
                            $"Archivo: {fileName} ({BytesToMb(sizeBytes)} MB)."
                        );
                }
                else if (DocumentExtensions.Contains(extension))
                {
                    if (sizeBytes > maxDocBytes)
                        throw new FileValidationException(
                            $"Documento demasiado pesado. Máximo permitido: {BytesToMb(maxDocBytes)} MB. " +
                            $"Archivo: {fileName} ({BytesToMb(sizeBytes)} MB)."
                        );
                }
                else
                {
                    // Si está en AllowedExtensions pero no está clasificado arriba (por si agregas más luego)
                    throw new FileValidationException($"No se pudo clasificar el tipo de archivo: {extension}");
                }
            }
        }

        private static long MbToBytesOrDefault(string mbValue, int defaultMb)
        {
            if (!decimal.TryParse((mbValue ?? "").Trim(), NumberStyles.Number, CultureInfo.InvariantCulture, out var mb))
            {
                decimal.TryParse((mbValue ?? "").Trim(), NumberStyles.Number, CultureInfo.CurrentCulture, out mb);
            }

            if (mb <= 0)
            {
                mb = defaultMb;
            }
            ;

            return (long)(mb * 1024m * 1024m);
        }

        private static string BytesToMb(long bytes)
        {
            decimal mb = bytes / (1024m * 1024m);
            return Math.Round(mb, 2).ToString(CultureInfo.InvariantCulture);
        }

        public static readonly HashSet<string> AllowedExtensions =
            new HashSet<string>(StringComparer.OrdinalIgnoreCase)
            {
            ".pdf", ".png", ".bmp", ".tif", ".tiff",
            ".jpeg", ".jpg", ".doc", ".docx", ".xls", ".xlsx"
            };

        private static readonly HashSet<string> ImageExtensions =
            new HashSet<string>(StringComparer.OrdinalIgnoreCase)
            {
            ".png", ".bmp", ".tif", ".tiff", ".jpeg", ".jpg"
            };

        private static readonly HashSet<string> DocumentExtensions =
            new HashSet<string>(StringComparer.OrdinalIgnoreCase)
            {
            ".pdf", ".doc", ".docx", ".xls", ".xlsx"
            };
    }


    public sealed class ProcedureName
    {
        private ProcedureName() { }

        #region Se colocan los PKG que usamos
        public static readonly string pkg_SendEmail = "PKG_PV_SEND_MAIL";
        public static readonly string pkg_DocumentosSCTR = "PKG_PV_DOCUMENTOS";
        public static readonly string pkg_IntegraSCTR = "PKG_INTEGRA_SCTR_MPE";
        public static readonly string pkg_ReportesSCTR = "PKG_PV_SCTR_REPORTES";
        // public static readonly string pkg_ReportesSCTR = "PKG_PV_SCTR_REPORTES_PRF"; // PERFILES 30/04/2024

        public static readonly string pkg_Condicionados = "PKG_PV_CONDICIONADOS"; // _RI ///////////////////////////////////////////////
        public static readonly string pkg_CargaMasiva = "PKG_PV_CARGA_MASIVA";
        public static readonly string pkg_CargaMasivaTrama = "PKG_CARGA_MASIVA_TRAMA";
        public static readonly string pkg_CargaMasivaPD = "PKG_CARGA_MASIVA_IMPRESION"; // _RI
        public static readonly string pkg_EstadoCuenta = "PKG_PV_EST_CUENTA";
        public static readonly string pkg_BrokerAgency = "PKG_PV_BROKERAGENCY";
        public static readonly string pkg_ReportesProd = "PKG_PV_REPORTES_PRODUCCION";
        public static readonly string pkg_PoliticasCredito = "PKG_PV_CREDIT_POLICIES";
        public static readonly string pkg_EstadoCobroCliente = "PKG_PV_CLIENT_RESTRIC";
        public static readonly string pkg_EstadoCiente = "PKG_PV_VAL_BLOCK_CLIENT";//"PKG_PV_VAL_BLOCK_CLIENT";
        public static readonly string pkg_Comision = "PKG_INSUPD_COMMISSION";
        public static readonly string pkg_Comision_VDP = "PKG_HIS_COMMISSION_VDP";
        public static readonly string pkg_SedesCliente = "PKG_PV_CONTRACTOR_LOCATION";
        public static readonly string pkg_ProcesoDemanda = "PKG_PV_PROC_DEMANDA";
        public static readonly string pkg_ConfigParametros = "PKG_PV_PARAM_SETTINGS";
        public static readonly string pkg_Cotizacion = "PKG_PV_COTIZACION";//"PKG_PV_COTIZACION"; // _RI

        public static readonly string pkg_EPS = "PKG_PV_TRAT_EPS";//"PKG_PV_TRAT_EPS"; // AVS - INTERCONEXION SABSA 
        public static readonly string pkg_Poliza = "PKG_PV_TRAT_POLICY";//"PKG_PV_TRAT_POLICY"; // _RI
        public static readonly string pkg_ReaDataAP = "PKG_REA_DATA_OF_AP"; // _RI
        public static readonly string pkg_ValidaReglas = "PKG_SCTR_VAL_REGLAS";//"PKG_SCTR_VAL_REGLAS";
        public static readonly string pkg_TecnicaSCTR = "PKG_MOVEMENT_TECNICASCTR"; //PAQUETE DE CREACION AVS
        public static readonly string pkg_ReportesPD = "PKG_PV_REPORTES"; // _RI
        public static readonly string pkg_MovementsVcfPD = "PKG_PD_CREDIT_MOVEMENTS";
        public static readonly string pkg_MovementsEndosoVcfPD = "PKG_MOVEMENTS_ENDOSO";
        public static readonly string pkg_ClientePrima = "PKG_PV_CONTRACTOR_PREMIUM";
        public static readonly string pkg_UserCanal = "PKG_PRO_USERS_PRODUCT";
        public static readonly string pkg_Authorization = "PKG_PV_AUTHORIZATION";

        public static readonly string pkg_ValidadorGenPD = "PKG_PD_VALIDACION_GEN"; // _RI ///////////////////////////////////////////////
        public static readonly string pkg_TableroControl = "PKG_REPORTES_TABLERO_CONTROL";
        public static readonly string pkg_TableroControlConsultas = "PKG_CONSULTAS_TABLERO_CONTROL";
        public static readonly string pkg_RegistroRapido = "PKG_PV_REGISTRO_RAPIDO";
        public static readonly string pkg_BDUCliente = "PKG_BDU_CLIENTE";
        public static readonly string pkg_GeneraTransac = "PKG_PD_GENERA_TRANSACCION";//"PKG_PD_GENERA_TRANSACCION"; // _RI
        public static readonly string pkg_PreliminarSCTR = "PKG_SCTR_PRELIMINARY";
        public static readonly string pkg_ReportesBrokerSCTR = "PKG_SCTR_REPORT_BROKER";
        public static readonly string pkg_MaintenanceComissDif = "PKG_COMMISSIONS_DIFF_CONFI";
        public static readonly string pkg_MaintenancePlanesAsist = "PKG_PLANES";
        public static readonly string pkg_MaintenancePlanesTasa = "PKG_TASAS_DESGRAVAMEN";//INI <RQ2024-57 - 03/04/2024>
        public static readonly string pkg_HORARIO_MIGRACION_NUBE = "PKG_HORARIO_MIGRACION_NUBE";//INI <RQ2024-57 - 03/04/2024>
        public static readonly string pkg_ReportesDetalleResumen = "PKG_REPORTE_DIN";//YVO|230313|reporte comisiones
        public static readonly string pkg_ReportesProviComisiones = "PKG_REPORT_PROVI_COMISIONES";
        public static readonly string pkg_ATP = "PKG_ATP";
        public static readonly string pkg_ErrorVDP = "PKG_ERROR_VDP";
        public static readonly string pkg_RebillPackage = "PKG_PV_REBILL";
        public static readonly string pkg_Tramites = "PKG_PV_TRAMITES";
        public static readonly string pkg_payment = "PKG_PV_PAYMENT";
        public static readonly string pkg_ReporteIndicadores = "PKG_PV_REPORTE_INDICADORES";
        public static readonly string pkg_Ecommerce = "PKG_ECOMMERCE";
        public static readonly string pkg_BDUClienteOtros = "PKG_BDU_CLIENTE_OTROS";
        public static readonly string pkg_Generales = "PKG_PD_GENERALES";
        public static readonly string pkg_ClientSGC = "PKG_SGC_CLIENT";
        public static readonly string pkg_CodeChannel = "PKG_SOAT_CODE_CHANNEL";
        public static readonly string pkg_paymentNC = "PKG_PAYMENT_NCRED"; //AVS PRY NC
        public static readonly string pkg_ReporteSucaveSCTR = "PKG_REPORTE_SUCAVE_SCTR";
        public static readonly string pkg_pv_otros_procesos = "PKG_PV_OTROS_PROCESOS"; // Anulación de CIP y otros
        public static readonly string pkg_pv_cov_weight = "PKG_PV_COVER_WEIGTH"; // Actualizacion de pesos x coberturas y nmodulec

        public static readonly string pkg_CtaXCobrar = "PKG_OI_CUENTAXCOBRAR"; // PAQUETE OI CUENTA POR COBRAR RENTAS VITALICIAS
        public static readonly string pkg_CargaMasivaTramaInmo = "PKG_IM_CARGA_MASIVA_TRAMA";
        public static readonly string pkg_inmobiliaryMaintenance = "PKG_IM_MANT_CLIENTE";
        public static readonly string pkg_inmobiliaryCierre = "PKG_IM_REPORTE_TABLERO_CONTROL";
        public static readonly string pkg_rentas = "PKG_PD_AUTOM_DEVO_RENTA";
        //<INI - 26/06/2025  | SERVICIO DE LISTADO DE POLIZAS POR FIN DE VIGENCIA RENTAS >
        public static readonly string pkg_rentas_auto = "PKG_PROV_AUTOM_DEVO_RENTA";
        public static readonly string pkg_rentas_report = "PKG_PD_REPORT_DEVO_RENTA";
        //<FIN - 26/06/2025  | SERVICIO DE LISTADO DE POLIZAS POR FIN DE VIGENCIA RENTAS >
        public static readonly string pkg_pv_qa_validaciones = "PKG_QA_VALIDACIONES"; // PAQUETE DE VALIDACIONES QA
        public static readonly string pkv_val_nc = "PKG_CONCI_DEV_REPORT";
        public static readonly string pkg_trama_CTL = "PKG_PD_TRAMA_CTL_PD";
        public static readonly string pkg_trama_CTL_Desactivado = "PKG_PD_TRAMA_CTL_PD_NEW";
        public static readonly string pkg_ValidaReglasSCTR = "PKG_PD_VALIDACION_SCTR";
        public static readonly string pkg_tramas_reglas = "PKG_PD_VAL_TRAMAS_PD";
        // VIGP - Vida Inversion Global Protecta
        public static readonly string pkg_Prospect = "PKG_PD_PROSPECTS"; // PROSPECTOS
        public static readonly string pkg_Scoring = "SCORINGPKG"; // PROSPECTOS
        public static readonly string pkg_quotation_process_vigp = "PKG_PD_PROCCES_QUOTATION_VIGP";
        public static readonly string pkg_pd_fsm_vigp = "PKG_PD_FSM_VIGP";
        // VIGP - Vida Inversion Global Protecta
        public static readonly string pkg_ReportIngresos = "PKG_PD_REPORT_GENERAL"; //DVP 24-07-2025
        public static readonly string pkg_susp_module = "PKG_PV_SUSPENSION_PROCESO";
        public static readonly string pkg_val_tramas = "PKG_PD_VAL_TRAMAS";
        //SVL-281
        public static readonly string pkg_UpdStatusQuotation_VL = "PKG_UPD_STATUS_QUOTATION_VL";
        public static readonly string pkg_pd_calculos = "PKG_PD_CALCULOS_PRIMA";
        public static readonly string pkg_pd_quotation_to_devmente = "PKG_PD_TECHNICAL_QUOTATION_REVIEW";
        //SVL-278
        public static readonly string pkg_rmv_vl = "PKG_PD_PROCESS_RMV_VL";

        #endregion

        #region  Se colocan los SP sueltos que usamos
        public static readonly string sp_DescargaTrama = "PRC_DESCARGA_TRAMA";
        public static readonly string sp_DescargaTramaSCTR = "PRC_DESCARGA_TRAMASCTR";
        public static readonly string sp_ReporteFactura = "PD_REPORTE_FACTURA";
        public static readonly string sp_CreaFactura = "CRE_FACTURA";
        public static readonly string sp_CancelarMovimiento = "DEL_MOVIMIENTO";
        public static readonly string sp_ValidaTramaSCTR_Activo = "PD_VAL_TRAMA_COT";
        public static readonly string sp_ValidaTramaSCTR_Desactivado = "PD_VAL_TRAMA_COT_OPT";
        public static readonly string sp_ValidaTramaSCTR_Cliente360 = "PD_VAL_TRAMA_COT_CLIENTE360";
        public static readonly string sp_ValidaTramaVL_Activo = "PD_VAL_TRAMA_COT_VL";
        public static readonly string sp_ValidaTramaVL_Desactivado = "PD_VAL_TRAMA_COT_VL_OPT";
        public static readonly string sp_ValidaTramaVL_Cliente360 = "PD_VAL_TRAMA_COT_VL_CLIENTE360";
        public static readonly string sp_ValidaTramaWebVL = "PD_VAL_TRAMA_COT_VL_WEB";
        public static readonly string sp_ValidaTramaEcommerceVL = "PD_VAL_TRAMA_COT_VL_ECOM";
        public static readonly string sp_ValidaTramaEcommerceVL_Cliente360 = "PD_VAL_TRAMA_COT_VL_ECOM_CLIENTE360";
        public static readonly string sp_ValidaTramaCovid = "PD_VAL_TRAMA_COVID";
        public static readonly string sp_ValidaTramaEndosoVL = "PD_VAL_TRAMA_COT_VL_ENDOSO";
        public static readonly string sp_VisualizadorProcesos = "PD_VISUALIZADOR_PROC";

        public static readonly string sp_AjusteEndoso = "PD_AJUSTE_ENDOSO";///////////////////////////////////////////////
        public static readonly string sp_AjusteEndosoAP = "PD_AJUSTE_ENDOSO_AP";

        public static readonly string sp_DetalleMontos = "PD_DET_REA_AMOUNT"; ///////////////////////////////////////////////

        public static readonly string sp_DetalleMontosCot = "PD_DET_AMOUNT_COT"; ///////////////////////////////////////////////
        public static readonly string sp_DetalleMontosCotWeb = "PD_DET_AMOUNT_COT_WEB";
        public static readonly string sp_DetalleMontosCotEndosos = "PD_DET_AMOUNT_COT_ENDOSO"; // ENDOSO TECNICA JTV 22022023

        public static readonly string sp_DetalleCotizacion = "PD_DET_COTIZACION";///////////////////////////////////////////////
        public static readonly string sp_DetalleCotizacionWeb = "PD_DET_COTIZACION_WEB";
        public static readonly string sp_DetalleCotizacionEndoso = "PD_DET_COTIZACION_ENDOSO"; ///////////////////////////////////////////////
        public static readonly string sp_LeerComision = "SP_REA_COMISION";
        public static readonly string sp_LeerCodProceso = "SP_REA_IDPROC";
        public static readonly string sp_LeerKeyPM = "SP_REA_SKEY";
        public static readonly string sp_ProcesarEmisionPM = "PROC_SCTR_MAS_EMI_POL";

        public static readonly string sp_LeerData = "PD_REA_DATA_SEND"; // _CC  ////////////////////////////////////////////////////
        public static readonly string sp_LeerData_PD = "PD_REA_DATA_SEND_GEN";
        public static readonly string sp_InfoCotCover = "PD_REA_COTIZACION_COVER";
        public static readonly string sp_ValidaUsuario = "SPS_VAL_COD_USUARIO";
        public static readonly string sp_InfoCotPoliza = "PD_REA_COTIZACION_BY_POLIZA";
        public static readonly string sp_RemuneracionExclusion = "PD_REM_EXC_AUT";
        public static readonly string sp_GenerarFechaFin = "PD_GEN_DNDURATION";
        public static readonly string sp_InsertarLog = "INS_TBL_PD_LOG_AUTH";
        public static readonly string sp_InsertarLogEvent = "INS_TBL_PD_EVENT_LOG";
        public static readonly string sp_PerfilUsuario = "REA_USER_PROFILE";
        public static readonly string sp_InfoTablaGenerica = "SP_REA_DATA_OF_TABLE";
        public static readonly string sp_EliminarProcessPayment = "SP_DEL_PROCESS_PAYMENT";
        public static readonly string sp_InsertarLog360 = "INS_LOG_CLIENT";
        public static readonly string sp_LeerPolizaEstado = "PD_REA_POL_ESTADO";
        public static readonly string sp_LeerValidacion = "SPS_GET_VALIDATION";
        public static readonly string sp_InsertValidacion = "SPS_INSERT_VALIDATION";
        public static readonly string sp_LeerClienteReniec = "REA_CLIENT_RENIEC";
        public static readonly string sp_LeerClienteClient = "REA_CLIENT";
        public static readonly string sp_UpdateReniec = "UPD_CLIENT_RENIEC";
        public static readonly string sp_FixPrimaCotiza = "SP_OBT_INFO_PRIMA_COTIZA";
        public static readonly string sp_updRemTramaEndoso = "PD_UPD_REM_TRAMA_ENDOSO";
        public static readonly string sp_ReporteCotizacion = "PD_REPORTE_COTIZACION";
        public static readonly string sp_ReaClientReniec = "SP_PD_REA_CLIENT_RENIEC";
        public static readonly string sp_ReaAseguradoTrama = "SP_REA_ASEG_TRAMA";
        public static readonly string sp_InsertDataEcommerce = "PD_INS_DATA_TRAMA_EC";
        public static readonly string sp_GetCodHeader = "PD_SEL_MAX_NIDHEADER";
        public static readonly string sp_GetCoverEC = "PD_REA_COVER_EC";
        public static readonly string sp_ValEstadoCotizacion = "SP_VAL_STATE_COT";
        public static readonly string sp_GenPremiumEstVG = "SP_GEN_PREMIUM_EST_VG";
        public static readonly string sp_GetIgv = "SP_GET_IGV_VALUE";
        public static readonly string sp_ValidarPendienteCIP = "SP_VALIDATE_CIP_PENDIENTE";
        //
        public static readonly string sp_ProcesasNewRango = "PD_PROCESA_NEW_RANGO";
        public static readonly string sp_UpdateDetalleRangos = "UPD_COTIZACION_DET_RANGO";
        public static readonly string sp_ProcesaCotizacionRango = "PD_PROCESA_DET_COTIZACION_BK";
        public static readonly string sp_ProcesaCotizacionCategoria = "PD_PROCESA_DET_COTIZACION_CAT";
        public static readonly string sp_ProcesaCotizacionCategoriaPonderada = "PD_PROCESA_DET_COTIZACION_CAT_MAT";
        public static readonly string sp_ValidaTipoCotizacion = "SP_VAL_TIPO_COT";
        public static readonly string sp_UpdateEstadoCotizador = "PD_UPDATE_ESTADO_COTIZADOR";
        public static readonly string sp_UpdateConsultaCotizacion = "SP_CONSULTA_COTIZACION";
        public static readonly string sp_ProcesaRangoEdadxAsociar = "PD_PROCESA_RANGO_X_ASOCIAR";
        public static readonly string pkg_reporte_asegurados = "PKG_REPORTE_ASEGURADOS";

        //ARJG 19/09/2022 
        public static readonly string sp_ValApigc = "SP_VALIDAR_API_GESTCLIE";
        public static readonly string sp_InsValError = "INS_LOG_GESTCLIE";
        public static readonly string sp_ConAsegApi = "SP_CONS_ASEG_API";
        public static readonly string sp_UpdateExlusion = "UPD_CARGA_EXCLUSION";
        public static readonly string sp_LeerComisionTramite = "SP_PD_REA_COMISION_VL_TRAMITE";
        public static readonly string sp_RelanzarDocumentos = "SP_RELANZAR_DOCUMENTOS";
        public static readonly string sp_Configuraciondcd = "SP_CONFIGURATION_DCD";
        public static readonly string sp_ValTramaApVg = "PD_VAL_TRAMA_COT_AP_VG"; //ED RENTA
        public static readonly string sp_pagoDirectoAPVG = "SP_GET_PAGO_DIRECTO"; //AVS - RENTAS
        public static readonly string sp_detailQuotation = "SP_GEN_DETAIL_INFO";
        public static readonly string sp_InsCargaSctr = "SP_PD_INS_CARGA_MAS_SCTR"; // JDD 
        public static readonly string sp_DelCargaSctrTMP = "SP_PD_DEL_CARGA_MAS_SCTR_TMP"; // JDD 
        public static readonly string sp_InsLogPremium = "SP_INS_LOG_PREMIUM";
        public static readonly string sp_InsCotizacionCover = "SP_INSERT_TBL_PD_COTIZACION_COVER";
        public static readonly string sp_InsCoverByModule = "SP_INSERT_SET_NCOVER_BY_MODULE";
        public static readonly string sp_getPrimaCupon = "SP_PD_GET_COUPON_PREMIUM";
        public static readonly string sp_ObtenerMontoCotMix = "SP_VAL_MONTO_COT_MIXTA";
        public static readonly string sp_RelanzarEPS = "SP_GET_RELANZAMIENTO_EPS";
        public static readonly string sp_FormatedCIP = "SP_GET_NORMALIZED_CIP";
        #endregion

        #region Se colocan las tablas que usamos
        public static readonly string tbl_CargaPD = "TBL_PD_CARGA_MAS_SCTR";
        public static readonly string tbl_CargaPD_TMP = "TBL_PD_CARGA_MAS_SCTR_TMP";
        public static readonly string tbl_CargaPD_Original = "TBL_PD_CARGA_MAS_SCTR_TRAMA";
        public static readonly string tbl_CotizacionCover = "TBL_PD_COTIZACION_COVER";
        public static readonly string tbl_CotizacionCoverPD = "DETAIL_COVER_COT_PD";
        public static readonly string tbl_CotizacionCoverSubPD = "DETAIL_COVER_EXT_COT_PD";
        public static readonly string tbl_CotizacionAsistencias = "TBL_PD_COTIZACION_COVER";
        public static readonly string tbl_CotizacionBeneficios = "TBL_PD_COTIZACION_COVER";
        public static readonly string tbl_CotizacionReglas = "TBL_PD_COTIZACION_REGLAS";
        public static readonly string tbl_CotizacionRecargos = "TBL_PD_COTIZACION_SURCHARGE";
        public static readonly string tbl_CotizacionExclusiones = "TBL_PD_COTIZACION_EXCLUSIONS";
        public static readonly string tbl_ComisionesXAnio = "TBL_PD_COMMISSIONS_X_YEAR";

        public static readonly string pkg_NoteCreditSCTR = "PKG_SCTR_CREDITNOTE2_0015";
        public static readonly string pkg_Devoluciones = "PKG_CONCI_DEV";
        public static readonly string pkg_Devoluciones_tesoreria = "PKG_CONCI_DEV_EXA";
        public static readonly string sp_GeneraTransac = "PKG_PD_GENERA_TRANSACCION";
        public static readonly string tbl_CargaReceiptReport = "TBL_PD_RECEIPT_REPORT_VL";
        #endregion

        //Inicio Rosa Angelica
        #region Se colocan las tablas y procedure que se van a usar para carga masiva - VIDA GRUPO 
        public static readonly string tbl_CargaMasivaRecargos = "TBL_PD_CARGA_GRUPO_RISK_V2";
        public static readonly string tbl_CargaMasivaRecargos_Original = "TBL_PD_CARGA_MAS_SCTR_TRAMA";
        //public static readonly string pkg_obtener_recargos = "PKG_PD_VALIDACION_GEN_ANGELICA";
        public static readonly string sp_ValidaTramaVG = "PKG_VALIDACION_TRAMA_RECARGOS.PD_VAL_TRAMA";
        public static readonly string sp_Ins_TramaVG = "PKG_VALIDACION_TRAMA_RECARGOS.INS_TRAMA";
        #endregion
        //Fin Rosa Angelica
    }
}
