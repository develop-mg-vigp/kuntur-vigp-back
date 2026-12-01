using System.Collections.Generic;

namespace WSPlataforma.Entities.ProspectModel.ViewModel
{
    /*
     * [MIGRACIÓN VIGP]: copiado sin cambios desde shared-kuntur-backend
     * (WSPlataforma.Entities/ProspectModel/ViewModel/ListProspectVM.cs).
     * Es el contrato de salida hacia el front: no renombrar propiedades.
     */
    public class ListProspectVM
    {
        public int ID_PROSPECT { get; set; }
        public string DOC_CONTRACTOR { get; set; }
        public string TYPE_DOC_CONTRACTOR { get; set; }
        public string NAME_CONTRACTOR { get; set; }
        public string DOC_INSURED { get; set; }
        public string TYPE_DOC_INSURED { get; set; }
        public string NAME_INSURED { get; set; }
        public string UPDATE_DATE { get; set; }
        public string COMMERCIAL_ADVISOR { get; set; }
        public string NID_ASCON { get; set; }
        public string ASESOR_COMERCIAL { get; set; }
        public string NINTERMED { get; set; }
        public string SRELATION { get; set; } // VIGP-KAFG 13/03/2025

        /*INI VIGP 17112025*/
        public int NRIESGON { get; set; }
        public int NIDECON_CONT { get; set; }
        public int NWC_CONT { get; set; }
        public int NESTADO_RIESGON { get; set; }
        public int NRIESGON_INSU { get; set; }
        public int NIDECON_INSU { get; set; }
        public int NWC_INSU { get; set; }
        public int NESTADO_RIESGON_INSU { get; set; }
        /*FIN VIGP 17112025*/

        public string DOCUMENTO_CONTRATANTE { get; set; }
    }

    // [MIGRACIÓN VIGP] Fase 1: copiado sin cambios del mismo archivo del legado (GetIntermeds).
    public class IntermedsVM
    {
        public int P_NCODE { get; set; }
        public string P_SMESSAGE { get; set; }
        public Dictionary<string, string> P_LIST { get; set; }
        public List<Intermeds> C_TABLE { get; set; }

        public class Intermeds
        {
            public string SNAME { get; set; }
            public string SUSER { get; set; }
            public string NINTERMED { get; set; }
            public string SCLIENT { get; set; }
        }
    }
}
