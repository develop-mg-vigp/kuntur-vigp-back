using Oracle.ManagedDataAccess.Client;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using WSPlataforma.Entities.PerfilamientoModel.BindingModel;
using WSPlataforma.Entities.PerfilamientoModel.ViewModel;
using WSPlataforma.Entities.QuotationModel.ViewModel;
using WSPlataforma.Entities.SharedModel.BindingModel;
using WSPlataforma.Entities.SharedModel.ViewModel;
using WSPlataforma.Entities.WorksModel.BindingModel;
using WSPlataforma.Util;

namespace WSPlataforma.DA.VidaInversion
{
    /// <summary>
    /// Scoring, perfilamiento y datos PEP de la cotización VIGP (declaración, familiares, parientes y trabajos).
    /// Origen: shared-kuntur-backend/WSPlataforma.DA/QuotationDA.cs (paquetes PKG_PD_PROCCES_QUOTATION_VIGP,
    /// SCORINGPKG y PKG_PD_PROSPECTS).
    /// </summary>
    /// <remarks>
    /// Paridad con el legado: mismos SPs, parámetros (Oracle enlaza por posición: no cambiar el orden), tipos y
    /// manejo de errores (las consultas se tragan la excepción y devuelven la lista vacía; las grabaciones devuelven
    /// código 1 con el detalle). No se reutilizan RequestScoring/InsPerfilamiento del QuotationDA compartido de este
    /// repo porque usan cnxStringOracleTIMEP (= DBNCVL, base equivocada).
    /// </remarks>
    public class VigpScoringDA : VidaInversionDABase
    {
        private readonly WebServiceUtil _webServiceUtil = new WebServiceUtil();

        /// <summary>
        /// Opciones para el JSON que se manda a los SPs POST_WORKS / POST_FAMILY_PEP / POST_RELATIVE_PEP.
        /// El legado usaba Newtonsoft, que escribe las propiedades nulas ("P_SCLIENT": null); JsonHelper las omite,
        /// así que aquí se fuerzan para que el SP reciba el mismo conjunto de claves.
        /// </summary>
        private static readonly JsonSerializerOptions SpJsonOptions = new JsonSerializerOptions(JsonHelper.DefaultOptions)
        {
            DefaultIgnoreCondition = JsonIgnoreCondition.Never
        };

        // =====================================================================
        // Scoring y perfilamiento
        // =====================================================================

        /// <summary>
        /// Calcula el score de la cotización con el servicio externo (clave CalculateScoreVIGP, GET con token del tarifario)
        /// y, si responde bien, lo graba en la cotización. SP SCORINGPKG.SP_UPDATE_QUOTE_SCORE.
        /// </summary>
        /// <remarks>
        /// Ojo: aunque el endpoint es GET, ESCRIBE en BD (actualiza el score). Paridad: cualquier excepción responde
        /// IsSuccess = false con "Ocurrió algo inesperado" (incluido Data nulo en una respuesta del servicio).
        /// </remarks>
        public async Task<InsertScoringVm> InsertCalculatedScoring(int quoteId, int typeClient)
        {
            LogControl.save("InsertCalculatedScoring", $"quoteId: {quoteId} | typeClient: {typeClient}", "1");
            string spName = ProcedureName.pkg_Scoring + ".SP_UPDATE_QUOTE_SCORE";
            var parameters = new List<OracleParameter>();
            OracleDataReader odr = null;
            var response = new InsertScoringVm();

            try
            {
                if (quoteId == 0)
                {
                    response.Message = "Falta indicar el id de la cotizacion";
                    response.IsSuccess = false;
                    return response;
                }

                if (typeClient != 1 && typeClient != 2)
                {
                    response.Message = "El tipo de cliente no es valido";
                    response.IsSuccess = false;
                    return response;
                }

                string url = string.Format(ELog.obtainConfig("CalculateScoreVIGP"), quoteId, typeClient);
                LogControl.save("InsertCalculatedScoring", $"calculate scoring url: {url}", "1");

                // GET (type_service = 1)
                string serviceResponse = await _webServiceUtil.InvocarTarifario(url, null, 1);
                LogControl.save("InsertCalculatedScoring", $"string Response: {serviceResponse}", "1");

                var parsedRes = JsonHelper.Deserialize<InsertScoringVm>(serviceResponse);
                if (parsedRes == null)
                {
                    response.Message = "Error al obtener el score";
                    response.IsSuccess = false;
                    return response;
                }

                response.Data = parsedRes.Data;
                // Paridad: si Data viene nulo, esta línea lanza y se responde "Ocurrió algo inesperado" (igual que el legado).
                LogControl.save("InsertCalculatedScoring", $"data Response score: {parsedRes.Data.nScore}", "1");

                if (parsedRes.IsSuccess)
                {
                    double score = response.Data.nScore;
                    LogControl.save("InsertCalculatedScoring", $"Inside success: {score}", "1");

                    parameters.Add(new OracleParameter("P_NSCORE", OracleDbType.Double, score, ParameterDirection.Input));
                    parameters.Add(new OracleParameter("P_NTYPE_CLIENT", OracleDbType.Int32, typeClient, ParameterDirection.Input));
                    parameters.Add(new OracleParameter("P_NID_COTIZACION", OracleDbType.Int32, quoteId, ParameterDirection.Input));
                    odr = (OracleDataReader)ExecuteVigp(spName, parameters);
                }
                else
                {
                    response.Message = parsedRes.Message;
                    response.IsSuccess = false;
                    return response;
                }
            }
            catch (Exception ex)
            {
                // El legado no registraba la excepción; se agrega el log para diagnóstico (la respuesta no cambia).
                LogControl.save("InsertCalculatedScoring", ex.ToString(), "3");
                response.Message = "Ocurrió algo inesperado";
                response.IsSuccess = false;
            }
            finally { ELog.CloseConnection(odr); }

            return response;
        }

