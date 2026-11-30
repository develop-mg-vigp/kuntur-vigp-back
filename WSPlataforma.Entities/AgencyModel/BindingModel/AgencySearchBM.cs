using System;

namespace WSPlataforma.Entities.AgencyModel.BindingModel
{
    public class AgencySearchBM
    {
        public string BrokerId { get; set; }    //Id de broker
        public string ChannelTypeId { get; set; }   //Id de tipo de canal

        public DateTime StartDate { get; set; }   //Fecha limite inferior
        public DateTime EndDate { get; set; }   //Fecha limite superior

        public int LimitPerpage { get; set; }   //número de registros a devolver
        public int PageNumber { get; set; }     //número de página
    }
}
