using System;

namespace WSPlataforma.Entities.QuotationModel.BindingModel
{
    public class QuotationSearchBM
    {
        public string QuotationNumber { get; set; } //Número de cotización
        public string PolicyNumber { get; set; } //Número de poliza
        public Int32 NumberProfile { get; set; }
        public Int64 AdviserType { get; set; }
        public Int64 SupervisorType { get; set; }
        public Int64 BossType { get; set; }


        public string ProductType { get; set; }  //Id tipo de producto
        public DateTime? StartDate { get; set; }   //Fecha de límite inferior
        public DateTime? EndDate { get; set; }   //Fecha de límite superior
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

        //Desgravamen
        public string NumCredito { get; set; }

        // VIGP

        // QuotationNumber  numero de cotizacion
        public string ClientType { get; set; } // tipo de cliente 0-ambos  1-contratante 2-asegurado
        // ContractorDocumentType tipo de documento
        // ContractorDocumentNumber nro de documento
        // ContractorFirstName nombres
        // ContractorPaternalLastName apellido paterno
        // Nbranch  ramo del producto
        // ProductType  producto del ramo
        // User  Nombre de Usuario
        public Int64 Channel { get; set; } // Canal de VIGP
        public string StateType { get; set; } // tipo de cliente 0-todos 1-cotizada 2-pendiente
    }
}

