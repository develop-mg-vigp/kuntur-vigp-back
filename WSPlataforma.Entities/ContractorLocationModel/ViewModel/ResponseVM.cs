using System;

namespace WSPlataforma.Entities.ViewModel
{
    public class ResponseVM
    {
        public Int32 P_NCODE { get; set; }
        public string P_SMESSAGE { get; set; }
        public Int32 P_NTOTALROWS { get; set; }
        public Object GENERICLIST { get; set; }
        public string P_RESULT { get; set; }
    }
}