        /// <summary>Calificación (texto) que corresponde al score. SP SCORINGPKG.SP_GET_QUALIFICATION_SCORING.</summary>
        /// <remarks>Paridad: si el SP devuelve la calificación nula, data queda en "null" (OracleString.ToString()).</remarks>
        public GetScoringQualificationVm GetScoringQualification(GetScoringQualificationBM data)
        {
            LogControl.save("GetScoringQualification", $"score: {data.P_NSCORE}", "1");
            LogControl.save("GetScoringQualification", $"quoteId: {data.P_NID_COTIZACION}", "1");
            LogControl.save("GetScoringQualification", $"clientType: {data.P_NTYPE_CLIENT}", "1");

            OracleDataReader odr = null;
            var response = new GetScoringQualificationVm();
            var P_QUALIFICATION = new OracleParameter("P_QUALIFICATION", OracleDbType.Varchar2, 30, null, ParameterDirection.Output);
            var parameters = new List<OracleParameter>
            {
                new OracleParameter("P_NSCORE", OracleDbType.Double, data.P_NSCORE, ParameterDirection.Input),
                new OracleParameter("P_NTYPE_CLIENT", OracleDbType.Char, data.P_NTYPE_CLIENT, ParameterDirection.Input),
                new OracleParameter("P_NID_COTIZATION", OracleDbType.Int32, data.P_NID_COTIZACION, ParameterDirection.Input),
                P_QUALIFICATION
            };

            try
            {
                odr = (OracleDataReader)ExecuteVigp(ProcedureName.pkg_Scoring + ".SP_GET_QUALIFICATION_SCORING", parameters);
                response.data = P_QUALIFICATION.Value.ToString();
            }
            catch (Exception ex)
            {
                LogControl.save("GetScoringQualification", ex.ToString(), "3");
                response.message = "Ocurrió algo inesperado";
                response.isSuccess = false;
            }
            finally { ELog.CloseConnection(odr); }

            return response;
        }

