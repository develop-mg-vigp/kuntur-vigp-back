
using ClosedXML.Excel;
using Oracle.ManagedDataAccess.Client;
using SpreadsheetLight;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using WSPlataforma.DA.PrintPolicyPDF;
using WSPlataforma.Entities.CobranzasModel;
using WSPlataforma.Entities.PolicyModel.ViewModel;
using WSPlataforma.Entities.PrintPolicyModel.ViewModel;
using WSPlataforma.Entities.QuotationModel.BindingModel;
using WSPlataforma.Entities.SharedModel.ViewModel;
using WSPlataforma.Util;

namespace WSPlataforma.DA
{
    public class ExcelGenerate : ConnectionBase
    {
        private PolicyDA policyDA = new PolicyDA();
        private SharedDA sharedDA = new SharedDA();
        public string[] Cabecera = new string[] { "Nombres*", "ApPaterno*", "ApMaterno*", "Sexo", "TipoTrabajador*", "PaisNacimiento", "TipoIdent*", "NumIdent*", "FecNacimiento*", "Remuneracion*", "Correo", "Celular", "Sede*", "TipoMovimiento*" };
        public List<DocumentTypeVM> documentos = null;
        public List<SedeVM> Sedes = null;
        public List<NationalityVM> paises = new List<NationalityVM>();
        public List<TypeTrabajadorVM> typeTrabajadors = null;
        private string StrDocumentos;
        private string StrSede;
        private string StrPais;
        private string StrTtrabajador;
        public Int32 NumFilas = Int32.Parse(ELog.obtainConfig("excelFilas"));

        private void GetListEntities(string Client, string Cotizacion)
        {

            documentos = sharedDA.GetDocumentTypeList("0");
            StrDocumentos = ConvertToString(documentos.Select(obj => obj.Name).ToList());
            Sedes = policyDA.GetListSede(Client);
            StrSede = ConvertToString(Sedes.Select(obj => obj.SDESCRIPTION).ToList());
            paises = sharedDA.GetNationalityList();
            StrPais = ConvertToString(paises.Select(obj => obj.SDESCRIPT).Take(25).ToList());
            typeTrabajadors = policyDA.GetListTypeTrabajador(Convert.ToInt64(Cotizacion));
            StrTtrabajador = ConvertToString(typeTrabajadors.Select(obj => obj.SDESCRIPT).ToList());
        }

