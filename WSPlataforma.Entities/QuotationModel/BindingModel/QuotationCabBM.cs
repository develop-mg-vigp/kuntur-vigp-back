using System;
using System.Collections.Generic;
using WSPlataforma.Entities.Cliente360.BindingModel;
using WSPlataforma.Entities.MapfreIntegrationModel.BindingModel;

namespace WSPlataforma.Entities.QuotationModel.BindingModel
{
    public class QuotationCabBM
    {
        public string P_NFLAG_CONTACTCLIENT { get; set; } //RQ2024-332
        public string P_QUOTATIONNUMBER { get; set; }
        public string P_SCLIENT { get; set; }
        public Int32 P_NCURRENCY { get; set; }
        public Int32 P_NBRANCH { get; set; }
        public string P_DSTARTDATE { get; set; }
        public string P_DEXPIRDAT { get; set; }
        public string P_DSTARTDATE_ASE { get; set; }
        public string P_DEXPIRDAT_ASE { get; set; }
        public Int32 P_NIDCLIENTLOCATION { get; set; }
        public string P_SCOMMENT { get; set; }
        public string P_SRUTA { get; set; }
        public Int32 P_NUSERCODE { get; set; }
        public Int32 P_NACT_MINA { get; set; }
        public Nullable<Int32> P_NTIP_RENOV { get; set; }
        public Nullable<Int32> P_NPAYFREQ { get; set; }
        public string P_SCOD_ACTIVITY_TEC { get; set; }
        public string P_SCOD_CIUU { get; set; }
        public Int32 P_NPRODUCT { get; set; }
        public double P_NCOMISION_SAL_PR { get; set; }
        public Nullable<Int32> P_NTIP_NCOMISSION { get; set; }
        public string P_OCCUPATION { get; set; }    //V.C.F.
        public string P_ACTIVITY { get; set; }      //V.C.F. V.2
        public List<QuotationDetBM> QuotationDet { get; set; }
        public List<QuotizacionComBM> QuotationCom { get; set; }
        public List<QuotizacionColBM> QuotationCol { get; set; }
        public List<QuotizacionCliBM> QuotationCli { get; set; }
        public int? NumeroCotizacion { get; set; }
        public int? PolizaEditEndoso { get; set; } //OCBB ACC-PER
        public Int32 NumeroPoliza { get; set; } //OCBB ACC-PER
        public string STATUS_CHANGE_COMMENT { get; set; } // Comentario de recotización
        public Int32 P_NEPS { get; set; }
        public string P_QUOTATIONNUMBER_EPS { get; set; }
        public Int32 P_NPENDIENTE { get; set; } // estado del cliente Mapfre
        public CotizarBM cotizacionMapfre { get; set; }

        public string CodigoProceso { get; set; } //MRC
        public String TrxCode { get; set; } //MRC
        public int planId { get; set; }
        public int P_NCAMBIOPLAN { get; set; } // estado del cambio de plan propuesto

        //-Ini - Marcos Silverio
        // Inclusion - Renovacion - Declaración
        public string PlanSeleccionado { get; set; }
        public string PlanPropuesto { get; set; }
        public bool IsDeclare { get; set; }
        //-Fin - Marcos Silverio

        public int RetOP { get; set; }
        public string P_STRAN { get; set; }

        public int P_NREM_EXC { get; set; } // rq Exc EH
        public int P_DERIVA_RETRO { get; set; }//rq retroactividad ehh
        public int FlagCambioFecha { get; set; }
        public int? P_ESTADO { get; set; } // Pago adelantado

        public string P_NIDPLAN { get; set; }
        public Int32 P_NPOLIZA_MATRIZ { get; set; }
        public Int32 P_NTRABAJO_RIESGO { get; set; }
        public Int32 P_NPOLIZA_INDIVIDUAL { get; set; }
        public Int32 P_NFACTURA_ANTICIPADA { get; set; }
        public Int32 P_NFACTURA_VENCIDO { get; set; }
        public Int32 P_NFLAG_RMV { get; set; }
        public Int32 P_NTYPEFACT_VENCIDO { get; set; }
        public Int32 P_SFLAG_SIN_TRAMA { get; set; }
        public Int32 P_NCOBERTURA_ADICIONAL { get; set; }
        public string P_NTYPE_PROFILE { get; set; }
        public string P_NTYPE_PRODUCT { get; set; }
        public string P_NTYPE_MODALITY { get; set; }
        public string P_NCAPITAL_PRO { get; set; }
        public string P_NTIPO_FACTURACION { get; set; }
        public int PolizaEditAsegurados { get; set; }
        public int codAplicacion { get; set; }

