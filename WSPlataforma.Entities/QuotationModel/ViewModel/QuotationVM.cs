using System;
using System.Collections.Generic;
using WSPlataforma.Entities.Cliente360.BindingModel;

namespace WSPlataforma.Entities.QuotationModel.ViewModel
{
    /// <summary>
    /// Datos de la cotización
    /// </summary>
    public class QuotationVM
    {
        /// <summary>
        /// Número de cotización
        /// </summary>
        public string QuotationNumber { get; set; }
        /// <summary>
        /// Número de poliza
        /// </summary>
        public string PolicyNumber { get; set; }
        /// <summary>
        /// Productos
        /// </summary>
        public string ProductName { get; set; }
        /// <summary>
        /// Nro Proceso
        /// </summary>
        public string NroProcess { get; set; }
        /// <summary>
        /// Tipo de transaccion
        /// </summary>
        public string TypeTransac { get; set; }
        /// <summary>
        /// Tipo de documento del contratante
        /// </summary>
        public string ContractorDocumentTypeName { get; set; }
        /// <summary>
        /// Número de documento del contratante
        /// </summary>
        public string ContractorDocumentNumber { get; set; }
        /// <summary>
        /// Nombre del contratante
        /// </summary>
        public string ContractorFullName { get; set; }
        /// <summary>
        /// Primas mínimas
        /// </summary>
        public string MinimalPremium { get; set; }
        /// <summary>
        /// Cantidad de trabajadores
        /// </summary>
        public string WorkersCount { get; set; }
        /// <summary>
        /// Monto de planilla
        /// </summary>
        public string Payroll { get; set; }
        /// <summary>
        /// Tasas de la cotización
        /// </summary>
        public string Rate { get; set; }

        /// <summary>
        /// Tipo de documento del broker
        /// </summary>
        public string BrokerDocumentTypeName { get; set; }
        /// <summary>
        /// Número de documento del broker
        /// </summary>
        public string BrokerDocumentNumber { get; set; }
        /// <summary>
        /// Nombre del broker
        /// </summary>
        public string BrokerFullName { get; set; }
        /// <summary>
        /// Comisión del broker
        /// </summary>
        public string Bounty { get; set; }
        /// <summary>
        /// Estado de la cotización
        /// </summary>
        public string Status { get; set; }
        /// <summary>
        /// Fecha de aprobación de la cotización
        /// </summary>
        public DateTime? ApprovalDate { get; set; }

        public string SCIP_ID { get; set; }

        public string NCIP_STATUS { get; set; } // JRIOS
        /// <summary>
        /// Modo de operación sobre esta cotización: cotizar, ver, emitir, evaluar
        /// </summary>
        public string Mode { get; set; }

        /// <summary>
        /// Creador de la cotizacion
        /// </summary>
        public string Creator { get; set; }
        public string PerfilCreator { get; set; }
        public List<string> Rutas_archivo { get; set; }
        public string ProductId { get; set; }
        public string codPlan { get; set; }
        public string desPlan { get; set; }
        public string desTypeProd { get; set; }
        public string ruta { get; set; }

        public int TramiteProcess { get; set; } //para saber si tiene un trámite en proceso ehh
        public int NCLIENT_SEG { get; set; }
        public string SCLIENT_SEG { get; set; }
        public dynamic NTIEMPO_TOTAL_SLA { get; set; }
        public string SDESCRIPT_SEG { get; set; }
        public int NFLAG_EXTERNO { get; set; }
        //Desgravamen
        public string NumCredito { get; set; }
        public int NCOT_MIXTA { get; set; }
        public int NCIP_STATUS_PEN { get; set; }
        public Int64 SCIP_NUMBER_PEN { get; set; }
        public int NCIP_STATUS_EPS { get; set; }
        public Int64 SCIP_NUMBER_EPS { get; set; }
        public int ID_ESTADO { get; set; } //AVS - INTERCONEXION SABSA 31/08/2023
        public int LINEA { get; set; } //AVS - INTERCONEXION SABSA 31/08/2023
        public int NCOMPANY_LNK { get; set; }
        public string SDES_COMPANY_LNK { get; set; }
        public string SCOTIZA_LNK { get; set; }
        public Double PRIMA_TOTAL { get; set; }
        public string TIP_PAGO { get; set; } //AVS - KUSHKI
        public int COD_TIPO { get; set; } //AVS - KUSHKI
        public string NPOLICY { get; set; } //AVS - INTERCONEXION SABSA 17/10/2023
        // INI Vida Inversion
        public int NSAVING_TIME { get; set; }
        public string SAVING_TIME { get; set; }
        public int NCURRENCY { get; set; }
        public string CURRENCY_DESC { get; set; }
        public double NCONTRIBUTION { get; set; }
        public int NTYPE_FUND { get; set; }
        public string TYPE_FUND_DESC { get; set; }
        public string DEFFECT_PRELIMINARY { get; set; }
        public string DEFFECT_DEFINITIVE { get; set; }
        public string SDESC_STATE { get; set; } // Descripcion estado cotizacion 
        public int SSTATREGT { get; set; } // VIGP-KAFG 13/08/2025
        public int NSTATE_DOC_TOC { get; set; } // VIGP-KAFG 13/08/2025

