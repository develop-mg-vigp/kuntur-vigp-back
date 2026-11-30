using System;

namespace WSPlataforma.Entities.PolicyModel.ViewModel
{
    public class PolizaEmitComer
    {
        public int TYPE_DOC_COMER { get; set; }
        public string DES_DOC_COMER { get; set; }
        public string DOC_COMER { get; set; }

        public string TIPO_CANAL { get; set; }
        public string CANAL { get; set; }
        public string SCLIENT { get; set; }

        public string COMERCIALIZADOR { get; set; }

        public string COMISION_SALUD { get; set; }
        public string COMISION_SALUD_PRO { get; set; }
        public string COMISION_SALUD_AUT { get; set; }

        public string COMISION_PENSION { get; set; }
        public string COMISION_PENSION_PRO { get; set; }
        public string COMISION_PENSION_AUT { get; set; }

        public string NSHARE { get; set; }

        public Int32 PRINCIPAL { get; set; }
        public string TYPE_INTERMEDIARY { get; set; }
        public string CODE_SBS { get; set; }
        public string NLOCAL { get; set; }
        public string NIDTYPECHANNEL { get; set; }
        public string NTIP_NCOMISSION { get; set; }
        public string NCORREDOR { get; set; }
        public string NINTERTYP { get; set; }
        public string NTYPE_PROCESO { get; set; } // GCAA 11/12/2023
        public string NINTERMED { get; set; } //AVS - AP Y COMISION
        public string DFIN_BROKER_REL { get; set; }
    }
}