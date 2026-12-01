using System;

namespace WSPlataforma.Entities.ProspectModel.BindingModel
{
    /*
     * [MIGRACIÓN VIGP]: copiado sin cambios desde shared-kuntur-backend
     * (WSPlataforma.Entities/ProspectModel/BindingModel/ProspectClientBM.cs).
     * Es el contrato de entrada del front: no renombrar propiedades.
     * Las demás clases de ese archivo (ConsultProspectBM, IntermedsBM, ...) se agregan
     * aquí a medida que se migren los endpoints que las usan.
     */
    public class ProspectClientBM
    {
        public int P_NID_PROSPECT { get; set; }
        public int P_NCHANNEL { get; set; }
        public Int16 P_NBRANCH { get; set; }
        public Int32 P_NPRODUCT { get; set; }
        public string P_SCLIENT { get; set; }
        public Int16 P_NCURRENCY { get; set; }

        public Int16 P_NFILTER { get; set; }
        public Int64 P_NADVISER { get; set; }
        public Int64 P_NSUPERVISOR { get; set; }
        public Int64 P_NBOSS { get; set; }

        public Int64 P_NIDUSERA { get; set; }

        public Int16 P_NTYPE_CLIENT { get; set; }
        public Int16 P_NTYPE_DOCUMENT { get; set; }
        public string P_SNUMBER_DOCUMENT { get; set; }
        public string P_SNAMES { get; set; }
        public string P_SLASTNAME { get; set; }

        public string P_SLASTNAME2 { get; set; }
        public DateTime P_DDATEBIRTHDAY { get; set; }
        public Int16 P_NID_SEX { get; set; }
        public Int16 P_NID_EXECUTIVE_C { get; set; }
        public Int16 P_NID_STATE_D { get; set; }

        public Int16 P_NID_NATION { get; set; }
        public string P_SCELLPHONE { get; set; }
        public string P_SEMAIL { get; set; }
        public string P_SADDRESS { get; set; }
        public Int16 P_NID_DPTO { get; set; }

        public Int16 P_NID_PROV { get; set; }
        public Int32 P_NID_DIST { get; set; }
        public Int16 P_NID_ASCON { get; set; }
        public DateTime P_DNULLDATE { get; set; }
        public DateTime P_DCOMPDATE { get; set; }
        public int P_USER { get; set; }
        public string P_SUSERNAME { get; set; }
        public string P_SRELATION { get; set; }
        public int P_CODIGO_JEFE { get; set; }

        public int P_REG_CONTRACTOR { get; set; }
        public int P_REG_INSURED { get; set; }

        public int P_NPROFILE { get; set; }
        public int P_NIDUSER { get; set; }
        public int P_NID_COTIZACION { get; set; }
        public string P_NID_PROC { get; set; }
        public int P_TYPE_ACTION { get; set; }
        public int P_NREG_NEGATIVE { get; set; } /*VIGP 17112025*/
        public int P_NIDECON { get; set; } /*VIGP 17112025*/
        public int P_WC { get; set; } /*VIGP 17112025*/
        public int P_OBSERVED { get; set; } /*VIGP 17112025*/
    }

    // [MIGRACIÓN VIGP] Fase 1 (prospectos): copiados sin cambios del mismo archivo del legado.

    public class ConsultProspectBM
    {
        public string P_SNUMBER_DOCUMENT { get; set; }
        public int P_NTYPE_CLIENT { get; set; }
    }

    public class ConsultDataComplementaryBM
    {
        public string P_SNUMBER_DOCUMENT { get; set; }
        public int P_NTYPE_CLIENT { get; set; }
        public int? P_NID_PROSPECT { get; set; } // VIGP-KAFG 04/04/2025
        public int? P_NID_COTIZACION { get; set; }   // VIGP-KAFG 02/04/2025
    }

