using System;
using System.Collections.Generic;
using WSPlataforma.Entities.QuotationModel.ViewModel;

namespace WSPlataforma.Entities.VidaInversionModel.ViewModel
{
    /*
     * [MIGRACIÓN VIGP]: copiado desde shared-kuntur-backend
     * (WSPlataforma.Entities/ProspectModel/ViewModel/ProspectVM.cs, namespace VidaInversionModel.ViewModel).
     * Es el contrato de salida hacia el front: no renombrar propiedades.
     * Solo las clases que usan los endpoints de prospectos migrados; las de cumplimiento
     * (ConsultaIdeconVM, ConsultaRNVM, ConsultaWorldCheckVM, ConsultaOriginPepVM) están en ComplianceVM.cs.
     */
    public class ResponseVM
    {
        public int P_NCODE { get; set; }
        public string P_SMESSAGE { get; set; }
    }

    public class ConsultProspectVM
    {
        public int P_NID_ASCON { get; set; }
        public int P_NTYPE_DOCUMENT { get; set; }
        public string P_SNUMBER_DOCUMENT_INSURED { get; set; }
        public string P_SRELATION { get; set; }

        /*INI VIGP 17112025*/
        public int P_NTYPE_DOCUMENT_CONT { get; set; }
        public string P_SNUMBER_DOCUMENT_CONT { get; set; }
        public int P_NRIESGON_CONT { get; set; }
        public int P_NIDECON_CONT { get; set; }
        public int P_WCHECK_CONT { get; set; }
        public int P_NESTADO_RIESGON_CONT { get; set; }
        public int P_NRIESGON_INSU { get; set; }
        public int P_NIDECON_INSU { get; set; }
        public int P_WCHECK_INSU { get; set; }
        public int P_NESTADO_RIESGON_INSU { get; set; }
        /*FIN VIGP 17112025*/

        public int P_NCODE { get; set; }
        public string P_SMESSAGE { get; set; }
    }

    public class ConsultDataComplementaryVM
    {
        public int P_NOCCUPATION { get; set; }
        public int P_NNATUSA { get; set; }
        public int P_NCONPARGC { get; set; }
        public int P_NOFISTRI { get; set; }
        public int P_NOBLIGATED_SUBJECT { get; set; } // VIGP-KAFG 02/04/2025
        public int P_NCALIDAD_SOCIO { get; set; } // VIGP-KAFG 10/07/2025
        public int P_NTYPE_DOCUMENT { get; set; }
        public string P_SNUMBER_DOCUMENT_INSURED { get; set; }
        public string P_SCENTRO_TRABAJO { get; set; } // VIGP-KAFG 08/07/2025
        public string P_SCARGO { get; set; }// VIGP-KAFG 08/07/2025

        // [MIGRACIÓN VIGP]: en el legado es un campo público (Newtonsoft lo serializa).
        // System.Text.Json ignora los campos, así que aquí es propiedad; el JSON queda igual.
        public List<Societario> P_SOCIETARIOS { get; set; } = new List<Societario>();

        public int P_NCODE { get; set; }
        public string P_SMESSAGE { get; set; }
    }

    /*INI VIGP 17112025*/
    /// <summary>Datos para el correo de registro negativo que se envía al crear un prospecto.</summary>
    public class NotificacionRN
    {
        public string NAME_CONT { get; set; }
        public string TYPEDOC_CONT { get; set; }
        public string NUMDOC_CONT { get; set; }
        public string IDECON_CONT { get; set; }
        public string WC_CONT { get; set; }
        public string RN_CONT { get; set; }
        public int NID_ASCON { get; set; }
        public string NAME_INSU { get; set; }
        public string TYPEDOC_INSU { get; set; }
        public string NUMDOC_INSU { get; set; }
        public string IDECON_INSU { get; set; }
        public string WC_INSU { get; set; }
        public string RN_INSU { get; set; }
        public string NAME_ASESOR { get; set; }
        public string CURRENT_DATE { get; set; }
        public string EMAIL_FROM { get; set; }
    }
    /*FIN VIGP 17112025*/
}
