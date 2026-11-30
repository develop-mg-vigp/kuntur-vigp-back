using System.Collections.Generic;
namespace WSPlataforma.Entities.QuotationModel.ViewModel
{
    public class SalidaErrorBaseVM
    {
        public string P_MESSAGE { get; set; }
        public int P_COD_ERR { get; set; }
        public int P_FLAG_EXC { get; set; }
        public int flag { get; set; }
        public List<ErroresVM> errorList { get; set; } = new List<ErroresVM>();
        public List<ErroresVM> errorList2 { get; set; } = new List<ErroresVM>();
        public List<ChangesVM> changeList { get; set; } = new List<ChangesVM>();
        public int P_FLAG_TOPE { get; set; } //AVS - SVL - 85 - MEJORA VL
        public int P_NVAL_TRAMA_MASIVA { get; set; }
    }
    public class TopeRemVley
    {
        public int P_NCODE { get; set; }
        public string P_SMESSAGE { get; set; }
        public decimal P_NTOPE_REM { get; set; }
        public string P_NID_PROC { get; set; }
        public int P_NID_COTIZACION { get; set; }
    }
}
