using System.Collections.Generic;

namespace WSPlataforma.Entities.ReportModel.BindingModel
{
    /*
     * [MIGRACIÓN VIGP]: copiado sin cambios desde shared-kuntur-backend
     * (WSPlataforma.Entities/ReportModel/BindingModel/ReportDataPolicyVM.cs).
     * Solo las clases que usan Api/PDFGenerator/SendDocument y SendDocumentList.
     */
    public class SendDocumentListBM
    {
        public List<SendDocumentBM> P_LIST_QUOTATION { get; set; }
    }

    public class SendDocumentBM
    {
        public int P_NBRANCH { get; set; }
        public string P_NID_COTIZACION { get; set; }
        public int? P_NIDHEADERPROC { get; set; }
        public int P_NTYPE_DOCUMENT_SEND { get; set; }
    }

    public class SendDocumentVM
    {
        public int P_ERROR { get; set; }
        public string P_MESSAGE { get; set; }
    }

    /// <summary>Contratante (NTYPE_CLIENT 1) o asegurado (2) de la cotización, con su correo.</summary>
    public class SendDocumentClientVM
    {
        public int P_NTYPE_CLIENT { get; set; }
        public string P_SCLIENT { get; set; }
        public string P_SNOM { get; set; }
        public string P_SMAIL { get; set; }
    }

    /// <summary>Asesor de la cotización y correos que van en copia oculta (asesor y supervisores).</summary>
    public class EmailAdvisorInfoVM
    {
        public string P_SNOM { get; set; }
        public string P_SMAIL { get; set; }
        public List<string> BccList { get; set; } = new List<string>();
    }
}