        /// <summary>
        /// Resultado del perfilamiento: con P_NID_COTIZACION lee las respuestas guardadas; con P_NID_COTIZACION = 0 calcula
        /// la descripción para el puntaje P_SCORING. SP PKG_PD_PROCCES_QUOTATION_VIGP.GET_SCORING_PERFILAMIENTO_RESPONSE.
        /// </summary>
        /// <remarks>P_COD_ERR: 0 = OK, 2 = sin datos (el front lo trata como "se puede registrar"), 1 = error.</remarks>
        public PerfilamientoVM RequestScoring(PerfilamientoBM data)
        {
            var result = new PerfilamientoVM();
            var items = new List<PefilamietoItemVM>();
            OracleDataReader odr = null;

            var P_NCODE = new OracleParameter("P_NCODE", OracleDbType.Int32, ParameterDirection.Output) { Size = 9000 };
            var P_SUM_SCORING = new OracleParameter("P_SUM_SCORING", OracleDbType.Varchar2, ParameterDirection.Output) { Size = 9000 };
            var P_DESC_SCORING = new OracleParameter("P_DESC_SCORING", OracleDbType.Varchar2, ParameterDirection.Output) { Size = 9000 };
            var P_RECOMENDACION = new OracleParameter("P_RECOMENDACION", OracleDbType.Varchar2, ParameterDirection.Output) { Size = 9000 };
            var parameters = new List<OracleParameter>
            {
                new OracleParameter("P_NID_COTIZACION", OracleDbType.Int32, data.P_NID_COTIZACION, ParameterDirection.Input),
                new OracleParameter("P_NBRANCH", OracleDbType.Int32, data.P_NBRANCH, ParameterDirection.Input),
                new OracleParameter("P_NPRODUCT", OracleDbType.Int32, data.P_NPRODUCT, ParameterDirection.Input),
                new OracleParameter("P_SCORING", OracleDbType.Int32, data.P_SCORING, ParameterDirection.Input),
                P_NCODE, P_SUM_SCORING, P_DESC_SCORING, P_RECOMENDACION,
                new OracleParameter("C_TABLE", OracleDbType.RefCursor, ParameterDirection.Output)
            };

            try
            {
                odr = (OracleDataReader)ExecuteVigp(ProcedureName.pkg_quotation_process_vigp + ".GET_SCORING_PERFILAMIENTO_RESPONSE", parameters);

                result.P_COD_ERR = Convert.ToInt32(P_NCODE.Value.ToString());
                result.P_SUM_SCORING = P_SUM_SCORING.Value.ToString();
                result.P_DESC_SCORING = P_DESC_SCORING.Value.ToString();
                result.P_RECOMENDACION = P_RECOMENDACION.Value.ToString();

                // Paridad: la lista solo se asigna si el cursor trae filas (si no, queda nula y no se serializa).
                if (odr.HasRows)
                {
                    while (odr.Read())
                    {
                        items.Add(new PefilamietoItemVM
                        {
                            P_NQUESTION = GetInt(odr, "NQUESTION"),
                            P_SANSWER = GetString(odr, "SANSWER"),
                            P_NVALUE = GetInt(odr, "NVALUE"),
                        });
                    }

                    result.P_PERFILAMIENTO_ITEMS_RESPONSE = items;
                }
            }
            catch (Exception ex)
            {
                result = new PerfilamientoVM { P_COD_ERR = 1 };
                LogControl.save("RequestScoring", ex.ToString(), "3");
            }
            finally { ELog.CloseConnection(odr); }

            return result;
        }

        // =====================================================================
        // Declaración PEP (secciones)
        // =====================================================================

