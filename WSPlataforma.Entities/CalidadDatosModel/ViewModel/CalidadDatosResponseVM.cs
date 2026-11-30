using System.Collections.Generic;
using WSPlataforma.Entities.Cliente360.ViewModel;

namespace WSPlataforma.Entities.CalidadDatosModel.ViewModel
{
    public class CalidadDatosResponseVM
    {
        public string P_NCODE { get; set; }
        public string P_NORIGIN { get; set; }
        public string P_SMESSAGE { get; set; }
        public string P_SCOD_CLIENT { get; set; }
        public string P_SURL_SISTEMA { get; set; }
        public string P_NIDCM { get; set; }
        public string P_UNDERAGE { get; set; }
        public List<clientList> EListClient { get; set; }
        public List<errorList> EListErrores { get; set; }
        public ValidError VALIDERROR { get; set; }
        //public object DATA { get; set; }
        public string P_NPENDIENTE { get; set; }
    }

    public class ValidError
    {
        public string SVAL { get; set; }
        public string SERROR { get; set; }
        public string SAPEPAT { get; set; }
        public string SAPEMAT { get; set; }
        public string SPRINOM { get; set; }
        public string SSEGNOM { get; set; }
        public string SGENERO { get; set; }
        public string SFECHNAC { get; set; }
    }

