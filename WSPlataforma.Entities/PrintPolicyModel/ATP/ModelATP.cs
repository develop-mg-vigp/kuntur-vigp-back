using System;
using System.Collections.Generic;

namespace WSPlataforma.Entities.PrintPolicyModel.ATP
{
    public class AseguradoATP
    {
        public object SFULLNAME { get; set; }
        public object SDOC_TYPE { get; set; }
        public object SADDRESS { get; set; }
        public object SNACION { get; set; }
        public object SBIRTHDATE { get; set; }
        public object SAGE { get; set; }
        public object STELEPH { get; set; }
        public object VINC_CONT { get; set; }
        public object SNUM_DOC { get; set; }
        public object SEMAIL { get; set; }
        public object SSEX { get; set; }
        public object SMOBILE { get; set; }
        public object SLAST_NAME { get; set; }
        public object LAST_NAME2 { get; set; }
        public object SNAME { get; set; }
        public object COND_SALUD { get; set; }
        public object STELEPPH { get; set; }
        public object SEST_CIVIL { get; set; }
        public object SDPTO { get; set; }
        public object PROV { get; set; }
        public object DIST { get; set; }
    }
    public class BeneficiarioATP
    {
        public object STYPE_DOC { get; set; }
        public object SNUM_DOC { get; set; }
        public object SLAST_NAME { get; set; }
        public object SLAST_NAME2 { get; set; }
        public object SNAME { get; set; }
        public object SPARENT { get; set; }
        public object SPORC_BENE { get; set; }
        public object DBIRTHDATE { get; set; }
    }

    public class ReportPagosAseguradoATP
    {
        public object NROW { get; set; }
        public object FEC1 { get; set; }
        public object CUO1 { get; set; }
        public object PRIM1 { get; set; }
        public object FEC2 { get; set; }
        public object CUO2 { get; set; }
        public object PRIM2 { get; set; }
        public object FEC3 { get; set; }
        public object CUO3 { get; set; }
        public object PRIM3 { get; set; }
        public object FEC4 { get; set; }
        public object CUO4 { get; set; }
        public object PRIM4 { get; set; }

    }
    public class BeneficiarioCepATP
    {
        public object STYPE_DOC { get; set; }
        public object SNUM_DOC { get; set; }
        public object SLAST_NAME { get; set; }
        public object SLAST_NAME2 { get; set; }
        public object SNAME { get; set; }
        public object SPARENT { get; set; }
        public object SPORC_BENE { get; set; }
        public object DBIRTHDATE { get; set; }
    }

    public class ComercializadorATP
    {
        public object SPHONE { get; set; }
        public object SEMAIL { get; set; }
        public object SWEB { get; set; }
        public object SHORPRE { get; set; }
        public object SHORATE { get; set; }
        public object SADDRESS { get; set; }
        public object SOFICINA { get; set; }
        public object SCLIENT_EMP { get; set; }
    }

    public class ContratanteATP
    {
        public object SFULLNAME { get; set; }
        public object SDOC_TYPE { get; set; }
        public object SADDRESS { get; set; }
        public object SNACION { get; set; }
        public object STELEPH { get; set; }
        public object SNUM_DOC { get; set; }
        public object SEMAIL { get; set; }
        public object SMOBILE { get; set; }
        public object SLAST_NAME { get; set; }
        public object SLAST_NAME2 { get; set; }
        public object SNAME { get; set; }
        public object DBIRTHDATE { get; set; }
        public object SOPCUPACION { get; set; }
        public object SSEX { get; set; }
        public object SEST_CIV { get; set; }
        public object SDPTO { get; set; }
        public object PROV { get; set; }
        public object DIST { get; set; }
        public object SBAJAMAIL_INDS { get; set; }
        public object SBAJAMAIL_INDN { get; set; }
    }
    public class CoverATP
    {
        public object SNAME { get; set; }
        public object SDESCRIP { get; set; }
        public object SUM_ASEG { get; set; }
    }
    public class CoverMainATP
    {
        public object SNAME { get; set; }
        public object SDESCRIP { get; set; }
        public object SUM_ASEG { get; set; }
        public object MONEDA { get; set; }
        public object COV_ADIC1 { get; set; }
        public object COV_ADIC2 { get; set; }
    }

    public class DocumentoATP
    {
        public int id { get; set; }
        public int nOrden { get; set; }
        public string nombre { get; set; }
        public string rutaTemplate { get; set; }
        public string rutaTmp { get; set; }
        public string rutaDestino { get; set; }
        public string nombreFinal { get; set; }
        public int estado { get; set; }
        public int copia { get; set; }
        public string nombreCD { get; set; }
    }

