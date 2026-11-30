using System;
using System.Collections.Generic;

namespace WSPlataforma.Entities.TransactModel
{
    public class RequestTransact
    {
        public int P_NBRANCH { get; set; }
        public int P_NPRODUCT { get; set; }
        public int P_NUSERCODE { get; set; }
        public long P_NID_TRAMITE { get; set; }
        public int P_NID_COTIZACION { get; set; }
        public string P_DFEC_REG { get; set; }
        public string P_STRANSAC { get; set; }
        public string P_SMAIL_EJECCOM { get; set; }
        public string P_SRUTA { get; set; }
        public string P_SCOMMENT { get; set; }
        public int P_SDEVOLPRI { get; set; }
        public int P_NTIP_RENOV { get; set; }
        public int P_NPAYFREQ { get; set; }
        public int P_NTYPENDOSO { get; set; }
        public int P_NIDPLAN { get; set; }
        public int P_NINTERMED { get; set; }
        public int P_NUSERCODE_ASSIGNOR { get; set; }
        public int P_NUSERCODE_ASSIGNED { get; set; }
        public int P_NSTATUS_TRA { get; set; }
        public int P_NPERFIL { get; set; }
        public int P_NFLAG_END { get; set; }
        public int P_NFLAG_EMAIL { get; set; }
        public string P_SLETTER_AGENCY { get; set; }
        public string P_SCLIENT { get; set; }
        public string P_SPOL_MATRIZ { get; set; }
        public string token { get; set; }
        public string documento { get; set; }
        public string P_FLAG_EJECCOM { get; set; }
        public string P_SMAIL_SEND { get; set; }
        public List<DepBroker> P_DAT_BROKER { get; set; }   //Robert Pariasca
        public int P_NIDMOTIVO_RECHAZO { get; set; }
        public int P_SPOL_ESTADO { get; set; } // poliza de estado Vl GTE
        public int P_APROB_CLI { get; set; }  // flag aprobación de cliente.
        public int P_FLAG_RECHAZO { get; set; } //para validar rechazo desde el ejecutivo comercial
        public string P_SCOD_ACTIVITY_TEC { get; set; } //Mejoras CIUU VL
        public string P_SCOD_CIUU { get; set; }       //Mejoras CIUU VL
        public Int32 P_NFLAG_UPD { get; set; } //1 renovacion upd, 2 declaracion upd , 0 no actualiza //MEJORAS CIIU VL
        public int? P_NNULLCODE { get; set; } //AVS - ANULACION
        public int P_NTYPE_TRANSAC { get; set; } //AVS - ANULACION
        public int P_SIN_FACT { get; set; } = 0;
        public int? P_NFLAG_RMV { get; set; }
        public int? P_NFACTURA_VENCIDO { get; set; }
        public int? P_NTYPEFACT_VENCIDO { get; set; }
        public string P_NTIPO_FACTURACION { get; set; }
        public int? P_NCOT_MIXTA { get; set; }
        public string P_NFLAG_DOC { get; set; }
    }

    public class DepBroker  //Robert Pariasca
    {
        public int P_NID_TRAMITE { get; set; }
        public int P_NID_COTIZACION { get; set; }
        public string P_SCLIENT_COMER { get; set; }
        public int P_NLOCAL { get; set; }

    }

    public class TransactResponse
    {
        public int P_NID_COTIZACION { get; set; }
        public int P_NID_TRAMITE { get; set; }
        public Int32 P_COD_ERR { get; set; }
        public Int32 P_FLAG_AUT { get; set; }
        public string P_MESSAGE { get; set; }
        public string P_SAPROBADO { get; set; }
        public int P_NCODE { get; set; }
        public int P_NUSERCODE { get; set; }
        public int P_NBRANCH { get; set; }
        public int P_NPRODUCT { get; set; }
        public int P_NFLAG_PERFIL { get; set; }
        public int P_FLAG_ACTIVE { get; set; }
        public int P_FLAG_RECHAZO { get; set; }

    }

