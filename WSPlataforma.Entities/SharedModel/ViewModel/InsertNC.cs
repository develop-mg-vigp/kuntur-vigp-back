using System;
using System.Collections.Generic;

namespace WSPlataforma.Entities.SharedModel.ViewModel
{
    public class ErrorCode
    {
        public Int32 P_COD_ERR { get; set; }
        public string P_MESSAGE { get; set; }
    }

    public class EntidadesNCTEMP
    {
        public List<itemNCTEMP> ListainsertNCTEMP { get; set; } = new List<itemNCTEMP>();
    }

    public class EntidadParcialVisa
    {
        public List<itemNCVisa> ListainsertNCVISA { get; set; }
    }

    public class EntidadParcialPF
    {
        public List<itemNCPF> ListainsertNCPF { get; set; }
    }

    public class AutoNidPay
    {
        public Int32 P_NIDPAYROLL { get; set; }
        public Int32 P_NIDPAYROLLDETAIL { get; set; }
        public Int32 P_COD_ERR { get; set; }
        public string P_MESSAGE { get; set; }
    }

}