        public string InsuredDocumentNumber { get; set; } // Doc aseguardo
        public string InsuredFullName { get; set; } // Nombre asegurado

        public string AseosrComercial { get; set; }
        public int StatusPreleminary { get; set; }// Avance Preliminar 
        public int StatusDefinitive { get; set; }  // Avance Definitivo
        public int RemainingDaysPre { get; set; } // Dias restastante Preliminar
        public int RemainingDaysDef { get; set; }  // Dias restastante Definitiva
        public int NID_STATE { get; set; }
        //arjg
        public int ISPEP { get; set; } //ARJG VIGP ES PEP
        public int ISFAMPEP { get; set; } //ARJG VIGP ES FAMILIAR PEP
        public int WSPEP { get; set; } //ARJG VIGP ES PEP WORLDCHECK
        public int DCISPEP { get; set; } //ARJG VIGP ES PEP DATA_COMPLEMENTARY

        public int INSU_ISPEP { get; set; } //KAFG VIGP ES PEP ASEGURADO
        public int INSU_ISFAMPEP { get; set; } //KAFG VIGP ES FAMILIAR PEP ASEGURADO
        public int INSU_WSPEP { get; set; } //KAFG VIGP ES PEP WORLDCHECK ASEGURADO
        public int INSU_DCISPEP { get; set; } //KAFG VIGP ES PEP DATA_COMPLEMENTARY ASEGURADO

        public string FLAG_FILE_CLIENTE { get; set; } // VIGP
        public Int32 P_NSAVING_TIME { get; set; } // VIGP
        public int P_NSTATE { get; set; } // VIGP
        public double P_NSCORE { get; set; } // VIGP
        public double P_NSCORE_INSU { get; set; } // VIGP-KAFG 08/04/2025
        public double P_CONTRIBUTION { get; set; } // VIGP
        public double P_NFUNDS { get; set; } // VIGP
        public string P_DDATE_FUND { get; set; } // VIGP
        public string P_DDERIV_FIRMAS { get; set; }
        public List<aseguradoMas> List_beneficiary { get; set; } // VIGP
        public int P_COD_ERROR { get; set; } // VIGP
        public string CodigoProceso { get; set; } // VIGP
        public string PAYFREQ_SDESCRIPT { get; set; }

        public string ContractorSclient { get; set; }
        public string InsuredSclient { get; set; }
        public int IdProspect { get; set; }
        public int NSIGNATURE_TYPE { get; set; }
        public int NSTATE_SIGN { get; set; }
        public int NINTENTOS_CAMBIO_FIRMA { get; set; } // VIGP-KAFG 19/08/2025
        public int NINSDOC_CHANGSIGN { get; set; }  // VIGP-KAFG 20/08/2025
        public int P_NDERIVFIRM_CHANGSIGN { get; set; } //// VIGP-KAFG 26/08/2025
        // FIN Vida Inversion
        public string SCUSTOM_NAME { get; set; } //RQ2024-180
        public string NID_PROC { get; set; }
        public int NFLAG_STRAME { get; set; }
        public int? NDAYS_DEF { get; set; } // VIGP-710

    }

    public class TramiteResultado
    {
        public int NidTramite { get; set; }
        public int NuserCode { get; set; }
    }
}
