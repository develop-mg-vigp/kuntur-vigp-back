using System;
using System.Collections.Generic;

namespace WSPlataforma.Entities.PerfilamientoModel.ViewModel
{
    public class PerfilamientoVM
    {

        public string P_NID_COTIZACION { get; set; }
        public Int32 P_COD_ERR { get; set; }
        public string P_SUM_SCORING { get; set; }
        public string P_DESC_SCORING { get; set; }
        public string P_RECOMENDACION { get; set; }
        public string P_SMESSAGE { get; set; }
        public Int32 P_HAVE_SCORE { get; set; }
        public List<PefilamietoItemVM> P_PERFILAMIENTO_ITEMS_RESPONSE { get; set; }

    }

    public class PefilamietoItemVM
    {

        public int P_NQUESTION { get; set; }
        public string P_SANSWER { get; set; }
        public int P_NVALUE { get; set; }
        public string P_NOPTION { get; set; }

    }
}