    public class MasterDataATP
    {
        public object NPOLICY { get; set; }
        public object DINI_VIG { get; set; }
        public object DFIN_VIG { get; set; }
        public object PRIMA_COMER_SEG { get; set; }
        public object PRIMA_COMER_AHO { get; set; }
        public object PRIMA_COMERCIAL { get; set; }
        public object PRIMA_IGV { get; set; }
        public object CRONOG_PAGO { get; set; }
        public object PERIOD_PAGO { get; set; }
        public object PRIMA_INTER { get; set; }
        public object ENTFIN_CUENTA_1 { get; set; }
        public object ENTFIN_CUENTA_CCI_1 { get; set; }
        public object ENTFIN_CUENTA_2 { get; set; }
        public object ENTFIN_CUENTA_CCI_2 { get; set; }
        public object FEC_PAG_ANT { get; set; }
        public object MES_RESC { get; set; }
        public object AGE_MIN_ING { get; set; }
        public object AGE_MAX_ING { get; set; }
        public object AGE_MAX_ING_DAYS { get; set; }
        public object AGE_PERM { get; set; }
        public object AGE_PERM_DAYS { get; set; }
        public object ESTADO_FREC { get; set; }
        public object OTROS_BENE { get; set; }
        public object COVERMAIN_SNAME { get; set; }
        public object PPRIMA_COMER_AHO { get; set; }
        public object PRIMA_COMER { get; set; }
        public object TCEA { get; set; }
        public object TEXT01 { get; set; }
        public object ENTFIN_SNAME { get; set; }
        public object RESC_MES { get; set; }
        public object DENOMINADO { get; set; }
        public object RNPDP { get; set; }
        public object WEB { get; set; }
        public object DFEC_CONT { get; set; }
        public object DFEC_ASEG { get; set; }
        public object SBS_CODE { get; set; }
        public object RESC_IMP_EXP { get; set; }
        public object MONEDA { get; set; }
        public object SCLIENT_EMP { get; set; }
        public List<ComercializadorATP> COMER { get; set; }
        public List<ContratanteATP> CONT { get; set; }
        public List<AseguradoATP> ASEG { get; set; }
        public List<BeneficiarioATP> BENE { get; set; }
        public List<BeneficiarioCepATP> BENECEP { get; set; }
        public List<RescateATP> RESC { get; set; }
        public List<CoverATP> COVER { get; set; }
        public List<CoverMainATP> COVERMAIN { get; set; }
        public List<ReportPagosAseguradoATP> PG { get; set; }


        public FirmaATP FIRMA { get; set; }
        // COMIENZO DE ENTIDADES PARA DOCUMENTO DPS
        public object A { get; set; } // TITULAR
        public object B { get; set; } // CÓNYUGE
        public object RA { get; set; } // TITULAR
        public object RB { get; set; } // CÓNYUGE
        public object DPSNOM { get; set; } // APELLIDOS Y NOMBRES
        public object DPSDNI { get; set; } // DOCUMENTO DE IDENTIDAD
        public object DPSDOMI { get; set; } // DOMICILIO
        public object DPSNAC { get; set; } // FECHA NACIMIENTO
        public object DPSDIST { get; set; } // DISTRITO
        public object DPSPROV { get; set; } // PROVINCIA
        public object DPSDEP { get; set; } // DEPARTAMENTO
        public object DPSSEX { get; set; } // SEXC
        public object DPSTF { get; set; } // FELÉFONO
        public object DPSCEL { get; set; } // CELULAR
        public object DPSOCUP { get; set; } // OCUPACION
        public object DPSESTCIV { get; set; } // ESTADO CIVIL
        public object DPSCORREO { get; set; } // CORREO ELECTRÓNICO
        public object DPSNUMSOLI { get; set; } // NUMERO DE SOLICITUD
        public object DPSDESCPROD { get; set; } // DESCRIPCIÓN DEL PRODUCTO
        public object C { get; set; } // SOLES
        public object D { get; set; } // DÓLARES
        public object DPSPRI_MEN { get; set; } // PRIMA_MENSUAL
        public object DPSVIG_AGE { get; set; } // NÚMERO_AÑOS
        public object E { get; set; } // PORCENTAJE_DEVOLUCION (100%)
        public object F { get; set; } // PORCENTAJE_DEVOLUCION (110%)
        public object G { get; set; } // PORCENTAJE_DEVOLUCION (120%)
        public object DPSIMPO_COBER { get; set; } // IMP. COBERTURA
        public object H { get; set; } // TALLA
        public object I { get; set; } // PESO
        public object J { get; set; } // FUMA (SI)
        public object K { get; set; } // FUMA (NO)
        public object L { get; set; } // INDICAR_COSUMO
        public object M { get; set; } // PRESIÓN (SI)
        public object N { get; set; } // PRESIÓN (NO)
        public object O { get; set; } // RESP_PRESIÓN (BAJO)
        public object P { get; set; } // RESP_PRESIÓN (NORMAL)
        public object Q { get; set; } // RESP_PRESIÓN (ALTO)
        public object R { get; set; } // RESP_PRESIÓN (IGNORA)
        public object S { get; set; } // CANCER (SI)
        public object T { get; set; } // CANCER (NO)
        public object U { get; set; } // INFARTO (SI)
        public object W { get; set; } // INFARTO (NO)
        public object X { get; set; } // GASTROINTESTINAL (SI)
        public object Y { get; set; } // GASTROINTESTINAL (NO)
        public object Z { get; set; } // VIAJAR (SI)
        public object AA { get; set; } // VIAJAR (NO)
        public object AB { get; set; } // DEPORTE_EXTREMO (SI)
        public object AC { get; set; } // DEPORTE_EXTREMO (NO)
        public object AD { get; set; } // CONTACTO_COVID (SI)
        public object AE { get; set; } // CONTACTO_COVID (NO)
        public object AF { get; set; } // COVID (SI)
        public object AG { get; set; } // COVID (NO)
        public object AH { get; set; } // HOSPITALIZACIÓN_COVID (SI)
        public object AI { get; set; } // HOSPITALIZACIÓN_COVID (NO)
        public object DPSDETA1 { get; set; } // RESP_HOSPITALIZACIÓN_COVID 