        /// <summary>Graba una sección de la declaración PEP. SP PKG_PD_PROCCES_QUOTATION_VIGP.SP_INS_UPD_DATOS_PEP_DET.</summary>
        public ResponseVIGPVM InsUpdDatosPEPVIGP(DatosPEPVIGPBM data)
        {
            var result = new ResponseVIGPVM();
            OracleDataReader odr = null;
            var P_NCODE = new OracleParameter("P_NCODE", OracleDbType.Int64, ParameterDirection.Output) { Size = 9000 };
            var P_MESSAGE = new OracleParameter("P_MESSAGE", OracleDbType.Varchar2, ParameterDirection.Output) { Size = 9000 };
            var parameters = new List<OracleParameter>
            {
                new OracleParameter("P_NID_COTIZACION", OracleDbType.Int32, data.P_NID_COTIZACION, ParameterDirection.Input),
                new OracleParameter("P_SCLIENT", OracleDbType.NVarchar2, data.P_SCLIENT, ParameterDirection.Input),
                new OracleParameter("P_NSECCION", OracleDbType.Int32, data.P_NSECCION, ParameterDirection.Input),

                new OracleParameter("P_SINMUEBLES", OracleDbType.NVarchar2, data.P_SINMUEBLES, ParameterDirection.Input),
                new OracleParameter("P_SVEHICULOS", OracleDbType.NVarchar2, data.P_SVEHICULOS, ParameterDirection.Input),

                new OracleParameter("P_NPRTCAPSOC", OracleDbType.Int32, data.P_NPRTCAPSOC, ParameterDirection.Input),
                new OracleParameter("P_SPRTCAPSOC_DET", OracleDbType.NVarchar2, data.P_SPRTCAPSOC_DET, ParameterDirection.Input),

                new OracleParameter("P_NANTPEN", OracleDbType.Int32, data.P_NANTPEN, ParameterDirection.Input),
                new OracleParameter("P_NANTJUD", OracleDbType.Int32, data.P_NANTJUD, ParameterDirection.Input),
                new OracleParameter("P_NANTPOL", OracleDbType.Int32, data.P_NANTPOL, ParameterDirection.Input),
                new OracleParameter("P_NLAVACT", OracleDbType.Int32, data.P_NLAVACT, ParameterDirection.Input),
                new OracleParameter("P_NVINAUT", OracleDbType.Int32, data.P_NVINAUT, ParameterDirection.Input),
                new OracleParameter("P_SDECJUR", OracleDbType.NVarchar2, data.P_SDECJUR, ParameterDirection.Input),

                // VIGP-106
                new OracleParameter("P_NING_ACT_LAB", OracleDbType.Int32, data.P_NING_ACT_LAB, ParameterDirection.Input),
                new OracleParameter("P_NING_ACT_PROF", OracleDbType.Int32, data.P_NING_ACT_PROF, ParameterDirection.Input),
                new OracleParameter("P_NING_ACT_FUENT_LIC", OracleDbType.Int32, data.P_NING_ACT_FUENT_LIC, ParameterDirection.Input),
                new OracleParameter("P_SING_ACT_LAB_DET", OracleDbType.NVarchar2, data.P_SING_ACT_LAB_DET, ParameterDirection.Input),
                new OracleParameter("P_SING_ACT_PROF_DET", OracleDbType.NVarchar2, data.P_SING_ACT_PROF_DET, ParameterDirection.Input),
                new OracleParameter("P_SING_ACT_FUENT_LIC_DET", OracleDbType.NVarchar2, data.P_SING_ACT_FUENT_LIC_DET, ParameterDirection.Input),

                P_NCODE, P_MESSAGE
            };

            try
            {
                odr = (OracleDataReader)ExecuteVigp(ProcedureName.pkg_quotation_process_vigp + ".SP_INS_UPD_DATOS_PEP_DET", parameters);
                result.P_NCODE = Convert.ToInt32(P_NCODE.Value.ToString());
                result.P_MESSAGE = P_MESSAGE.Value.ToString();
            }
            catch (Exception ex)
            {
                result.P_NCODE = 1;
                result.P_MESSAGE = ex.ToString();
                LogControl.save("InsUpdDatosPEPVIGP", ex.ToString(), "3");
            }
            finally { ELog.CloseConnection(odr); }

            return result;
        }

