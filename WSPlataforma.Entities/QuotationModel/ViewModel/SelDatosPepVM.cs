using System;
using System.Collections.Generic;

namespace WSPlataforma.Entities.QuotationModel.ViewModel
{
    /*
     * [MIGRACIÓN VIGP]: copiado sin cambios desde shared-kuntur-backend
     * (WSPlataforma.Entities/QuotationModel/ViewModel/QuotationResponseVM.cs).
     * Filtros (cotización + cliente) y respuestas de las consultas PEP: declaración, familiares, parientes y trabajos.
     * Es contrato del front: no renombrar propiedades.
     */

    /// <summary>Filtro por cotización y cliente (SelDatosPEPVIGP y GetDatosWork).</summary>
    public class SelDatosPepBM
    {
        public int P_NID_COTIZACION { get; set; }
        public string P_SCLIENT { get; set; }
    }

    /// <summary>Filtro de GetDatosPepFam.</summary>
    public class SelDatosPepFamBM
    {
        public int P_NID_COTIZACION { get; set; }
        public string P_SCLIENT { get; set; }
    }

    /// <summary>Filtro de GetDatosPepRelatives.</summary>
    public class SelDatosPepRelativesBM
    {
        public int P_NID_COTIZACION { get; set; }
        public string P_SCLIENT { get; set; }
    }

    /// <summary>Declaración PEP guardada y estado de cada sección (1..6).</summary>
    public class SelDatosPepVM
    {
        public List<SelDatosPep> C_TABLE { get; set; }
        public int P_NSECCION_1 { get; set; }
        public int P_NSECCION_2 { get; set; }
        public int P_NSECCION_3 { get; set; }
        public int P_NSECCION_4 { get; set; }
        public int P_NSECCION_5 { get; set; }
        public int P_NSECCION_6 { get; set; }
        public int P_NCODE { get; set; }
        public string P_MESSAGE { get; set; }
    }

    public class SelDatosPep
    {
        public string SINMUEBLES { get; set; }
        public string SVEHICULOS { get; set; }
        public int NPRTCAPSOC { get; set; }
        public string SPRTCAPSOC_DET { get; set; }
        public int NANTPEN { get; set; }
        public int NANTJUD { get; set; }
        public int NANTPOL { get; set; }
        public int NLAVACT { get; set; }
        public int NVINAUT { get; set; }
        public string SDECJUR { get; set; }

        // VIGP-106
        public Int32 NING_ACT_LAB { get; set; }
        public Int32 NING_ACT_PROF { get; set; }
        public Int32 NING_ACT_FUENT_LIC { get; set; }
        public string SING_ACT_LAB_DET { get; set; }
        public string SING_ACT_PROF_DET { get; set; }
        public string SING_ACT_FUENT_LIC_DET { get; set; }
        // VIGP-106
    }

    /// <summary>Familiar PEP (GetDatosPepFam).</summary>
    public class FamOfPepVM
    {
        public Int32 P_NID_COTIZACION { get; set; }
        public string P_SCLIENT { get; set; }
        public Int32 P_NTYPE_CLIENT { get; set; }
        public string P_NTYPE_PEP { get; set; }
        public string P_NRELATIONSHIP { get; set; }
        public Int32 P_NRELATIONSHIPS { get; set; }
        public string P_SCLIENAME { get; set; }
        public string P_NTNUM_DOC { get; set; }
        public string P_SPOST_PEP { get; set; }
        public string P_SNAMES { get; set; }
        public string P_SLASTNAMES { get; set; }
        public Int32 P_NIDDOC_TYPE { get; set; }
        public string P_SIDDOC { get; set; }
        public Int32 P_NREL_PEP { get; set; }
        public Int32 P_NCONDITION_PEP { get; set; }
        public string P_STYPE_ORGANIZATION { get; set; }
        public string P_DINI_WORK { get; set; }  // VIGP-KAFG 16/07/2025
        public string P_DFIN_WORK { get; set; }  // VIGP-KAFG 16/07/2025
        public Int32 P_CHECK_LAB { get; set; }  // VIGP-KAFG 16/07/2025
        public Int32 P_NCODE { get; set; }
        public Int32 P_NTYPE_ORGANIZATION { get; set; }
        public string P_SDESCRIPTION_CODE { get; set; }
    }

    /// <summary>Pariente del PEP (GetDatosPepRelatives).</summary>
    public class RelativesOfPepVM
    {
        public Int32 P_NID_COTIZACION { get; set; }
        public string P_SCLIENT { get; set; }
        public Int32 P_NTYPE_CLIENT { get; set; }
        public string P_NTYPE_PEP { get; set; }
        public string P_NRELATIONSHIP { get; set; }
        public string P_SCLIENAME { get; set; }
        public string P_NTNUM_DOC { get; set; }
        public string P_SNATIONALITY { get; set; }
        public string P_SDESCRIPT { get; set; }
        public string P_SNAMES { get; set; }
        public string P_SLASTNAMES { get; set; }
        public Int32 P_NIDDOC_TYPE { get; set; }
        public string P_SIDDOC { get; set; }
        public Int32 P_NRELATIONSHIPS { get; set; }
    }

    /// <summary>Trabajo del PEP (GetDatosWork).</summary>
    public class WorkVM
    {
        public Int32 P_NID_TRABAJOS { get; set; }
        public Int32 P_NID_COTIZACION { get; set; }
        public int P_NTYPE_CLIENT { get; set; }
        public Int32 P_NTYPE_ORGANIZATION { get; set; } //arjg
        public string P_SCLIENT { get; set; }
        public string P_SCENTRAL_WORK { get; set; }
        public string P_STYPE_ORGANIZATION { get; set; }
        public string P_SJOB_POSITION { get; set; }
        public Int32 P_NCODE { get; set; }
        public string P_DINI_WORK { get; set; }
        public string P_DFIN_WORK { get; set; }
        public Int32 P_CHECK_LAB { get; set; }  // VIGP-KAFG 16/04/2025
        public string P_SCURRENCY { get; set; }
        public Int32 P_NCURRENCY { get; set; }
        public double P_NSALARY { get; set; }
        public Int32 P_NSECCION { get; set; }
        public string P_SMESSAGE { get; set; }
    }
}
