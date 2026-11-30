using System;
using System.Collections.Generic;

namespace WSPlataforma.Entities.PerfilamientoModel.BindingModel
{
    public class PerfilamientoBM
    {
        public Int32 P_NID_COTIZACION { get; set; }
        public Int32 P_NBRANCH { get; set; }
        public Int32 P_NPRODUCT { get; set; }
        public Int32 P_SCORING { get; set; }
        public Boolean P_UPDATE_PERFILAMIENTO { get; set; }
        public List<PefilamietoItem> P_PERFILAMIENTO_ITEMS { get; set; }

    }

    public class PefilamietoItem
    {

        public int P_NQUESTION { get; set; }
        public string P_SANSWER { get; set; }
        public int P_NVALUE { get; set; }
    }
}
