using System;
using System.Collections.Generic;

namespace WSPlataforma.Entities.QuotationModel.ViewModel
{
    /*
     * [MIGRACIÓN VIGP]: copiado sin cambios desde shared-kuntur-backend
     * (WSPlataforma.Entities/QuotationModel/ViewModel/QuotationResponseVM.cs, clases DocumentsVIGPBM,
     * ResponseDocumentsVIGPVM y DatosReGenDocumentosVIGP).
     * Documentos de la cotización VIGP en el NAS (ReadDocumentsVIGP, SaveDocumentsVIGP, DeleteDocumentsVIGP,
     * ReGenDocumentsVIGP, GetRoutesDocsPep).
     */

    /// <summary>Documento de la cotización: carpeta {P_NID_COTIZACION}\{P_DESCRI}\ del NAS.</summary>
    public class DocumentsVIGPBM
    {
        public string P_NID_COTIZACION { get; set; }
        public string P_DESCRI { get; set; }
        public string P_NAME { get; set; }
        public Int32 P_FLAG { get; set; }
        public string P_USER { get; set; }
        public int P_SIGNATURE_TYPE { get; set; }
        public bool P_IS_ONLY_REQUEST { get; set; }
        public int P_ISCHANGSIGN { get; set; } = 0;
        public int P_OPCION { get; set; } = 0;
    }

    public class ResponseDocumentsVIGPVM
    {
        public class Documents
        {
            public string P_DESCRI { get; set; }
            public string P_NAME { get; set; }
            public Int32 P_FLAG { get; set; }
            public string P_TYPE { get; set; }
            public string P_FILE_NAME { get; set; }
            public Int32 P_STATUS { get; set; }
        }
        public List<Documents> P_DOCUMENTS { get; set; }
        public Int32 P_NCODE { get; set; }
        public string P_MESSAGE { get; set; }
    }

    /// <summary>Regeneración de documentos: P_NDOCUMENT 1 = slip, 2 = PEP, 3 = file del cliente.</summary>
    public class DatosReGenDocumentosVIGP
    {
        public int P_NID_COTIZACION { get; set; }
        public int P_NDOCUMENT { get; set; }
        public int? P_APPLY_DELETE { get; set; } = 0;
    }
}