        public Int32? P_NTEMPORALITY { get; set; } // Cantidad de horas
        public Int32? P_NSCOPE { get; set; } // Código de alcance
        public Int32? P_NTYPE_LOCATION { get; set; } // Código de tipo de ubigeo (nacional / inter)
        public Int32? P_NLOCATION { get; set; } // Código de UBIGEO (departamento / pais)
        public Int32? P_NDERIVA_TECNICA { get; set; }
        public Int32? P_NMODULEC_TARIFARIO { get; set; } // Plan del tarifario
        public string P_SDESCRIPT_TARIFARIO { get; set; } // Descripcion del plan del tarifario

        /*para trámite y mejoras endoso -ehh*/
        public int recotizacion { get; set; }
        public int TipoEndoso { get; set; } = 0;
        public string SMAIL_EJECCOM { get; set; }
        public long P_NID_TRAMITE { get; set; }
        public int P_DEVOLVPRI { get; set; }/**/

        // RQ - Perfil Nuevo - Comercial Exclusivo
        public int flagComerExclu { get; set; }
        //public String P_STIPO_APP { get; set; }       //RI

        // parametros nuevos para vida individual
        public string P_SCLIENT_PROVIDER { get; set; }
        public Int64 P_NNUM_CREDIT { get; set; } // Cambio tipo de variable
        public int P_NNUM_CUOTA { get; set; }
        public string P_DFEC_OTORGAMIENTO { get; set; }
        public double P_NCAPITAL { get; set; }
        public string P_SAPLICACION { get; set; }
        public string P_STIMEREN { get; set; }
        //DPS
        public string P_SID_DPS { get; set; }
        public string P_STOKEN_DPS { get; set; }
        public string P_TASA_SEGURO { get; set; }
        public string P_TASA_AHORRO { get; set; }
        public string P_CUMULO_MAX { get; set; }
        // Poliza Matriz Gestion Estado -VL
        public Int32 FlagCotEstado { get; set; } //1 para generar tramite y cotización sin info en cotización det
        public Int32 P_SPOL_ESTADO { get; set; }
        public Int32 P_SPOL_MATRIZ { get; set; }
        public Int32 P_APROB_CLI { get; set; }

        public Int32 P_NCOT_MIXTA { get; set; } //poliza mixta SCTR

        public Int32 P_NFLAG_UPD { get; set; } //1 renovacion upd, 2 declaracion upd , 0 no actualiza //MEJORAS CIIU VL

        public int? NumeroOperacion { get; set; } // Numero CIP
        public string P_SISCLIENT_GBD { get; set; } // ED - RETROACTIVIDAD 22092023
        public int sctrSALUD { get; set; } //AVS - INTERCONEXION SABSA 
        public int sctrPENSION { get; set; }
        public int flagComisionPension { get; set; } //AVS - INTERCONEXION SABSA
        public int flagComisionSalud { get; set; } //AVS - INTERCONEXION SABSA
        public string P_NID_TARIFF { get; set; }
        public string P_NID_TARIFFPLAN { get; set; } // VIGP-KAFG 26/02/2025
        public string P_NID_TARIFFPLAN_VERSION { get; set; } // VIGP-KAFG 26/02/2025
        public string P_NVERSION_TARIFF { get; set; }
        public Int32 P_NPENSIONES_RE { get; set; }
        public Int32 P_NASIG_COLEGIO { get; set; }
        public double P_MAX_PENSION { get; set; }
        public Int32 P_TOT_ASEGURADOS { get; set; }
        public string P_NID_PROC_ANT { get; set; }
        public Int32 P_NID_TARIFARIO { get; set; }
        public string P_STARIFARIO { get; set; }
        public Int32 P_NSAVING_TIME { get; set; } // VIGP
        public Int32 P_CONTRIBUTION { get; set; } // VIGP
        public double P_NFUNDS { get; set; } // VIGP
        public string P_DEFFECT_PRELIMINARY { get; set; } // VIGP
        public string P_DDATE_FUND { get; set; } // VIGP
        public List<aseguradoMas> List_beneficiary { get; set; } // VIGP
        public string is_benef_direct { get; set; } // VIGP - DGC
        public int P_NID_PROSPECT { get; set; } // VIGP
        public double P_NUNIQUE_PREMIUM { get; set; } // VIGP
        public double P_NMONTHLY_PREMIUM { get; set; } // VIGP
        public double P_NEFFECTRATE { get; set; } // VIGP
        public int flagIGV_Comision { get; set; } //AVS - COMISION
        public int? flagRenovModi { get; set; } //AVS - COMISION
        public List<intermediariosBM> P_INTERMEDIARIOS_EPS { get; set; }
        public string P_UserName { get; set; }
        public string P_NPOLICY_SALUD { get; set; }
        public int P_FLAG_PRIM_MIN { get; set; }
        public string P_SCUSTOM_NAME { get; set; } //RQ2024-180
        public string P_NFLAG_DOC { get; set; } //ANGELICA