        public ResponseAccountStatusVM GetTramaMovimiento(ParamsMovimientoVL param)
        {
            ResponseAccountStatusVM response = new ResponseAccountStatusVM();
            List<PrintPathsVM> ListPath = new PrintPolicyDA().GetPathsPrint(param.documentCode);
            PrintPathsVM path = ListPath[0];
            List<MovimientoTramaVL> listMovimiento = GetDataMovimiento(param);

            string pathNameFileTemplate = path.SRUTA_TEMPLATE + path.SNAME_TEMPLATE + ".xlsx";

            try
            {
                if (!File.Exists(pathNameFileTemplate))
                {
                    response.message = $"No se encontró el archivo de plantilla: {pathNameFileTemplate}";
                    response.path = string.Empty;
                    response.indEECC = 1;
                    return response;
                }

                using (var workbook = new XLWorkbook(pathNameFileTemplate))
                {
                    var worksheet = workbook.Worksheet(1); // Selecciona la primera hoja

                    if (listMovimiento != null && listMovimiento.Count > 0)
                    {
                        var cab = listMovimiento[0];
                        worksheet.Cell("C6").Value = cab.Contratante;
                        worksheet.Cell("C7").Value = cab.Ruc;
                        worksheet.Cell("C8").Value = cab.Moneda;

                        int indicador = 13;
                        int condicionadoAp = Convert.ToInt32(ELog.obtainConfig("condicionadoTramaAP"));

                        if (param.documentCode == condicionadoAp)
                        {
                            foreach (MovimientoTramaVL item in listMovimiento)
                            {
                                bool isAsegurado = item.Rol?.ToUpper() == "ASEGURADO";

                                worksheet.Cell(indicador, 2).Value = item.Rol; // B
                                worksheet.Cell(indicador, 3).Value = isAsegurado ? item.TipoDocumento : item.TipoDocumentoBeneficiario; // C
                                worksheet.Cell(indicador, 4).Value = isAsegurado ? item.NumeroDocumento : item.NumeroDocumentoBeneficiario; // D
                                worksheet.Cell(indicador, 5).Value = item.ApellidoPaterno; // E
                                worksheet.Cell(indicador, 6).Value = item.ApellidoMaterno; // F
                                worksheet.Cell(indicador, 7).Value = item.Nombre; // G
                                worksheet.Cell(indicador, 8).Value = item.Sexo; // H
                                worksheet.Cell(indicador, 9).Value = !string.IsNullOrEmpty(item.FechaNac) && DateTime.TryParse(item.FechaNac, out var fechaNac) ? fechaNac.ToShortDateString() : ""; // I
                                worksheet.Cell(indicador, 10).Value = item.Sueldo; // J
                                worksheet.Cell(indicador, 11).Value = item.Email; // K
                                worksheet.Cell(indicador, 12).Value = item.Celular; // L
                                worksheet.Cell(indicador, 13).Value = !isAsegurado ? item.TipoDocumento : ""; // M
                                worksheet.Cell(indicador, 14).Value = !isAsegurado ? item.NumeroDocumento : ""; // N
                                worksheet.Cell(indicador, 15).Value = item.Porcentaje_participacion; // O
                                worksheet.Cell(indicador, 16).Value = item.Relacion; // P
                                worksheet.Cell(indicador, 17).Value = item.Pais; // Q
                                worksheet.Cell(indicador, 18).Value = item.Grado; // R

                                indicador++;
                            }
                        }
                        else
                        {
                            foreach (MovimientoTramaVL item in listMovimiento)
                            {
                                worksheet.Cell(indicador, 2).Value = item.TipoDocumento; // B
                                worksheet.Cell(indicador, 3).Value = item.NumeroDocumento; // C
                                worksheet.Cell(indicador, 4).Value = item.ApellidoPaterno; // D
                                worksheet.Cell(indicador, 5).Value = item.ApellidoMaterno; // E
                                worksheet.Cell(indicador, 6).Value = item.Nombre; // F
                                worksheet.Cell(indicador, 7).Value = item.Sexo; // G

                                if (!string.IsNullOrEmpty(item.FechaNac) && DateTime.TryParse(item.FechaNac, out var date))
                                {
                                    worksheet.Cell(indicador, 8).Value = date; // H
                                }
                                else
                                {
                                    worksheet.Cell(indicador, 8).Value = ""; // H
                                }

                                worksheet.Cell(indicador, 9).Value = item.TipoTrabajador; // I
                                worksheet.Cell(indicador, 10).Value = item.Sueldo; // J
                                worksheet.Cell(indicador, 11).Value = item.Email; // K
                                worksheet.Cell(indicador, 12).Value = item.Celular; // L
                                worksheet.Cell(indicador, 13).Value = item.Sede; // M
                                worksheet.Cell(indicador, 14).Value = item.TipoMovimiento; // N
                                worksheet.Cell(indicador, 15).Value = item.Pais; // O

                                indicador++;
                            }
                        }

                        using (MemoryStream stre = new MemoryStream())
                        {
                            workbook.SaveAs(stre);
                            byte[] bytes = stre.ToArray();
                            response.path = Convert.ToBase64String(bytes, 0, bytes.Length);
                            response.indEECC = 0;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                response.message = ex.ToString();
                response.path = string.Empty;
                response.indEECC = 1;
            }

            return response;
        }


        private List<MovimientoTramaVL> GetDataMovimiento(ParamsMovimientoVL param)
        {
            List<OracleParameter> parameter = new List<OracleParameter>();
            List<MovimientoTramaVL> listEntity = new List<MovimientoTramaVL>();
            string storedProcedureName = ProcedureName.sp_DescargaTrama;
            try
            {
                //INPUT
                parameter.Add(new OracleParameter("P_NID_COTIZACION", OracleDbType.Int32, param.idCotizacion, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NMOVEMENT", OracleDbType.Int32, param.idMovimiento, ParameterDirection.Input));

                //OUTPUT
                OracleParameter C_TABLE = new OracleParameter("C_TABLE", OracleDbType.RefCursor, ParameterDirection.Output);
                parameter.Add(C_TABLE);

                parameter.Add(new OracleParameter("P_NID_PROC", OracleDbType.Varchar2, param.codProcess, ParameterDirection.Input));

                OracleDataReader odr = (OracleDataReader)this.ExecuteByStoredProcedureVT(storedProcedureName, parameter);

                if (odr.HasRows)
                {
                    while (odr.Read())
                    {
                        MovimientoTramaVL item = new MovimientoTramaVL();
                        item.Contratante = odr["CONTRATANTE"] == DBNull.Value ? string.Empty : odr["CONTRATANTE"].ToString();
                        item.Ruc = odr["RUC"] == DBNull.Value ? string.Empty : odr["RUC"].ToString();
                        item.Moneda = odr["MONEDA"] == DBNull.Value ? string.Empty : odr["MONEDA"].ToString();
                        item.TipoDocumento = odr["TIPO_DE_DOCUMENTO"] == DBNull.Value ? string.Empty : odr["TIPO_DE_DOCUMENTO"].ToString();
                        item.NumeroDocumento = odr["NUM_DOCUMENTO"] == DBNull.Value ? string.Empty : odr["NUM_DOCUMENTO"].ToString();
                        item.ApellidoPaterno = odr["APELLIDO_PATERNO"] == DBNull.Value ? string.Empty : odr["APELLIDO_PATERNO"].ToString();
                        item.ApellidoMaterno = odr["APELLIDO_MATERNO"] == DBNull.Value ? string.Empty : odr["APELLIDO_MATERNO"].ToString();
                        item.Nombre = odr["NOMBRES"] == DBNull.Value ? string.Empty : odr["NOMBRES"].ToString();
                        item.Sexo = odr["SEXO"] == DBNull.Value ? string.Empty : odr["SEXO"].ToString();
                        item.FechaNac = odr["FECHA_NAC"] == DBNull.Value ? string.Empty : odr["FECHA_NAC"].ToString();
                        item.TipoTrabajador = odr["TIPO_TRABAJADOR"] == DBNull.Value ? string.Empty : odr["TIPO_TRABAJADOR"].ToString();
                        item.Sueldo = odr["SUELDO_BRUTO"] == DBNull.Value ? string.Empty : odr["SUELDO_BRUTO"].ToString();
                        item.Sede = odr["SEDE"] == DBNull.Value ? string.Empty : odr["SEDE"].ToString();
                        item.TipoMovimiento = odr["TIPO_DE_MOVIMIENTO"] == DBNull.Value ? string.Empty : odr["TIPO_DE_MOVIMIENTO"].ToString();
                        item.Pais = odr["PAIS_NACIMIENTO"] == DBNull.Value ? string.Empty : odr["PAIS_NACIMIENTO"].ToString();
                        item.Email = odr["EMAIL"] == DBNull.Value ? string.Empty : odr["EMAIL"].ToString();
                        item.Celular = odr["CELULAR"] == DBNull.Value ? string.Empty : odr["CELULAR"].ToString();
                        item.TipoDocumentoBeneficiario = odr["TIPO_DOCUMENTO_BEN"] == DBNull.Value ? string.Empty : odr["TIPO_DOCUMENTO_BEN"].ToString();
                        item.NumeroDocumentoBeneficiario = odr["NUM_DOCUMENTO_BEN"] == DBNull.Value ? string.Empty : odr["NUM_DOCUMENTO_BEN"].ToString();
                        item.TipoPlan = odr["TIPO_PLAN"] == DBNull.Value ? string.Empty : odr["TIPO_PLAN"].ToString();
                        item.Porcentaje_participacion = odr["PORCENTAJE_PAR"] == DBNull.Value ? string.Empty : odr["PORCENTAJE_PAR"].ToString();
                        item.Rol = odr["ROL"] == DBNull.Value ? string.Empty : odr["ROL"].ToString();
                        item.Relacion = odr["RELACION"] == DBNull.Value ? string.Empty : odr["RELACION"].ToString();
                        item.Grado = odr["GRADO"] == DBNull.Value ? string.Empty : odr["GRADO"].ToString(); //AVS - RENTAS
                        listEntity.Add(item);
                    }
                }
                odr.Close();
            }
            catch (Exception ex)
            {
                LogControl.save("GetDataMovimiento", ex.ToString(), "3");
            }

            return listEntity;
        }


        private string ConvertToString<T>(List<T> list)
        {
            return string.Join(",", list);
        }

        public ResponseAccountStatusVM GetTramaEndoso(ParamsMovimientoVL param)
        {
            ResponseAccountStatusVM response = new ResponseAccountStatusVM();
            List<PrintPathsVM> ListPath = new PrintPolicyDA().GetPathsPrint(param.documentCode);
            PrintPathsVM path = ListPath[0];
            List<MovimientoTramaVL> listMovimiento = GetDataEndoso(param);

            string pathNameFileTemplate = path.SRUTA_TEMPLATE + "01_trama_Vida_Ley_endoso.xlsx";

            try
            {
                // Abrir directamente desde la ruta física
                using var wb = new XLWorkbook(pathNameFileTemplate);
                var ws = wb.Worksheet(1); // Selecciona la primera hoja

                if (listMovimiento != null && listMovimiento.Count > 0)
                {
                    var cab = listMovimiento[0];
                    ws.Cell("C6").Value = cab.TipoEndosoDes;

                    int indicador = 10;
                    foreach (MovimientoTramaVL item in listMovimiento)
                    {
                        // Uso de coordenadas numéricas (O(1)) en lugar de concatenar strings
                        ws.Cell(indicador, 2).Value = item.TipoDocumento;       // B
                        ws.Cell(indicador, 3).Value = item.NumeroDocumento;     // C
                        ws.Cell(indicador, 4).Value = item.ApellidoPaterno;     // D
                        ws.Cell(indicador, 5).Value = item.ApellidoMaterno;     // E
                        ws.Cell(indicador, 6).Value = item.Nombre;              // F
                        ws.Cell(indicador, 7).Value = item.Sexo;                // G
                        ws.Cell(indicador, 8).Value = item.Email;               // H
                        ws.Cell(indicador, 9).Value = item.Celular;             // I
                        ws.Cell(indicador, 10).Value = item.Sueldo;             // J

                        if (!string.IsNullOrEmpty(item.FechaNac))
                            ws.Cell(indicador, 11).Value = Convert.ToDateTime(item.FechaNac); // K
                        else
                            ws.Cell(indicador, 11).Value = string.Empty;

                        ws.Cell(indicador, 12).Value = item.ApellidoPaternoN;   // L
                        ws.Cell(indicador, 13).Value = item.ApellidoMaternoN;   // M
                        ws.Cell(indicador, 14).Value = item.NombreN;            // N
                        ws.Cell(indicador, 15).Value = item.SexoN;              // O
                        ws.Cell(indicador, 16).Value = item.EmailN;             // P
                        ws.Cell(indicador, 17).Value = item.CelularN;           // Q
                        ws.Cell(indicador, 18).Value = item.SueldoN;            // R

                        if (!string.IsNullOrEmpty(item.FechaNacN))
                            ws.Cell(indicador, 19).Value = Convert.ToDateTime(item.FechaNacN); // S
                        else
                            ws.Cell(indicador, 19).Value = string.Empty;

                        indicador++;
                    }
                }

                using var msOutput = new MemoryStream();
                wb.SaveAs(msOutput);
                response.path = Convert.ToBase64String(msOutput.ToArray());
            }
            catch (Exception ex)
            {
                response.message = ex.Message;
                response.path = string.Empty;
                response.indEECC = 1;
                LogControl.save("GetTramaEndoso", ex.ToString(), "3");
            }

            return response;
        }

        private List<MovimientoTramaVL> GetDataEndoso(ParamsMovimientoVL param)
        {
            List<OracleParameter> parameter = new List<OracleParameter>();
            List<MovimientoTramaVL> listEntity = new List<MovimientoTramaVL>();
            string storedProcedureName = "PKG_PD_VALIDACION_GEN.SP_GET_CARGA_TRAMA_ENDOSO";
            try
            {
                //INPUT
                parameter.Add(new OracleParameter("P_NID_PROC", OracleDbType.Varchar2, param.codProcess, ParameterDirection.Input));
                parameter.Add(new OracleParameter("P_NID_COTIZACION", OracleDbType.Int32, param.idCotizacion, ParameterDirection.Input));

                //OUTPUT
                OracleParameter C_TABLE = new OracleParameter("C_TABLE", OracleDbType.RefCursor, ParameterDirection.Output);
                parameter.Add(C_TABLE);

                OracleDataReader odr = (OracleDataReader)this.ExecuteByStoredProcedureVT(storedProcedureName, parameter);

                if (odr.HasRows)
                {
                    while (odr.Read())
                    {
                        MovimientoTramaVL item = new MovimientoTramaVL();
                        /*item.Contratante = odr["CONTRATANTE"] == DBNull.Value ? string.Empty : odr["CONTRATANTE"].ToString();
                        item.Ruc = odr["RUC"] == DBNull.Value ? string.Empty : odr["RUC"].ToString();
                        item.Moneda = odr["MONEDA"] == DBNull.Value ? string.Empty : odr["MONEDA"].ToString();*/
                        item.TipoDocumento = odr["NIDDOC_TYPE"] == DBNull.Value ? string.Empty : odr["NIDDOC_TYPE"].ToString();
                        item.NumeroDocumento = odr["SIDDOC"] == DBNull.Value ? string.Empty : odr["SIDDOC"].ToString();
                        item.ApellidoPaterno = odr["SLASTNAME"] == DBNull.Value ? string.Empty : odr["SLASTNAME"].ToString();
                        item.ApellidoMaterno = odr["SLASTNAME2"] == DBNull.Value ? string.Empty : odr["SLASTNAME2"].ToString();
                        item.Nombre = odr["SFIRSTNAME"] == DBNull.Value ? string.Empty : odr["SFIRSTNAME"].ToString();
                        item.Sexo = odr["SSEXCLIEN"] == DBNull.Value ? string.Empty : odr["SSEXCLIEN"].ToString();
                        item.Email = odr["SE_MAIL"] == DBNull.Value ? string.Empty : odr["SE_MAIL"].ToString();
                        item.Celular = odr["SPHONE"] == DBNull.Value ? string.Empty : odr["SPHONE"].ToString();
                        item.Sueldo = odr["NREMUNERACION"] == DBNull.Value ? string.Empty : odr["NREMUNERACION"].ToString();
                        item.FechaNac = odr["DBIRTHDAT"] == DBNull.Value ? string.Empty : odr["DBIRTHDAT"].ToString();
                        /**/
                        item.ApellidoPaternoN = odr["SLASTNAME_NEW"] == DBNull.Value ? string.Empty : odr["SLASTNAME_NEW"].ToString();
                        item.ApellidoMaternoN = odr["SLASTNAME2_NEW"] == DBNull.Value ? string.Empty : odr["SLASTNAME2_NEW"].ToString();
                        item.NombreN = odr["SFIRSTNAME_NEW"] == DBNull.Value ? string.Empty : odr["SFIRSTNAME_NEW"].ToString();
                        item.SexoN = odr["SSEXCLIEN_NEW"] == DBNull.Value ? string.Empty : odr["SSEXCLIEN_NEW"].ToString();
                        item.EmailN = odr["SE_MAIL_NEW"] == DBNull.Value ? string.Empty : odr["SE_MAIL_NEW"].ToString();
                        item.CelularN = odr["SPHONE_NEW"] == DBNull.Value ? string.Empty : odr["SPHONE_NEW"].ToString();
                        item.SueldoN = odr["NREMUNERACION_NEW"] == DBNull.Value ? string.Empty : odr["NREMUNERACION_NEW"].ToString();
                        item.FechaNacN = odr["DBIRTHDAT_NEW"] == DBNull.Value ? string.Empty : odr["DBIRTHDAT_NEW"].ToString();

                        item.TipoEndoso = odr["NTYPE_END"] == DBNull.Value ? string.Empty : odr["NTYPE_END"].ToString();
                        item.TipoEndosoDes = odr["STYPE_ENDOSO"] == DBNull.Value ? string.Empty : odr["STYPE_ENDOSO"].ToString();

                        listEntity.Add(item);
                    }
                }
                odr.Close();
            }
            catch (Exception ex)
            {
                LogControl.save("GetDataEndoso", ex.ToString(), "3");
            }
            return listEntity;
        }

        private List<MovimientoTramaVL> GetDataCover(ParamsMovimientoVL param)
        {
            List<OracleParameter> parameter = new List<OracleParameter>();
            List<MovimientoTramaVL> listEntity = new List<MovimientoTramaVL>();
            string storedProcedureName = "PKG_PV_CONDICIONADOS.QUOTATION_COVER_GEN";
            try
            {
                //INPUT
                parameter.Add(new OracleParameter("P_NID_COTIZACION", OracleDbType.Int32, param.idCotizacion, ParameterDirection.Input));

                //OUTPUT
                OracleParameter C_TABLE = new OracleParameter("C_TABLE", OracleDbType.RefCursor, ParameterDirection.Output);
                parameter.Add(C_TABLE);

                OracleDataReader odr = (OracleDataReader)this.ExecuteByStoredProcedureVT(storedProcedureName, parameter);

                if (odr.HasRows)
                {
                    while (odr.Read())
                    {
                        MovimientoTramaVL item = new MovimientoTramaVL();
                        item.nCobertura = odr["NCOVER"] == DBNull.Value ? string.Empty : odr["NCOVER"].ToString();
                        item.Cobertura = odr["SDESCRIPT_COVER_PR"] == DBNull.Value ? string.Empty : odr["SDESCRIPT_COVER_PR"].ToString();

                        listEntity.Add(item);
                    }
                }
                odr.Close();
            }
            catch (Exception ex)
            {
                LogControl.save("GetDataCover", ex.ToString(), "3");
            }
            return listEntity;
        }

        private List<MovimientoTramaVL> GetDataCoverCo(ParamsMovimientoVL param)
        {
            List<OracleParameter> parameter = new List<OracleParameter>();
            List<MovimientoTramaVL> listEntity = new List<MovimientoTramaVL>();
            string storedProcedureName = "PKG_PV_CONDICIONADOS.QUOTATION_COVER_CO_GEN";
            try
            {
                //INPUT
                parameter.Add(new OracleParameter("P_NID_COTIZACION", OracleDbType.Int32, param.idCotizacion, ParameterDirection.Input));

                //OUTPUT
                OracleParameter C_TABLE = new OracleParameter("C_TABLE", OracleDbType.RefCursor, ParameterDirection.Output);
                parameter.Add(C_TABLE);

                OracleDataReader odr = (OracleDataReader)this.ExecuteByStoredProcedureVT(storedProcedureName, parameter);

                try
                {
                    if (odr.HasRows)
                    {
                        while (odr.Read())
                        {
                            MovimientoTramaVL item = new MovimientoTramaVL();
                            item.nCobertura = odr["NCOVER"] == DBNull.Value ? string.Empty : odr["NCOVER"].ToString();
                            item.Cobertura = odr["SDESCRIPT_COVER_CO"] == DBNull.Value ? string.Empty : odr["SDESCRIPT_COVER_CO"].ToString();

                            listEntity.Add(item);
                        }
                    }
                }
                catch (Exception)
                {
                    odr.Close();
                }
                odr.Close();
            }
            catch (Exception ex)
            {
                LogControl.save("GetDataCoverCo", ex.ToString(), "3");
            }
            return listEntity;
        }

        public ResponseAccountStatusVM GetTramaCover(ParamsMovimientoVL param)
        {
            ResponseAccountStatusVM response = new ResponseAccountStatusVM();

            try
            {
                List<PrintPathsVM> ListPath = new PrintPolicyDA().GetPathsPrint(param.documentCode);
                if (ListPath == null || ListPath.Count == 0)
                {
                    response.message = "No se encontraron rutas para la plantilla.";
                    response.path = string.Empty;
                    response.indEECC = 1;
                    return response;
                }

                PrintPathsVM path = ListPath[0];
                List<MovimientoTramaVL> listCover = GetDataCover(param) ?? new List<MovimientoTramaVL>();
                List<MovimientoTramaVL> listCover2 = GetDataCoverCo(param);

                if (listCover2 != null)
                {
                    listCover.AddRange(listCover2);
                }

                string pathNameFileTemplate = path.SRUTA_TEMPLATE + "01_trama_cover.xlsx";

                if (!File.Exists(pathNameFileTemplate))
                {
                    response.message = $"No existe la plantilla en la ruta: {pathNameFileTemplate}";
                    response.path = string.Empty;
                    response.indEECC = 1;
                    return response;
                }

                using (var workbook = new XLWorkbook(pathNameFileTemplate))
                {
                    var worksheet = workbook.Worksheet(1); // Primera hoja del Excel
                    int indicador = 8;

                    foreach (MovimientoTramaVL item in listCover)
                    {
                        worksheet.Cell(indicador, 2).Value = item.nCobertura; // Columna B
                        worksheet.Cell(indicador, 3).Value = item.Cobertura?.ToString().Trim() ?? string.Empty; // Columna C
                        indicador++;
                    }

                    using (var stre = new MemoryStream())
                    {
                        workbook.SaveAs(stre);
                        stre.Flush(); // Asegura volcar todos los bytes al stream
                        byte[] bytes = stre.ToArray();
                        response.path = Convert.ToBase64String(bytes);
                        response.indEECC = 0;
                    }
                }
            }
            catch (Exception ex)
            {
                response.message = ex.Message;
                response.path = string.Empty;
                response.indEECC = 1;
            }

            return response;
        }


        public ResponseAccountStatusVM GetPlantillaVidaLey(GetTrama data)
        {
            ResponseAccountStatusVM response = new ResponseAccountStatusVM();
            string pathNameFileTemplate = ELog.obtainConfig("modeloVidaLey") + "TRAMA_VL.xlsm";

            try
            {
                // Carga directa de la plantilla con formato xlsm
                using var wb = new XLWorkbook(pathNameFileTemplate);

                using var msOutput = new MemoryStream();
                wb.SaveAs(msOutput);

                response.path = Convert.ToBase64String(msOutput.ToArray());
            }
            catch (Exception ex)
            {
                response.message = ex.Message;
                response.path = string.Empty;
                response.indEECC = 1;
                LogControl.save("GetPlantillaVidaLey", ex.ToString(), "3");
            }

            return response;
        }

    }

}
