using System;
using System.Collections.Generic;

namespace WSPlataforma.Entities.PolicyModel.ViewModel
{
    public class ResponseVM
    {
        public string P_NCODE { get; set; }
        public string P_SMESSAGE { get; set; }
        public string P_SCOD_CLIENT { get; set; }
        public string P_SURL_SISTEMA { get; set; }
        public Int32 P_NTOTALROWS { get; set; }
        //public List<ClientViewModel> EListClient { get; set; }
        public List<ErroresVM> EListErrores { get; set; }
        public string P_RESULT { get; set; }
        public Object GENERICLIST { get; set; }
        public string P_NCONSTANCIA { get; set; }
    }
}
