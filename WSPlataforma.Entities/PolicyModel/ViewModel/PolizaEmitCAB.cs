using System;
using System.Collections.Generic;

namespace WSPlataforma.Entities.PolicyModel.ViewModel
{
    public class PolizaEmitCAB
    {
        public string NID_COTIZACION { get; set; }
        public string SCLIENT { get; set; }
        public string TIPO_DOCUMENTO { get; set; }
        public string TIPO_DES_DOCUMENTO { get; set; }
        public string NUM_DOCUMENTO { get; set; }
        public string COD_TIPO_PERSONA { get; set; }
        public string DES_TIPO_PERSONA { get; set; }
        public string NOMBRE_RAZON { get; set; }
        public string DIRECCION { get; set; }
        public string CORREO { get; set; }
        public string COD_TIPO_SEDE { get; set; }
        public string DES_TIPO_SEDE { get; set; }
        public string COD_SEDE { get; set; }
        public string DES_SEDE { get; set; }
        public string COD_MONEDA { get; set; }
        public string DES_MONEDA { get; set; }
        public string COD_DISTRITO { get; set; }
        public string DES_DISTRITO { get; set; }
        public string COD_DEPARTAMENTO { get; set; }
        public string DES_DEPARTAMENTO { get; set; }
        public string COD_PROVINCIA { get; set; }
        public string DES_PROVINCIA { get; set; }
        public string COD_ACT_ECONOMICA { get; set; }
        public string DES_ACT_ECONOMICA { get; set; }
        public string ACT_TECNICA { get; set; }
        public string DES_ACT_TECNICA { get; set; }
        public string MIN_SALUD { get; set; }
        public string MIN_SALUD_PR { get; set; }
        public string MIN_SALUD_AUT { get; set; }
        public string MIN_PENSION { get; set; }
        public string MINA { get; set; }
        public string POLIZA_MATRIZ { get; set; }
        public string FACTURA_ANTICIPADA { get; set; }
        public string SIN_TRAMA { get; set; }
        public string COD_TIPO_FACTURACION { get; set; }
        public string DES_TIPO_FACTURACION { get; set; }
        public string COBERTURA_ADICIONAL { get; set; }
        public string MIN_PENSION_PR { get; set; }
        public string MIN_PENSION_AUT { get; set; }
        public string MIN_VIDALEY { get; set; }
        public string MIN_VIDALEY_PR { get; set; }
        public string MIN_VIDALEY_AUT { get; set; }
        public DateTime? FECHA { get; set; }
        public string DELIMITACION { get; set; }
        public string TIP_RENOV { get; set; }
        public string DES_TIP_RENOV { get; set; }
        public string FREQ_PAGO { get; set; }
        public string DES_FREQ_PAGO { get; set; }
        public string ACT_TEC_VL { get; set; }
        public string DES_ACT_TEC_VL { get; set; }
        public string ACT_ECO_VL { get; set; }
        public string DES_ACT_ECO_VL { get; set; }
        public string TIP_COMISS { get; set; }
        public string DES_TIP_COMISS { get; set; }
        public string NID_PROC { get; set; } //MRC
        public string NCOMPANY_LNK { get; set; } // Mapfre
        public string SDES_COMPANY_LNK { get; set; } // Mapfre
        public string SCOTIZA_LNK { get; set; } // Mapfre
        public string SPOLICY_MPE { get; set; } // Mapfre
        public string COMENTARIO { get; set; }
        public List<string> RUTAS { get; set; }
        public string MENSAJE { get; set; }
        public string COD_ERR { get; set; }
        public string ESTADO_COT { get; set; }
        public string EFECTO_COTIZACION { get; set; }
        public string EXPIRACION_COTIZACION { get; set; }
        public string EFECTO_COTIZACION_VL { get; set; }
        public string EXPIRACION_COTIZACION_VL { get; set; }
        public string DSTARTDATE_ASEG_VL { get; set; }
        public string FECHA_REGISTRO { get; set; } //MRC
        public double NCOMISION_SAL_PR { get; set; } //MRC
        public string EFECTO_ASEGURADOS { get; set; }
        public string EXPIRACION_ASEGURADOS { get; set; }
        public string FECHA_EXCLUSION { get; set; }//Exclusion
        public int NBRANCH { get; set; } //MRC
        public int NPRODUCT { get; set; } //MRC
        public string NIDPLAN { get; set; }
        public string SDES_PLAN { get; set; }
        public string NID_TYPE_PROFILE { get; set; }
        public string SDES_TYPE_PROFILE { get; set; }
        public string NID_TYPE_PRODUCT { get; set; }
        public string SDES_TYPE_PRODUCT { get; set; }
        public string NID_TYPE_MODALITY { get; set; }
        public string DES_TYPE_MODALITY { get; set; }
        public string NPOLICY { get; set; }
        public int NREM_EXC { get; set; } //rq exc EH
        public string NTEMPORALITY { get; set; }
        public string NSCOPE { get; set; }
        public string NTYPE_LOCATION { get; set; }
        public string NLOCATION { get; set; }
        public string NMODULEC_TARIFARIO { get; set; }
        public string SDESCRIPT_TARIFARIO { get; set; }
        public string NTYPE_TRANSAC { get; set; }

