/*************************************************************************************************/
/*  NOMBRE              :   ListadoVM.CS                                                        */
/*  DESCRIPCION         :   Capa Entitie View Model, declaración de entidades.                   */
/*  AUTOR               :   MATERIAGRIS - JOSUE CORONEL FLORES                                   */
/*  FECHA               :   08-11-2022                                                           */
/*  VERSION             :   1.0                                                                  */
/*************************************************************************************************/

using System.Collections.Generic;

namespace WSPlataforma.Entities.ReporteNotaCreditoModel.ViewModel
{
    public class ListarNotaCreditoVM
    {
        public List<P_TABLE> lista { get; set; }
        public class P_TABLE
        {
            public string COMPROBANTE { get; set; }
            public string FECHA_COMPROBANTE { get; set; }
            public string ESTADO_COMPROBANTE { get; set; }
            public string FECHA_ESTADO { get; set; }
            public decimal PRIMA_NETA { get; set; }
            public decimal DERECHO_EMISION { get; set; }
            public decimal IMPUESTO { get; set; }
            public decimal PRIMA_TOTAL { get; set; }
            public string INICIO_POLIZA { get; set; }
            public string FIN_POLIZA { get; set; }
            public string FACTURA_AFECTA { get; set; }
            public string EMISION_FAC_AFECTA { get; set; }
            public decimal MONTO_FAC_AFECTA { get; set; }
            public string MODO_DE_USO { get; set; }
            public decimal MONTO_USADO { get; set; }
            public decimal SALDO_NC { get; set; }
            public int TRANSACCION { get; set; }
            /* INICIO JE CAMPOS NUEVOS PARA EL REPORTE */
            public string FECHA_APLICACION { get; set; }
            public string FECHA_ANULACION { get; set; }
            //public string IDESTADO { get; set; }
            /* FIN JE CAMPOS NUEVOS PARA EL REPORTE*/

            /* INICIO DE CAMPOS NUEVOS PARA EL REPORTE FAR*/
            public string SCLINUMDOCU { get; set; }
            public string SCLIENAME { get; set; }
            public string NPOLICY { get; set; }
            public string FECH_EMI_POLI { get; set; }
            public string FACTURA_ORIGEN { get; set; }
            public decimal IMPORTTOTAL { get; set; }
            //public string IDESTADO { get; set; }
            /* FIN JE CAMPOS NUEVOS PARA EL REPORTE*/

        }
        public int P_EST { get; set; }
        public string P_MENSAGE { get; set; }
        public string RAMO { get; set; }
        public string PRODUCTO { get; set; }
        public string DOC_REF { get; set; }
        public string COMPROBANTE { get; set; }
        public string SERIENUM { get; set; }
        public string NAMOUNT { get; set; }
        public string SCLIENAME { get; set; }
        public string NPOLICY { get; set; }
        public string DEFFECDATE { get; set; }
        public string STATUS { get; set; }
    }
}