    public class UserTransact
    {
        public object NIDPROFILE { get; set; }
        public object NIDUSER { get; set; }
        public object SUSER { get; set; }
        public object SFIRSTNAME { get; set; }
        public object SLASTNAME { get; set; }
    }
    public class TransactModel
    {
        public object NID_TRAMITE { get; set; }
        public object NID_COTIZACION { get; set; }
        public object STRANSAC { get; set; }
        public object DFEC_TRANSAC { get; set; }
        public object SMAIL_EJECCOM { get; set; }
        public object SDEVOLPRI { get; set; }
        public object NTIP_RENOV { get; set; }
        public object NPAYFREQ { get; set; }
        public object NTYPENDOSO { get; set; }
        public object NIDPLAN { get; set; }
        public object NINTERMED { get; set; }
        public object NUSERCODE { get; set; }
        public object NSTATUS_TRA { get; set; }

        public object USUARIO_ASSIGNED { get; set; }
        public object USUARIO_ASSIGNOR { get; set; }
        public object DFEC_REG { get; set; }
        public object DFEC_DER { get; set; }
        public object NMOVEMENT { get; set; }
        public object DES_ESTADO { get; set; }
        public object LINEA { get; set; }
        public object SRUTA { get; set; }
        public object SCOMMENT { get; set; }
        public object SPERFIL { get; set; }
        public List<string> PATHS_FILES { get; set; }
        public object SCLIENT_RUC { get; set; }
        public object SLETTER_AGENCY { get; set; }
        public List<string> PATHS_FILES_LETTER { get; set; }
        public object NPERFIL { get; set; }
        public string SCOD_ACTIVITY_TEC { get; set; } //Mejoras CIUU VL
        public string SCOD_CIUU { get; set; }       //Mejoras CIUU VL
        public Int32 NFLAG_UPD { get; set; } //1 renovacion upd, 2 declaracion upd , 0 no actualiza //MEJORAS CIIU VL
        public string SDESC_CIUU { get; set; }  //Mejoras CIUU VL
        public object NNULLCODE { get; set; } //AVS - ANULACION
        public string DES_ANULACION { get; set; } //AVS - ANULACION
        public object COUNT_SINIESTRO { get; set; } //AVS - ANULACION
    }

    public class StatusTransact
    {
        public object NSTATUS_TRA { get; set; }
        public object SDESCRIPT { get; set; }
        public object NEND_FLAG { get; set; }
    }

    public class ValidateEjecutivoTransac
    {
        public int P_NBRANCH { get; set; }
        public int P_NPRODUCT { get; set; }

        public long P_NID_TRAMITE { get; set; }

        public int P_FLAG_RECHAZO { get; set; } //para validar rechazo desde el ejecutivo comercial
    }


    public class BrokerObl
    {
        public int NBRANCH { get; set; }
        public Int64 NINTERMED { get; set; }
    }

    #region
    public class GenericResponseTransact  //Paquete de respuesta genérica usado para operaciones POST de inserción, actualización y eliminación
    {
        public Int32 StatusCode { get; set; } //Estado de respuesta de petición: 0-exitoso, 1-fallido, 2-exitoso pero con fallas
        /*
         * Si obtenemos StatusCode==0, entonces leemos  "successMessageList",
         * sino si obtenemos StatusCode==1, entonces leemos "errorMessageList",
         * sino si obtenemos StatusCode==3, entonces leemos ambos "successMessageList" y "errorMessageList"
         */
        public List<string> MessageList { get; set; } //Lista de mensajes de exito | error, esto será eliminado y reemplazado por "successMessageList" y "errorMessageList"
        public List<string> SuccessMessageList { get; set; }
        public List<string> ErrorMessageList { get; set; }
        public Object GenericResponse { get; set; }  //Respuesta genérica, puede ser una tabla, string, etc.