        /// <summary>Declaración PEP guardada y estado de las 6 secciones. SP PKG_PD_PROCCES_QUOTATION_VIGP.SP_SEL_DATOS_PEP_STATUS.</summary>
        /// <remarks>Paridad: si falla, marca las secciones 1 a 3 en 1 (las 4 a 6 quedan en 0) y P_NCODE = 1 con la excepción.</remarks>
        public SelDatosPepVM SelDatosPEPVIGP(SelDatosPepBM data)
        {
            var result = new SelDatosPepVM { C_TABLE = new List<SelDatosPep>() };
            OracleDataReader odr = null;

            var P_NSECCION_1 = new OracleParameter("P_NSECCION_1", OracleDbType.Int64, ParameterDirection.Output);
            var P_NSECCION_2 = new OracleParameter("P_NSECCION_2", OracleDbType.Int64, ParameterDirection.Output);
            var P_NSECCION_3 = new OracleParameter("P_NSECCION_3", OracleDbType.Int64, ParameterDirection.Output);
            var P_NSECCION_4 = new OracleParameter("P_NSECCION_4", OracleDbType.Int64, ParameterDirection.Output);
            var P_NSECCION_5 = new OracleParameter("P_NSECCION_5", OracleDbType.Int64, ParameterDirection.Output);
            var P_NSECCION_6 = new OracleParameter("P_NSECCION_6", OracleDbType.Int64, ParameterDirection.Output);
            var P_NCODE = new OracleParameter("P_NCODE", OracleDbType.Int64, ParameterDirection.Output) { Size = 9000 };
            var P_MESSAGE = new OracleParameter("P_MESSAGE", OracleDbType.Varchar2, ParameterDirection.Output) { Size = 9000 };
            var parameters = new List<OracleParameter>
            {
                new OracleParameter("P_NID_COTIZACION", OracleDbType.Int32, data.P_NID_COTIZACION, ParameterDirection.Input),
                new OracleParameter("P_SCLIENT", OracleDbType.NVarchar2, data.P_SCLIENT, ParameterDirection.Input),
                new OracleParameter("C_TABLE", OracleDbType.RefCursor, ParameterDirection.Output),
                P_NSECCION_1, P_NSECCION_2, P_NSECCION_3, P_NSECCION_4, P_NSECCION_5, P_NSECCION_6,
                P_NCODE, P_MESSAGE
            };

            try
            {
                odr = (OracleDataReader)ExecuteVigp(ProcedureName.pkg_quotation_process_vigp + ".SP_SEL_DATOS_PEP_STATUS", parameters);
                while (odr.Read())
                {
                    result.C_TABLE.Add(new SelDatosPep
                    {
                        SINMUEBLES = GetString(odr, "SINMUEBLES"),
                        SVEHICULOS = GetString(odr, "SVEHICULOS"),
                        NPRTCAPSOC = GetInt(odr, "NPRTCAPSOC"),
                        SPRTCAPSOC_DET = GetString(odr, "SPRTCAPSOC_DET"),
                        NANTPEN = GetInt(odr, "NANTPEN"),
                        NANTJUD = GetInt(odr, "NANTJUD"),
                        NANTPOL = GetInt(odr, "NANTPOL"),
                        NLAVACT = GetInt(odr, "NLAVACT"),
                        NVINAUT = GetInt(odr, "NVINAUT"),
                        SDECJUR = GetString(odr, "SDECJUR"),
                        // VIGP-106
                        NING_ACT_LAB = GetInt(odr, "NING_ACT_LAB"),
                        NING_ACT_PROF = GetInt(odr, "NING_ACT_PROF"),
                        NING_ACT_FUENT_LIC = GetInt(odr, "NING_ACT_FUENT_LIC"),
                        SING_ACT_LAB_DET = GetString(odr, "SING_ACT_LAB_DET"),
                        SING_ACT_PROF_DET = GetString(odr, "SING_ACT_PROF_DET"),
                        SING_ACT_FUENT_LIC_DET = GetString(odr, "SING_ACT_FUENT_LIC_DET"),
                    });
                }

                result.P_NSECCION_1 = Convert.ToInt32(P_NSECCION_1.Value.ToString());
                result.P_NSECCION_2 = Convert.ToInt32(P_NSECCION_2.Value.ToString());
                result.P_NSECCION_3 = Convert.ToInt32(P_NSECCION_3.Value.ToString());
                result.P_NSECCION_4 = Convert.ToInt32(P_NSECCION_4.Value.ToString());
                result.P_NSECCION_5 = Convert.ToInt32(P_NSECCION_5.Value.ToString());
                result.P_NSECCION_6 = Convert.ToInt32(P_NSECCION_6.Value.ToString());
                result.P_NCODE = Convert.ToInt32(P_NCODE.Value.ToString());
                result.P_MESSAGE = P_MESSAGE.Value.ToString();
            }
            catch (Exception ex)
            {
                result.P_NSECCION_1 = 1;
                result.P_NSECCION_2 = 1;
                result.P_NSECCION_3 = 1;
                result.P_NCODE = 1;
                result.P_MESSAGE = ex.ToString();
                LogControl.save("SelDatosPEPVIGP", ex.ToString(), "3");
            }
            finally { ELog.CloseConnection(odr); }

            return result;
        }