        public string P_SCOMERCIALNAME { get; set; }
        public string P_FLAG_SIN_FACTURACION { get; set; }


        public string P_SCLIENT_TYPE { get; set; }
        public decimal P_NMONTO_TOTAL { get; set; }
        public string P_FACT_VENCIDO { get; set; }
        public int P_NATTACH { get; set; }
        public int P_NCHANGE_ACTIVITY { get; set; }
        public int P_NCHANGE_MINA { get; set; }
        public int P_NCHANGE_AGENCY { get; set; }
        public int P_NPROFILE { get; set; }
        public int P_NNULLCODE { get; set; }
        public int P_ISCOTIZACION { get; set; }
        public Int32 NFLAG_SIN_FACT { get; set; } = 0;
        public int P_SIN_FACT { get; set; } = 0;
        public string P_SAPROB { get; set; } //SCTR-1199
        public int P_TIPO { get; set; } //SCTR-1199
        public int P_SESTADO { get; set; } //SCTR-1199
        public int? P_FACT_ACUMULADA { get; set; } = 0; //--FIX-RMV-AVS
        public int? P_FACT_MIXTA { get; set; } = 0;//--FIX-RMV-AVS
    }

    public class GetTrama
    {
        public string contratante { get; set; }
        public string ruc { get; set; }
        public string moneda { get; set; }
        public string cotizacion { get; set; }
        public string sclient { get; set; }
        public string operacion { get; set; }
        public string movimiento { get; set; }
        public string poliza { get; set; }
    }

    public class dataQuotation_EPS //AVS - INTERCONEXION SABSA
    {

        public string codigoCotizacion { get; set; }
        public int codigoRamo { get; set; }
        public string codigoProceso { get; set; }
        public string codigoContrato { get; set; }
        public string fechaEfecto { get; set; }
        public string fechaExpiracion { get; set; }
        public string fechaRegistro { get; set; }
        public string codigoActividadTecnica { get; set; }
        public string codigoSubActividadTecnica { get; set; }
        public string ubigeo { get; set; }
        public int primaMinima { get; set; }
        public int primaMinimaPropuesta { get; set; }
        public bool asignacionActividadAltoRiesgo { get; set; }
        public string codigoMoneda { get; set; }
        public string codigoEstadoCotizacion { get; set; }
        public string codigoUsuarioRegistro { get; set; }
        public double primaComercial { get; set; }
        public double igv { get; set; }
        public double derechoEmision { get; set; }
        public double primaTotal { get; set; }
        public string comentario { get; set; }
        public List<contratanteBM> contratante { get; set; }
        public List<intermediariosBM> intermediarios { get; set; }
        public List<riesgosBM> riesgos { get; set; }

    }

    public class QuotizacionColBM
    {
        public string sclient { get; set; }
        public string tipDoc { get; set; }
        public string document { get; set; }
        public string legalName { get; set; }
        public int nid_cotizacion { get; set; }
    }

    public class obtValidacionPerfil
    {
        public int? perfil { get; set; }
        public int? ramo { get; set; }
        public string tipo { get; set; }
        public int? nid_cotizacion { get; set; }
    }
}