    public class ProspectClientAddressBM
    {
        public string P_SRECTYPE { get; set; }
        public string P_NRECOWNER { get; set; }
        public string P_NIDDOC_TYPE { get; set; }
        public string P_SIDDOC { get; set; }
        public string P_NUSERCODE { get; set; }
        public string P_NPROVINCE { get; set; }
        public string P_NLOCAL { get; set; }
        public string P_NMUNICIPALITY { get; set; }
        public string P_SNOM_DIRECCION { get; set; }
        public string P_SREFERENCE { get; set; }
        public string P_NCOUNTRY { get; set; }
        public string P_SORIGEN { get; set; }

        // Optionals
        public string P_STI_ACCION { get; set; }
        public string P_DEFFECDATE { get; set; }
        public string P_SSTREET { get; set; }
        public string P_SZONE { get; set; }
        public string P_SCERTYPE { get; set; }
        public string P_SE_MAIL { get; set; }
        public string P_NLAT_SECOND { get; set; }
        public string P_NLON_SECOND { get; set; }
        public string P_NLAT_COORD { get; set; }
        public string P_NLON_COORD { get; set; }
        public string P_NCONTRAT { get; set; }
        public string P_NLAT_CARDIN { get; set; }
        public string P_NLAT_MINUTE { get; set; }
        public string P_NLON_CARDIN { get; set; }
        public string P_NLON_MINUTE { get; set; }
        public string P_NCERTIF { get; set; }
        public string P_NCLAIM { get; set; }
        public string P_NPOLICY { get; set; }
        public string P_NZIP_CODE { get; set; }
        public string P_NLAT_GRADE { get; set; }
        public string P_NLON_GRADE { get; set; }
        public string P_NBK_AGENCY { get; set; }
        public string P_NBANK_CODE { get; set; }
        public string P_NBRANCH { get; set; }
        public string P_NOFFICE { get; set; }
        public string P_NPRODUCT { get; set; }
        public string P_SBUILD { get; set; }
        public string P_NFLOOR { get; set; }
        public string P_SDEPARTMENT { get; set; }
        public string P_SPOPULATION { get; set; }
        public string P_SINFOR { get; set; }
        public string P_SPOBOX { get; set; }
        public string P_SDESCADD { get; set; }
        public string P_NCOD_AGREE { get; set; }
        public string P_STI_DIRE { get; set; }
        public string P_SNUM_DIRECCION { get; set; }
        public string P_STI_BLOCKCHALET { get; set; }
        public string P_SBLOCKCHALET { get; set; }
        public string P_STI_INTERIOR { get; set; }
        public string P_SNUM_INTERIOR { get; set; }
        public string P_STI_CJHT { get; set; }
        public string P_SNOM_CJHT { get; set; }
        public string P_SETAPA { get; set; }
        public string P_SMANZANA { get; set; }
        public string P_SLOTE { get; set; }
        public string P_SCOD_DEP_UBI_DOM { get; set; }
        public string P_SCOD_PRO_UBI_DOM { get; set; }
        public string P_SCOD_DIS_UBI_DOM { get; set; }
        public string P_SDES_DEP_DOM { get; set; }
        public string P_SDES_PRO_DOM { get; set; }
        public string P_SDES_DIS_DOM { get; set; }
        public string P_SISRENIEC_IND { get; set; }
        public string P_SKEYADDRESS { get; set; }
        public string P_NROW { get; set; }
    }

    public class IntermedsBM
    {
        public string P_NINTERMED { get; set; }
    }

    public class ReasignBM
    {
        public long P_NID_PROSPECT { get; set; }
        public string P_NINTERMED { get; set; }
    }

    /* INI VIGP 17112025 */
    public class ApproveRegNegBM
    {
        public int P_NID_PROSPECT { get; set; }
        public int P_NESTADO_RIESGON { get; set; }
        public string P_COMENTARIO { get; set; }
    }
    /* FIN VIGP 17112025 */
}