        /// <summary>Combo de relaciones PEP por ramo/producto. SP PKG_PD_PROSPECTS.SP_GET_RELATION_PEP.</summary>
        public List<RelationPepVM> GetRelationsPep(RelationPepBM request)
        {
            var response = new List<RelationPepVM>();
            OracleDataReader odr = null;
            var parameters = new List<OracleParameter>
            {
                // Paridad: el legado manda ramo y producto como Varchar2 aunque el BM es int.
                new OracleParameter("P_NBRANCH", OracleDbType.Varchar2, request.Nbranch, ParameterDirection.Input),
                new OracleParameter("P_NPRODUCT", OracleDbType.Varchar2, request.Nproduct, ParameterDirection.Input),
                new OracleParameter("C_TABLE", OracleDbType.RefCursor, ParameterDirection.Output)
            };

            try
            {
                odr = (OracleDataReader)ExecuteVigp(ProcedureName.pkg_Prospect + ".SP_GET_RELATION_PEP", parameters);
                while (odr.Read())
                {
                    response.Add(new RelationPepVM
                    {
                        COD_ELEMENTO = GetString(odr, "COD_ELEMENTO"),
                        GLS_ELEMENTO = GetString(odr, "GLS_ELEMENTO"),
                    });
                }
            }
            catch (Exception ex)
            {
                LogControl.save("GetRelationsPep", ex.ToString(), "3");
            }
            finally { ELog.CloseConnection(odr); }

            return response;
        }

        // =====================================================================
        // Familiares, parientes y trabajos del PEP
        // =====================================================================

        /// <summary>Familiares PEP del cliente en la cotización. SP PKG_PD_PROCCES_QUOTATION_VIGP.SP_VIGP_GET_DATOS_PEP_FAM.</summary>
        public List<FamOfPepVM> GetDatosPepFam(SelDatosPepFamBM data)
        {
            return ReadPepList("GetDatosPepFam", "SP_VIGP_GET_DATOS_PEP_FAM", "C_TABLE_FAM", data.P_NID_COTIZACION, data.P_SCLIENT, odr => new FamOfPepVM
            {
                P_NID_COTIZACION = GetInt(odr, "P_NID_COTIZACION"),
                P_NTYPE_CLIENT = GetInt(odr, "P_NTYPE_CLIENT"),
                P_SCLIENT = GetString(odr, "P_SCLIENT"),
                P_NTYPE_PEP = GetTrim(odr, "P_NTYPE_PEP"),
                P_NRELATIONSHIP = GetTrim(odr, "P_NRELATIONSHIP"),
                P_SCLIENAME = GetTrim(odr, "P_SCLIENAME"),
                P_NTNUM_DOC = GetTrim(odr, "P_NTNUM_DOC"),
                P_SPOST_PEP = GetTrim(odr, "P_SPOST_PEP"),
                P_SNAMES = GetTrim(odr, "P_SNAMES"),
                P_SLASTNAMES = GetTrim(odr, "P_SLASTNAMES"),
                P_SIDDOC = GetTrim(odr, "P_SIDDOC"),
                P_NIDDOC_TYPE = GetInt(odr, "P_NIDDOC_TYPE"),
                P_NRELATIONSHIPS = GetInt(odr, "P_NRELATIONSHIPS"),
                P_NREL_PEP = GetInt(odr, "P_NREL_PEP"),
                P_NCONDITION_PEP = GetInt(odr, "P_NCONDITION_PEP"),
                P_DINI_WORK = GetTrim(odr, "P_DINI_WORK"),
                P_DFIN_WORK = GetTrim(odr, "P_DFIN_WORK"),
                P_CHECK_LAB = GetInt(odr, "P_CHECK_LAB"),
                P_NTYPE_ORGANIZATION = GetInt(odr, "P_NTYPE_ORGANIZATION"),
                P_STYPE_ORGANIZATION = GetTrim(odr, "P_STYPE_ORGANIZATION"),
                P_NCODE = GetInt(odr, "P_NCODE"),
                P_SDESCRIPTION_CODE = GetTrim(odr, "P_SDESCRIPTION_CODE"),
            });
        }

