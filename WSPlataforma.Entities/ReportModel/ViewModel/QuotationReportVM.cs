using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WSPlataforma.Entities.ReportModel.ViewModel
{
    public class QuotationReportVM
    {
        public dynamic RAMO { get; set; }
        public dynamic PRODUCTO { get; set; }
        public dynamic COTIZACION { get; set; }
        public dynamic FECHA_COTIZACION { get; set; }
        public dynamic FECHA_APROBACION { get; set; }
        public dynamic TRX_PENDIENTE { get; set; }
        public dynamic ESTADO { get; set; }
        public dynamic POLIZA { get; set; }
        public dynamic FECHA_EMISION { get; set; }
        public dynamic TIPO_DOCUMENTO_CO { get; set; }
        public dynamic DOC_CONTRATANTE { get; set; }
        public dynamic CONTRATANTE { get; set; }
        public dynamic TIPO_CANAL { get; set; }
        public dynamic TIPO_DOCUMENTO_BR { get; set; }
        public dynamic DOC_BROKER { get; set; }
        public dynamic BROKER { get; set; }
        public dynamic PRIMA_MINIMA { get; set; }
        public dynamic PLANILLA { get; set; }
        public dynamic PRIMA_NETA { get; set; }
        public dynamic USUARIO { get; set; }
        public dynamic PROCEDENCIA { get; set; }
        public dynamic TIPO_OPERACION { get; set; }
    }
}