    public class clientList : othersData
    {
        public string P_SCLIENT { get; set; }
        public string P_NCODE { get; set; }
        public string P_SMESSAGE { get; set; }
        public string P_NIDDOC_TYPE { get; set; }
        public string P_SIDDOC { get; set; }
        public string P_DIG_VERIFICACION { get; set; }
        public string P_NUSERCODE { get; set; }
        public string P_SFIRSTNAME { get; set; }
        public string P_SLASTNAME { get; set; }
        public string P_SLASTNAME2 { get; set; }
        public string P_APELLIDO_CASADA { get; set; }
        public string P_SSEXCLIEN { get; set; }
        public string P_NINCAPACITY { get; set; }
        public string P_NINCAP_COD { get; set; }
        public string P_DBIRTHDAT { get; set; }
        public string P_DINCAPACITY { get; set; }
        public string P_NHEALTH_ORG { get; set; }
        public string P_DDEATHDAT { get; set; }
        public string P_DWEDD { get; set; }
        public string P_SACCOUNT_IN { get; set; }
        public string P_NINVOICING { get; set; }
        public string P_NSPECIALITY { get; set; }
        public string P_NCIVILSTA { get; set; }
        public string P_DAPROBDATE { get; set; }
        public string P_SBLOCKADE { get; set; }
        public string P_NCLASS { get; set; }
        public string P_DDRIVERDAT { get; set; }
        public string P_NHEIGHT { get; set; }
        public string P_NHOUSE_TYPE { get; set; }
        public string P_SLICENSE { get; set; }
        public string P_NNOTENUM { get; set; }
        public string P_NQ_CARS { get; set; }
        public string P_NQ_CHILD { get; set; }
        public string P_NRATE { get; set; }
        public string P_STAX_CODE { get; set; }
        public string P_SSMOKING { get; set; }
        public string P_SCUIT { get; set; }
        public string P_NTITLE { get; set; }
        public string P_NWEIGHT { get; set; }
        public string P_SAUTO_CHAR { get; set; }
        public string P_SCREDIT_CARD { get; set; }
        public string P_NECONOMIC_L { get; set; }
        public string P_NEMPL_QUA { get; set; }
        public string P_NIMAGENUM { get; set; }
        public string P_NAREA { get; set; }
        public string P_DDRIVEXPDAT { get; set; }
        public string P_NTYPDRIVER { get; set; }
        public string P_NDISABILITY { get; set; }
        public string P_NLIMITDRIV { get; set; }
        public string P_SLEGALNAME { get; set; }
        public string P_NAFP { get; set; }
        public string P_SBILL_IND { get; set; }
        public string P_NNATIONALITY { get; set; }
        public string P_SDIGIT { get; set; }
        public string P_DRETIREMENT { get; set; }
        public string P_DINDEPENDANT { get; set; }
        public string P_DDEPENDANT { get; set; }
        public string P_NMAILINGPREF { get; set; }
        public string P_NLANGUAGE { get; set; }
        public string P_SLEFTHANDED { get; set; }
        public string P_SBLOCKLAFT { get; set; }
        public string P_SISCLIENT_IND { get; set; }
        public string P_SISRENIEC_IND { get; set; }
        public string P_NCLIENT_SEG { get; set; }
        public string P_NCLIENT_SEG_DESCRIP { get; set; }
        public string P_SPOLIZA_ELECT_IND { get; set; }
        public string P_TI_DOC_SUSTENT { get; set; }
        public string P_NU_DOC_SUSTENT { get; set; }
        public string P_COD_UBIG_DEP_NAC { get; set; }
        public string P_COD_UBIG_PROV_NAC { get; set; }
        public string P_COD_UBIG_DIST_NAC { get; set; }
        public string P_DEPARTAMENTO_NACIMIENTO { get; set; }
        public string P_PROVINCIA_NACIMIENTO { get; set; }
        public string P_DISTRITO_NACIMIENTO { get; set; }
        public string P_NOMBRE_PADRE { get; set; }
        public string P_NOMBRE_MADRE { get; set; }
        public string P_FECHA_INSC { get; set; }
        public string P_FECHA_EXPEDICION { get; set; }
        public string P_CONSTANCIA_VOTACION { get; set; }
        public string P_RESTRICCION { get; set; }
        public string P_DCOMPDATE { get; set; }
        public string P_NPERSON_TYP { get; set; }
        public string P_SNOMUSUARIO { get; set; }
        public string P_COD_CUSPP { get; set; }
        public string P_SPROTEG_DATOS_IND { get; set; }
        public string P_SGRADO_INSTRUCCION { get; set; }
        public string P_FOTO_RENIEC { get; set; }
        public string P_FIRMA_RENIEC { get; set; }
        public string P_ORIGEN_DATA { get; set; }
        public string P_SSISTEMA { get; set; }
        public string P_SISSEACSA_IND { get; set; }
        public string P_SISCLIENT_GBD { get; set; }
        public string P_SISCLIENT_INTERME { get; set; }
        public string P_SISCLIENT_CONTRA { get; set; }
        public string P_SISCORREDOR_IND { get; set; }
        public string P_NCANT_TRABAJADORES { get; set; }
        public string P_NCANT_USUARIOS { get; set; }
        public string P_SCOD_SBS { get; set; }
        public string P_SISCONSE_CLAUS_IND { get; set; }
        public string P_NID_SECTOR_EMPRESA { get; set; }
        public string P_NID_AREA_RESPO { get; set; }
        public string P_DFECHA_RECEP_FACTU { get; set; }
        public string P_SVENTACONSORCIO_IND { get; set; }
        public string P_SPARTIDA_ELECTRONICA { get; set; }
        public string P_SNAME_COMERCIAL { get; set; }
        public string P_DFE_ANIVERSARIO { get; set; }
        public string P_SLIDER_CONSORCIO { get; set; }
        public string P_SISCLIENT_CRITICO { get; set; }
        public string P_SBAJAMAIL_IND { get; set; }
        public string P_SREGIST { get; set; }
        public string P_NHOMOLOG { get; set; }
        public string P_SSOURCEHOMOLOG { get; set; }
        public string P_SLASTNAME2_CONCAT { get; set; }
        public string P_SCONDDOMICILIO { get; set; }
        public string P_SESTADOCONTR { get; set; }
        public List<EListAddresClient> EListAddresClient { get; set; }
        public List<EListPhoneClient> EListPhoneClient { get; set; }
        public List<EListEmailClient> EListEmailClient { get; set; }
        public List<EListContactClient> EListContactClient { get; set; }
        public List<EListCIIUClient> EListCIIUClient { get; set; }
        public List<EListHistoryClient> EListHistoryClient { get; set; }
        //public object elistInfoBancariaClient { get; set; }
        //public object elistDocumentosClient { get; set; }
    }

    public class othersData
    {
        public string P_SSEXCLIEN_TRAMA { get; set; }
        public string P_SE_MAIL { get; set; }
        public string P_SPHONE { get; set; }
        public string P_SMODULEC { get; set; }
        public string P_NID_PROC { get; set; }
        public string P_TIPOPER { get; set; }
        public string P_NRENTAMOUNT { get; set; }

    }

    public class errorList
    {
        public string CODIGO_ERROR { get; set; }
        public string MENSAJE_ERROR { get; set; }

    }
}
