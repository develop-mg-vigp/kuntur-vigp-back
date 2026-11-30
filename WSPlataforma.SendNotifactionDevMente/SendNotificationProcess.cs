
using System;
using System.Collections.Generic;
using System.Net;
using System.Text.Json;
using System.Threading.Tasks;
using WSPlataforma.SendNotifactionDevMente.Entities;
using WSPlataforma.SendNotifactionDevMente.Entities.Request;
using WSPlataforma.SendNotifactionDevMente.Helper;
using WSPlataforma.SendNotifactionDevMente.Repository;

namespace WSPlataforma.SendNotifactionDevMente
{
    public class SendNotificationProcess
    {
        private readonly QuotationDA quotationDA;
        public SendNotificationProcess()
        {
            quotationDA = new QuotationDA();
        }
        public void Execute()
        {



        }

        private async Task<GenericResponseVM> Send(string numeroCotizacion, string tipoTransaccion)
        {
            GenericResponseVM responseVM = new GenericResponseVM();

            try
            {
                var _tipo_cotizacion = "EMISION";
                if (numeroCotizacion != null && numeroCotizacion != "0")
                {
                    _tipo_cotizacion = "RECOTIZACION";
                }
                if (numeroCotizacion != null && numeroCotizacion != "0" && tipoTransaccion == "Declaración")
                {
                    _tipo_cotizacion = "DECLARACION";
                }
                if (numeroCotizacion != null && numeroCotizacion != "0" && tipoTransaccion == "INCLUSION")
                {
                    _tipo_cotizacion = "INCLUSION";
                }


                var data_request = quotationDA.ReadInfoQuotationDM(Convert.ToInt32(numeroCotizacion));

                if (data_request.Header.NUM_COTIZACION > 0)
                {
                    SendNotificationTecnicaRequest requestNotification = new SendNotificationTecnicaRequest();
                    requestNotification.detail = new Detail()
                    {
                        payroll = new List<Payroll>()
                    };
                    requestNotification.header = new Header
                    {
                        sourcePlatform = SourcePlatform.PD_V2,
                        number = numeroCotizacion,
                        brokerCode = data_request.Header.COD_BROKER.ToString(),
                        brokerName = data_request.Header.DES_BROKER,
                        contractorCode = data_request.Header.COD_CONTRATANTE.ToString(),
                        contractorName = data_request.Header.DES_CONTRATANTE,
                        associatedEconomyActivityCode = data_request.Header.COD_ACT_TEC_ASOC.ToString(),
                        associatedEconomyActivityName = data_request.Header.DES_ACT_TEC_ASOC,
                        economicActivityCode = data_request.Header.COD_ACT_TEC.ToString(),
                        economicActivityName = data_request.Header.DES_ACT_TEC.ToString(),
                        endValidity = this.GetSortableDateTime(data_request.Header.FIN_VIG),
                        initialValidity = this.GetSortableDateTime(data_request.Header.INI_VIG),
                        plan = data_request.Header.COD_PLAN.ToString(),
                        user = data_request.Header.COD_USUARIO.ToString(),
                        quotationType = _tipo_cotizacion, // "EMISION",
                        quotationRequestComment = data_request.Header.COMENTARIO,
                        proposedComercialRate = new List<ProposedComercialRate>(),
                        quotationRequestDate = this.GetSortableDateTime(DateTime.Now.Date),
                        quotationSendedDate = this.GetSortableDateTime(DateTime.Now.Date)
                    };

                    foreach (var item in data_request.DetailTasas)
                    {
                        requestNotification.header.proposedComercialRate.Add(new ProposedComercialRate { description = item.DES_MODULEC, rate = (double)item.TASA_PROPUESTA });
                    }

                    foreach (var item in data_request.Detail)
                    {
                        requestNotification.detail.payroll.Add(new Payroll
                        {
                            birthDate = this.GetSortableDateTime(item.FEC_NACIMIENTO),
                            documentNumber = item.NUM_DOCUMENTO,
                            documentType = item.TIPO_DOC,
                            gender = item.GENERO,
                            id = item.ID_REG,
                            name = item.NOMBRE,
                            surname1 = item.APE_PAT,
                            surname2 = item.APE_NAT,
                            salary = item.REMUNERACION,
                            workerType = new WorkerType
                            {
                                code_core = item.TIPO_TRABAJADOR.ToString(),
                                description = item.DES_TRABAJADOR
                            },
                            status = item.STATUS,
                            countryOfBirth = item.PAIS_NACIMIENTO
                        });
                    }


                    WebServiceUtil webServiceUtil = new WebServiceUtil();
                    var URI_SendNotification = "https://lwlt-quotator-api.staging.devmente.com/quotation-request/request/" + _tipo_cotizacion + "/" + requestNotification.header.number;
                    var response_SendNotification = await webServiceUtil.CallApiService(JsonSerializer.Serialize(requestNotification), URI_SendNotification);

                    ELog.save(URI_SendNotification + Environment.NewLine + response_SendNotification.Body);

                    if (response_SendNotification.Status != HttpStatusCode.OK)
                    {
                        ELog.save("Error: caida de integración con devmente. "
                            + Environment.NewLine
                            + "No se pudo establecer conexión con URL " + URI_SendNotification);

                        responseVM.ErrorCode = 1;
                        responseVM.MessageError = "Hubo un error en el envió de la cotización a técnica. Favor de comunicarse con sistemas.";

                        return responseVM;
                    }

                    /*
                    foreach (var item in HttpContext.Current.Request.Files)
                    {
                        HttpPostedFile arch = HttpContext.Current.Request.Files[item.ToString()];

                        var objGetUrlUploadFilesRequest = new GetUrlUploadFilesRequest
                        {
                            number = data_request.Header.NUM_COTIZACION.ToString(),
                            comment = data_request.Header.COMENTARIO,
                            extension = arch.FileName.Split('.').Last(),
                            quotationType = _tipo_cotizacion, //"EMISION",
                            name = Path.GetFileNameWithoutExtension(arch.FileName)
                        };
                        var URI_GetUrlUploadFiles = "https://lwlt-quotator-api.staging.devmente.com/quotation-request/attachment/create";
                        var Response_GetUrlUploadFiles = await webServiceUtil.CallApiService(JsonHelper.Serialize(objGetUrlUploadFilesRequest), URI_GetUrlUploadFiles);

                        if (Response_GetUrlUploadFiles.Status == HttpStatusCode.OK)
                        {
                            var _resp_obj_UrlUpload = JsonHelper.Deserialize<GetUrlUploadFilesResponse>(Response_GetUrlUploadFiles.Body);
                            if (_resp_obj_UrlUpload.code == 200 && !string.IsNullOrWhiteSpace(_resp_obj_UrlUpload.data))
                            {
                                await webServiceUtil.invocarServicioWithFiles(string.Empty, _resp_obj_UrlUpload.data, arch);
                            }
                            else
                            {
                                responseVM.ErrorCode = 1;
                                responseVM.MessageError = "Hubo un error en el envió de la cotización a técnica. Favor de comunicarse con sistemas.";

                                return responseVM;
                            }
                        }
                        else
                        {
                            ELog.save("Error: caida de integración con devmente. " + Environment.NewLine + "No se pudo establecer conexión con URL " + URI_GetUrlUploadFiles);

                            responseVM.ErrorCode = 1;
                            responseVM.MessageError = "Hubo un error en el envió de la cotización a técnica. Favor de comunicarse con sistemas.";

                            return responseVM;
                        }
                    }
                    */

                }
            }
            catch (Exception)
            {
                responseVM.ErrorCode = 1;
                responseVM.MessageError = "Hubo un error en el envió de la cotización a técnica. Favor de comunicarse con sistemas.";
                //throw;
            }

            return responseVM;
        }

        private string GetSortableDateTime(DateTime dt)
        {
            var dateStr = String.Format("{0:s}", dt);
            return dateStr;
        }


    }
}
