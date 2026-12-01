using System;

namespace WSPlataforma.Entities.WorksModel.BindingModel
{
    /*
     * [MIGRACIÓN VIGP]: copiado sin cambios desde shared-kuntur-backend (WSPlataforma.Entities/WorksModel/BindingModel/Works.cs).
     * Elementos de las listas que graban PostWorks, PostFamily y PostRelative. La lista completa se serializa a JSON
     * y se manda al SP, así que el nombre y tipo de cada propiedad es contrato con la BD: no renombrar ni agregar.
     * Lo que el front manda de más (P_NTYPE_CLIENT en trabajos, P_DINI_WORK/P_CHECK_LABORAL en familiares) se ignora, igual que en el legado.
     */
    public class Work
    {
        public Int32 P_NID_TRABAJOS { get; set; }
        public Int32 P_NID_COTIZACION { get; set; }
        public string P_SCLIENT { get; set; }
        public string P_SCENTRAL_WORK { get; set; }
        public string P_STYPE_ORGANIZATION { get; set; }
        public string P_SJOB_POSITION { get; set; }
        public Int32 P_NCODE { get; set; }
        public string P_DINI_WORK { get; set; }
        public string P_DFIN_WORK { get; set; }
        public Int32 P_NCURRENCY { get; set; }
        public double P_NSALARY { get; set; }
        public int P_CHECK_LAB { get; set; } // VIGP-KAFG 16/04/2025
    }

    //arjg
    public class FamilyPep
    {
        public Int32 P_NID_COTIZACION { get; set; }
        public string P_SCLIENT { get; set; }
        public Int32 P_NIDDOC_TYPE { get; set; }
        public string P_SIDDOC { get; set; }
        public Int32 P_NRELATIONSHIP { get; set; }
        public string P_SNAMES { get; set; }
        public string P_SLASTNAMES { get; set; }
        public string P_SPOST_PEP { get; set; }
        public Int32 P_NREL_PEP { get; set; }
        public Int32 P_NCONDITION_PEP { get; set; }
        public Int32 P_NCODE { get; set; }
        public string P_SDESCRIPTION_CODE { get; set; }
        public Int32 P_NTYPE_ORGANIZATION { get; set; }
        public string P_STYPE_ORGANIZATION { get; set; }
    }

    public class RelativePep
    {
        public Int32 P_NID_COTIZACION { get; set; }
        public string P_SCLIENT { get; set; }
        public Int32 P_NIDDOC_TYPE { get; set; }
        public string P_SIDDOC { get; set; }
        public Int32 P_NRELATIONSHIPS { get; set; }
        public string P_SNAMES { get; set; }
        public string P_SLASTNAMES { get; set; }
        public string P_SNATIONALITY { get; set; }
    }

    /// <summary>Respuesta de PostWorks / PostFamily / PostRelative (P_NCODE 0 = OK).</summary>
    public class ErrorCodeWorks
    {
        public Int32 P_NCODE { get; set; }
        public string P_MESSAGE { get; set; }
    }
}
