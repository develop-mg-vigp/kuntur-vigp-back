using System;

namespace WSPlataforma.Entities.SharedModel.ViewModel
{
    public class ResponseVM
    {
        public Int64 P_NIDUSER { get; set; }
        public Int64 P_NCODE { get; set; }
        public string P_SMESSAGE { get; set; }
        public string P_CAMPO { get; set; }
        public Object C_TABLE { get; set; }

    }
}