        /// <summary>Parientes del PEP. SP PKG_PD_PROCCES_QUOTATION_VIGP.SP_VIGP_GET_DATOS_PEP_RELATIVES.</summary>
        public List<RelativesOfPepVM> GetDatosPepRelatives(SelDatosPepRelativesBM data)
        {
            return ReadPepList("GetDatosPepRelatives", "SP_VIGP_GET_DATOS_PEP_RELATIVES", "C_TABLE_RELATIVES", data.P_NID_COTIZACION, data.P_SCLIENT, odr => new RelativesOfPepVM
            {
                P_NID_COTIZACION = GetInt(odr, "P_NID_COTIZACION"),
                P_NTYPE_CLIENT = GetInt(odr, "P_NTYPE_CLIENT"),
                P_SCLIENT = GetString(odr, "P_SCLIENT"),
                P_NRELATIONSHIP = GetTrim(odr, "P_NRELATIONSHIP"),
                P_SCLIENAME = GetTrim(odr, "P_SCLIENAME"),
                P_NTNUM_DOC = GetTrim(odr, "P_NTNUM_DOC"),
                P_SNATIONALITY = GetTrim(odr, "P_SNATIONALITY"),
                P_SDESCRIPT = GetTrim(odr, "P_SDESCRIPT"),
                P_SNAMES = GetTrim(odr, "P_SNAMES"),
                P_SLASTNAMES = GetTrim(odr, "P_SLASTNAMES"),
                P_SIDDOC = GetTrim(odr, "P_SIDDOC"),
                P_NIDDOC_TYPE = GetInt(odr, "P_NIDDOC_TYPE"),
                P_NRELATIONSHIPS = GetInt(odr, "P_NRELATIONSHIPS"),
            });
        }

        /// <summary>Trabajos del PEP. SP PKG_PD_PROCCES_QUOTATION_VIGP.SP_VIGP_GET_DATOS_WORK.</summary>
        public List<WorkVM> GetDatosWork(SelDatosPepBM data)
        {
            return ReadPepList("GetDatosWork", "SP_VIGP_GET_DATOS_WORK", "C_TABLE_WORK", data.P_NID_COTIZACION, data.P_SCLIENT, odr => new WorkVM
            {
                P_NID_TRABAJOS = GetInt(odr, "P_NID_TRABAJOS"),
                P_NID_COTIZACION = GetInt(odr, "P_NID_COTIZACION"),
                // Paridad: si viene nulo el legado asume 1 (contratante), no 0.
                P_NTYPE_CLIENT = odr["P_NTYPE_CLIENT"] == DBNull.Value ? 1 : Convert.ToInt32(odr["P_NTYPE_CLIENT"]),
                P_SCLIENT = GetString(odr, "P_SCLIENT"),
                P_SCENTRAL_WORK = GetTrim(odr, "P_SCENTRAL_WORK"),
                P_SJOB_POSITION = GetTrim(odr, "P_SJOB_POSITION"),
                P_DINI_WORK = GetTrim(odr, "P_DINI_WORK"),
                P_DFIN_WORK = GetTrim(odr, "P_DFIN_WORK"),
                P_SCURRENCY = GetTrim(odr, "P_SCURRENCY"),
                P_NCURRENCY = GetInt(odr, "P_NCURRENCY"),
                // El legado hacía Convert.ToDouble(valor.ToString()) (depende de la cultura); se convierte sin pasar por texto.
                P_NSALARY = odr["P_NSALARY"] == DBNull.Value ? 0 : Convert.ToDouble(odr["P_NSALARY"]),
                P_CHECK_LAB = GetInt(odr, "P_CHECK_LAB"),
            });
        }

        /// <summary>Graba la lista de trabajos del PEP (JSON). SP PKG_PD_PROCCES_QUOTATION_VIGP.POST_WORKS.</summary>
        public ErrorCodeWorks PostWorks(List<Work> dataArray)
        {
            return PostJsonList("PostWorks", "POST_WORKS", "P_SJSON_WORKOFPEP", dataArray, () => dataArray[0].P_NID_COTIZACION);
        }

        /// <summary>Graba la lista de familiares PEP (JSON). SP PKG_PD_PROCCES_QUOTATION_VIGP.POST_FAMILY_PEP.</summary>
        public ErrorCodeWorks PostFamily(List<FamilyPep> dataArray)
        {
            return PostJsonList("PostFamily", "POST_FAMILY_PEP", "P_SJSON_FAMILYOFPEP", dataArray, () => dataArray[0].P_NID_COTIZACION);
        }