        public int NTYPE_END { get; set; } //RQ MEJORAS ENDOSO EHH

        public int NID_TRAMITE { get; set; }
        public string SMAIL_EJECCOM { get; set; }
        public int SDEVOLPRI { get; set; }
        public bool NFLAG_COVERS { get; set; }
        public bool NFLAG_BENEFITS { get; set; }
        public bool NFLAG_ASSIST { get; set; }
        public bool NFLAG_SINIEST { get; set; }
        public bool NFLAG_ALCANC { get; set; }
        public bool NFLAG_TEMPOR { get; set; }
        public string SCLIENT_PROVIDER { get; set; }
        public string NNUM_CREDIT { get; set; }
        public string NNUM_CUOTA { get; set; }
        public string DFEC_OTORGAMIENTO { get; set; }
        public string NCAPITAL { get; set; }
        public string FECHA_NAC { get; set; }
        public string SID_DPS { get; set; }
        public string STOKEN_DPS { get; set; }
        public int NFLAG_PAY_DIRECTO { get; set; }
        public string idEstadoDPS { get; set; }
        public string EstadoDPS { get; set; }
        public string SID_TARIFARIO { get; set; }
        public string NVERSION_TARIFARIO { get; set; }
        public string SNAME_TARIFARIO { get; set; }
        public string NCOT_TARIFARIO { get; set; }
        public string DEFFECDATE { get; set; } // RI - FechaEfecto
        public string OCCUPATION { get; set; } //V.C.F.
        public Int32 SPOL_ESTADO { get; set; } // Polizas cliente estado GTE
        public Int32 SPOL_MATRIZ { get; set; } // Polizas cliente estado GTE
        public Int32 APROB_CLI { get; set; } // flag estado 
        public string ACTIVITY { get; set; } //V.C.F. V.2
        public Int32 NCOT_MIXTA { get; set; } //poliza mixta SCTR
        public Int64 SCIP_NUMBER_PEN { get; set; } //AVS INTERCONEXION SABSA 16/10/2023 
        public int NCIP_STATUS_PEN { get; set; }//AVS INTERCONEXION SABSA 16/10/2023 
        public Int64 SCIP_NUMBER_EPS { get; set; }//AVS INTERCONEXION SABSA 16/10/2023 
        public int NCIP_STATUS_EPS { get; set; }//AVS INTERCONEXION SABSA 16/10/2023 
        public string NID_PROC_SCTR { get; set; }//AVS INTERCONEXION SABSA 16/10/2023 
        public string NID_PROC_EPS { get; set; }//AVS INTERCONEXION SABSA 16/10/2023 
        public int NTYPE_PROCESO { get; set; } // GCAA
        public int NID_TARIFARIO { get; set; } // JDD RENTA ESTUDIANTIL
        public string STARIFARIO { get; set; } // JDD RENTA ESTUDIANTIL
        public int NPENSIONES_RE { get; set; } // JDD RENTA ESTUDIANTIL
        public int NASIG_COLEGIO { get; set; } // JDD RENTA ESTUDIANTIL
        public decimal NMONTO_PLANILLA { get; set; }
        public Int32 NTOT_ASEGURADOS { get; set; }
        public string SVALIDA_TRAMA { get; set; }
        public string STIPO_COTIZACION { get; set; }
        public string NTASA_CALCULADA { get; set; }
        public string NTASA_PROP { get; set; }
        public string NTASA_AUTOR { get; set; }
        public string ESTADO_MSG { get; set; }
        public int FLAG_IGV_AP_VG { get; set; } //AVS - COMISION PROPUESTA
        public int L_FLAG_PAGO_ADEL { get; set; } //ANGELICA
        public int L_FLAG_SECCION_DOC { get; set; } //ANGELICA
        public int P_NFLAG_DOC { get; set; } //ANGELICA
        public int NFLAG_STRAME { get; set; }
        public int NNULL_CODE { get; set; } //JDD SUSCRIPCION SCTR
        public int P_SIN_FACT { get; set; } = 0;//SIN FACTURACION VL
        public int P_NCARGA_ASEG { get; set; }
        public int NFLAG_RMV { get; set; }
        public int NTYPE_RMV { get; set; }
    }
}