        public Int32 TotalRowNumber { get; set; } //Si es una búsqueda con paginado, devolvemos el número total de registros 
        public string MessageError { get; set; }
        public int ErrorCode { get; set; }
        public int GenericFlag { get; set; }
        public string Transaction { get; set; }
        public string FechaExp { get; set; }
    }
    public class MotivoRechazoVM
    {
        public int COD_MOTIVO { get; set; }
        public string DES_MOTIVO { get; set; }
    }
    public class TransactVM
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
        public int TransactNumber { get; set; }
        public int UserCodeAssigned { get; set; }
        public string UserAssigned { get; set; }
        public DateTime? DerivateDate { get; set; }
        public DateTime? CreateDate { get; set; }
        public string typeClient { get; set; }
        public string Tray { get; set; }
        public string MailActual { get; set; }
        public string ModeMail { get; set; }
        public string ModeAssig { get; set; }
        public int NCLIENT_SEG { get; set; }
        public string SCLIENT_SEG { get; set; }
        public dynamic NTIEMPO_TOTAL_SLA { get; set; }
        public string SDESCRIPT_SEG { get; set; }
        public int NFLAG_EXTERNO { get; set; }
        public int SPOL_ESTADO { get; set; }
        public int SPOL_MATRIZ { get; set; }
        public int APROB_CLI { get; set; }
        public string SMAIL_EJECCOM { get; set; }
    }
    public class TransactSearchRequest
    {
        public string QuotationNumber { get; set; } //Número de cotización
        public string PolicyNumber { get; set; } //Número de poliza

        public string ProductType { get; set; }  //Id tipo de producto
        public DateTime StartDate { get; set; }   //Fecha de límite inferior
        public DateTime EndDate { get; set; }   //Fecha de límite superior
        public string Status { get; set; }     //Estado de la cotización: pendiente|aprobado|rechazado

        public string ContractorSearchMode { get; set; }     //Tipo de búsqueda de contratante 3-ninguno|2-nombres|1-nro de documento
        public string ContractorPersonType { get; set; }    //tipo de persona
        public string ContractorDocumentType { get; set; }     //tipo de documento
        public string ContractorDocumentNumber { get; set; }     //nro de documento
        public string ContractorFirstName { get; set; }     //nombres
        public string ContractorPaternalLastName { get; set; }     //apellido paterno
        public string ContractorMaternalLastName { get; set; }     //apellido materno
        public string ContractorLegalName { get; set; }     //razón social

        public string BrokerSearchMode { get; set; }     //Tipo de búsqueda de broker 3-ninguno|2-nombres|1-nro de documento
        public string BrokerPersonType { get; set; }    //tipo de persona 
        public string BrokerDocumentType { get; set; }     //tipo de documento
        public string BrokerDocumentNumber { get; set; }     //nro de documento
        public string BrokerFirstName { get; set; }     //nombres
        public string BrokerPaternalLastName { get; set; }     //apellido paterno
        public string BrokerMaternalLastName { get; set; }     //apellido materno
        public string BrokerLegalName { get; set; }     //razón social
        public string CompanyLNK { get; set; }     //Compañia EPS
        public string Nbranch { get; set; }     //Compañia EPS

        /// <summary>
        /// Código de usuario
        /// </summary>
        public string User { get; set; }

        public Int32 LimitPerPage { get; set; } //Limite de registros por página
        public Int32 PageNumber { get; set; }   // número de página actual

        public long TransactNumber { get; set; }
        public int TypeSearch { get; set; }
        public string TypeClient { get; set; }
    }
    public class DatesRenovacionTransact
    {
        public DateTime? DSTARTDATE { get; set; }
        public DateTime? DEXPIRDAT { get; set; }
        public DateTime? DSTARTDATE_ASE { get; set; }
        public DateTime? DEXPIRDAT_ASE { get; set; }
    }
    #endregion
}