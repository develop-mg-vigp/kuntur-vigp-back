using System;

namespace WSPlataforma.Entities.AgencyModel.BindingModel
{
    public class AgencyBM //datos de agenciamiento
    {
        public string BrokerId { get; set; } //Id de broker
        public string ChannelTypeId { get; set; }   //tipo de canal
        public string ContractorId { get; set; }    //Id de contratante
        public DateTime AgencyDate { get; set; }  //fecha de agenciamiento
        public string FileName { get; set; }    //nombre der archivo de carta de nombramiento
        public string ProductId { get; set; }

        public Int32 User { get; set; }    //usuario
    }
}
