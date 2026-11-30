
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace WSPlataforma.SendNotifactionDevMente.Entities.Request
{
    [JsonConverter(typeof(JsonStringEnumConverter<SourcePlatform>))]
    public enum SourcePlatform
    {
        PD_LEGACY,
        PD_V2
    }

    public class SendNotificationTecnicaRequest
    {
        //public int codTipoTarifa { get; set; }
        //public int cantidadTrabajadores { get; set; }
        //public decimal MontoPlanilla { get; set; }
        //public int Frecuencia { get; set; }
        //public int CantidadObreros { get; set; }
        //public int CantidadObrerosAR { get; set; }
        //public int CantidadTrabajadoresMayor65Menor69 { get; set; }
        //public int CantidadTrabajadoresMenorIgual65 { get; set; }
        //public int NroCotizacion { get; set; }
        public Header header { get; set; }
        public Detail detail { get; set; }
    }

    public class GetUrlUploadFilesRequest
    {
        public string number { get; set; }
        public string comment { get; set; }
        public string extension { get; set; }
        public string quotationType { get; set; }
        public string name { get; set; }
    }


    public class Header
    {
        /// <summary>
        /// Plataforma de origen. Opcional: "PD_LEGACY" o "PD_V2".
        /// </summary>
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public SourcePlatform? sourcePlatform { get; set; }
        public List<ProposedComercialRate> proposedComercialRate { get; set; }
        public string brokerCode { get; set; }
        public string brokerName { get; set; }
        public string contractorCode { get; set; }
        public string contractorName { get; set; }
        public string economicActivityCode { get; set; }
        public string economicActivityName { get; set; }
        public string associatedEconomyActivityCode { get; set; }
        public string associatedEconomyActivityName { get; set; }
        public string user { get; set; }
        public string quotationRequestDate { get; set; }
        public string quotationSendedDate { get; set; }
        public string initialValidity { get; set; }
        public string endValidity { get; set; }
        public string number { get; set; }
        public string quotationType { get; set; }
        public string quotationRequestComment { get; set; }
        public string plan { get; set; }
    }
    public class ProposedComercialRate
    {
        public string description { get; set; }
        public double rate { get; set; }
    }
    public class WorkerType
    {
        public string code_core { get; set; }
        public string description { get; set; }
    }

    public class Payroll
    {
        public int id { get; set; }
        public string name { get; set; }
        public string surname1 { get; set; }
        public string surname2 { get; set; }
        public string documentType { get; set; }
        public string documentNumber { get; set; }
        public string birthDate { get; set; }
        public string gender { get; set; }
        public decimal salary { get; set; }
        public WorkerType workerType { get; set; }
        public string status { get; set; }
        public string countryOfBirth { get; set; }
    }

    public class Detail
    {
        public List<Payroll> payroll { get; set; }
        //public string riskCoverageRates { get; set; }
    }

    public class SendNotificationTecnicaResponse
    {
        public string Message { get; set; }
    }

    public class GetUrlUploadFilesResponse
    {
        public int code { get; set; }
        public string data { get; set; }
    }
}
