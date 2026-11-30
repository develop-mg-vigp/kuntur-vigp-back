using System;
using System.Collections.Generic;

namespace WSPlataforma.Entities.QuotationModel.ViewModel
{
    /// <summary>
    /// Datos de cambio de estado de la cotización
    /// </summary>
    public class QuotationTrackingVM
    {
        /// <summary>
        /// Fecha de cambio de estado
        /// </summary>
        public DateTime? EventDate { get; set; }
        /// <summary>
        /// Usuario modificador
        /// </summary>
        public string User { get; set; }
        /// <summary>
        /// Estado de la cotización
        /// </summary>
        public string Status { get; set; }
        /// <summary>
        /// Motivo de cambio de estado
        /// </summary>
        public string Reason { get; set; }
        /// <summary>
        /// Comentario 
        /// </summary>
        public string Comment { get; set; }
        /// <summary>
        /// Perfil de usuario
        /// </summary>
        public string Profile { get; set; }
        /// <summary>
        /// Ruta de los archivos subidos en el cambio de estado
        /// </summary>
        public List<string> FilePathList { get; set; }

        public string codProceso { get; set; }
        public string linea { get; set; }
        public string desMov { get; set; }
        public string nbranch { get; set; }
        public int reverse { get; set; }
        public string quotation { get; set; }
        public string sstatregt { get; set; }
        public string Vigencia { get; set; }
    }
}