        /// <summary>Graba la lista de parientes del PEP (JSON). SP PKG_PD_PROCCES_QUOTATION_VIGP.POST_RELATIVE_PEP.</summary>
        /// <remarks>El legado registraba los errores con el nombre "insertErrorEPS"; aquí se usa "PostRelative".</remarks>
        public ErrorCodeWorks PostRelative(List<RelativePep> dataArray)
        {
            return PostJsonList("PostRelative", "POST_RELATIVE_PEP", "P_SJSON_RELATIVEOFPEP", dataArray, () => dataArray[0].P_NID_COTIZACION);
        }

        // =====================================================================
        // Helpers
        // =====================================================================

        private static string GetTrim(OracleDataReader reader, string column) => GetString(reader, column).Trim();

        /// <summary>
        /// Patrón de las consultas PEP por cotización y cliente: entradas P_NID_COTIZACION + P_SCLIENT, salida cursor +
        /// P_NSECCION + P_NCODE + P_SMESSAGE (los tres últimos no se leen, igual que el legado).
        /// Si falla, se registra en el log y se devuelve lo leído hasta ahí (paridad).
        /// </summary>
        private List<T> ReadPepList<T>(string logName, string spName, string cursorName, int idCotizacion, string sclient,
            Func<OracleDataReader, T> readRow)
        {
            var response = new List<T>();
            OracleDataReader odr = null;
            var parameters = new List<OracleParameter>
            {
                new OracleParameter("P_NID_COTIZACION", OracleDbType.Int32, idCotizacion, ParameterDirection.Input),
                new OracleParameter("P_SCLIENT", OracleDbType.Varchar2, sclient, ParameterDirection.Input),
                new OracleParameter(cursorName, OracleDbType.RefCursor, ParameterDirection.Output),
                new OracleParameter("P_NSECCION", OracleDbType.Int32, ParameterDirection.Output),
                new OracleParameter("P_NCODE", OracleDbType.Int32, ParameterDirection.Output) { Size = 9000 },
                new OracleParameter("P_SMESSAGE", OracleDbType.Varchar2, ParameterDirection.Output) { Size = 9000 },
            };

            try
            {
                odr = (OracleDataReader)ExecuteVigp(ProcedureName.pkg_quotation_process_vigp + "." + spName, parameters);
                while (odr.Read())
                {
                    response.Add(readRow(odr));
                }
            }
            catch (Exception ex)
            {
                LogControl.save(logName, ex.ToString(), "3");
            }
            finally { ELog.CloseConnection(odr); }

            return response;
        }

        /// <summary>
        /// Patrón de las grabaciones de listas: la lista completa va como JSON y el id de cotización se toma del primer
        /// elemento. Salida P_NCODE + P_SMESSAGE. Paridad: una lista vacía o cualquier error responde P_NCODE = 1 con la excepción.
        /// </summary>
        private ErrorCodeWorks PostJsonList<T>(string logName, string spName, string jsonParamName, List<T> dataArray,
            Func<int> getIdCotizacion)
        {
            var response = new ErrorCodeWorks();
            OracleDataReader odr = null;

            try
            {
                string json = JsonSerializer.Serialize(dataArray, SpJsonOptions);
                int idCotizacion = getIdCotizacion();

                var P_NCODE = new OracleParameter("P_NCODE", OracleDbType.Int32, ParameterDirection.Output) { Size = 9000 };
                var P_SMESSAGE = new OracleParameter("P_SMESSAGE", OracleDbType.Varchar2, ParameterDirection.Output) { Size = 9000 };
                var parameters = new List<OracleParameter>
                {
                    new OracleParameter(jsonParamName, OracleDbType.Varchar2, json, ParameterDirection.Input),
                    new OracleParameter("P_NID_COTIZACION", OracleDbType.Int32, idCotizacion, ParameterDirection.Input),
                    P_NCODE, P_SMESSAGE
                };

                odr = (OracleDataReader)ExecuteVigp(ProcedureName.pkg_quotation_process_vigp + "." + spName, parameters);

                response.P_NCODE = Convert.ToInt32(P_NCODE.Value.ToString());
                response.P_MESSAGE = P_SMESSAGE.Value.ToString();
            }
            catch (Exception ex)
            {
                response.P_NCODE = 1;
                response.P_MESSAGE = ex.ToString();
                LogControl.save(logName, ex.ToString(), "3");
            }
            finally { ELog.CloseConnection(odr); }

            return response;
        }
    }
}