        // FIN DE ENTIDADES PARA DOCUMENTO DPS

        //INICIO DE LA DECLARACIÓN JURADA - Documento 9
        public object DATE_DECLARATION { get; set; }
        public object SCLINUMDOCU_CT { get; set; }
        public object SSTREET_CT { get; set; }
        public object SOCCUPATION_CT { get; set; }
        public object SCLIENAME_AS { get; set; }
        public object SCLINUMDOCU_AS { get; set; }
        public object SCLIENAME_CT { get; set; }
        public FirmaAseATP FIRMACO { get; set; } //FIRMA CONTRATANTE

    }

    public class RescateATP
    {
        public object MES { get; set; }
        public object TASA { get; set; }
        public object VALOR { get; set; }
        public object IMP_EXP { get; set; }
    }


    public class FirmaATP
    {
        public object FIRMA_NAME { get; set; }
        public object SIMILITUD_FACIAL { get; set; }
        public object DNI_FIRMA { get; set; }
        public object TEXTO_VERIFICACION { get; set; }
        public object VAL_VERIFICACION { get; set; }
        public object FECHA_FIRMA { get; set; }
        public object ALGORITMO_NAME { get; set; }
        public object URL_IMAGEN { get; set; }
        public object TIPO_VALIDACION { get; set; }
        public object CODIGO_VERIFICACION { get; set; }
        public object FOTO_RENIEC { get; set; }
        public object PARENTESCO { get; set; }
    }

    public class FirmaAseATP
    {
        public object FIRMA_NAME_AS { get; set; }
        public object SIMILITUD_FACIAL_AS { get; set; }
        public object DNI_FIRMA_AS { get; set; }
        public object TEXTO_VERIFICACION_AS { get; set; }
        public object VAL_VERIFICACION_AS { get; set; }
        public object FECHA_FIRMA_AS { get; set; }
        public object ALGORITMO_NAME_AS { get; set; }
        public object URL_IMAGEN_AS { get; set; }
        public object TIPO_VALIDACION_AS { get; set; }
        public object CODIGO_VERIFICACION_AS { get; set; }
        public object FOTO_RENIEC_AS { get; set; }
    }

    public class PolizaSuspension
    {
        public string SCARD { get; set; }
        public string SACTDATE { get; set; }
        public string SCLIENAME { get; set; }
        public string SLASTNAME { get; set; }
        public string SADDRESS { get; set; }
        public string SDISTRICT { get; set; }
        public string DLIMITDATE { get; set; }
        public string SPOLICYS { get; set; }
        public string SCLINUMDOCU { get; set; }
        public List<PolizaDetalleSuspension> DETAIL { get; set; }
    }

    public class PolizaDetalleSuspension
    {
        public Int64 NPOLICY { get; set; }
        public string SDOCU { get; set; }
        public string DSTART_DOC { get; set; }
        public string DEXPIR_DOC { get; set; }
        public string SCURRENCY { get; set; }
        public decimal NAMOUNT { get; set; }
    }

}
