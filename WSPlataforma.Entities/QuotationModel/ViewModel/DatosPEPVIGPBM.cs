using System;
using System.Collections.Generic;

namespace WSPlataforma.Entities.QuotationModel.ViewModel
{
    /*
     * [MIGRACIÓN VIGP]: copiado sin cambios desde shared-kuntur-backend
     * (WSPlataforma.Entities/QuotationModel/ViewModel/QuotationResponseVM.cs, clases DatosPEPVIGPBM y WorkOfPepBM).
     * Entrada de InsUpdDatosPEPVIGP (declaración PEP por secciones). Es contrato del front: no renombrar propiedades.
     */
    public class DatosPEPVIGPBM
    {
        public Int32 P_NID_COTIZACION { get; set; }
        public string P_SCLIENT { get; set; }
        public Int32 P_NSECCION { get; set; }

        //TBL_PD_DATOS_PEP_DET
        public string P_SINMUEBLES { get; set; }
        public string P_SVEHICULOS { get; set; }
        public Int32 P_NPRTCAPSOC { get; set; }
        public string P_SPRTCAPSOC_DET { get; set; }
        public Int32 P_NANTPEN { get; set; }
        public Int32 P_NANTJUD { get; set; }
        public Int32 P_NANTPOL { get; set; }
        public Int32 P_NLAVACT { get; set; }
        public Int32 P_NVINAUT { get; set; }
        public string P_SDECJUR { get; set; }

        // VIGP-106
        public Int32 P_NING_ACT_LAB { get; set; }
        public Int32 P_NING_ACT_PROF { get; set; }
        public Int32 P_NING_ACT_FUENT_LIC { get; set; }
        public string P_SING_ACT_LAB_DET { get; set; }
        public string P_SING_ACT_PROF_DET { get; set; }
        public string P_SING_ACT_FUENT_LIC_DET { get; set; }
        // VIGP-106

        // TBL_PD_DATOS_PEP
        public Int32 P_NTYPE_CLIENT { get; set; }
        public Int32 P_NRELATIONSHIP { get; set; }
        public string P_SNAMES { get; set; }
        public string P_SCLIENAME { get; set; }
        public Int32 P_NIDDOC_TYPE { get; set; }
        public string P_SIDDOC { get; set; }
        public string P_DBIRTHDAT { get; set; }
        public Int32 P_NCIVILSTA { get; set; }
        public Int32 P_NNATIONALITY { get; set; }
        public string P_SRESIDENCIA { get; set; }
        public string P_ADDRESS { get; set; }
        public Int32 P_NCONDITION_PEP { get; set; }
        public string P_SORIGIN_CONDITION_PEP { get; set; }
        public List<WorkOfPepBM> P_WORK_LIST { get; set; }
        public string P_SJSON_WORKOFPEP { get; set; }
    }

    public class WorkOfPepBM
    {
        //TBL_PD_PEP_TRABAJOS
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
    }
}
