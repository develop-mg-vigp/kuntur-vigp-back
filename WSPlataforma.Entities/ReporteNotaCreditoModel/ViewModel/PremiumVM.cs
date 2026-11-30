/*************************************************************************************************/
/*  NOMBRE              :   PremiumVM.CS                                                         */
/*  DESCRIPCION         :   Capa Entitie View Model, declaración de entidades.                   */
/*  AUTOR               :   MATERIAGRIS - JOSUE CORONEL FLORES                                   */
/*  FECHA               :   18-10-2022                                                           */
/*  VERSION             :   1.0                                                                  */
/*************************************************************************************************/
using System;

namespace WSPlataforma.Entities.ReporteNotaCreditoModel.ViewModel
{
    public class PremiumVM
    {
        public int EMP_ID { get; set; }
        public int NBRANCH { get; set; }
        public string SDES_BRANCH { get; set; }
        public int NPRODUCT { get; set; }
        public string SDES_PRODMAST { get; set; }
        public Int64 NPOLICY { get; set; }
        public Int64 NCERTIF { get; set; }
        public int NTYPCLIENTDOC { get; set; }
        public string SDES_DOCIDE { get; set; }
        public string SCLIENT { get; set; }
        public string SCLIENAME { get; set; }
        public string idTipCompro { get; set; }
        public string SCLINUMDOCU { get; set; }
        public Int64 COMPROBANTE { get; set; }
        public string SCOMPROBANTE { get; set; }
        public string SDES_COMPRO { get; set; }
        public Int64 NRECEIPT { get; set; }
        public DateTime DEFFECDATE { get; set; }
        public DateTime DEXPIRDAT { get; set; }
        public DateTime DISSUEDAT { get; set; }
        public DateTime DDESDE { get; set; }
        public DateTime NEWDEFFECDATE { get; set; }
        public DateTime NEWDEXPIRDAT { get; set; }
        public decimal NAMOUNT { get; set; }
        public decimal PORDEVO { get; set; }
        public decimal NEWPORDEVO { get; set; }
        public decimal IMPDEVO { get; set; }
        public decimal NEWIMPDEVO { get; set; }
        public Int64 NRECEIPTDEV { get; set; }
        public Int64 NRECEIPTGRU { get; set; }
        public string SDES_MONEDA { get; set; }
        public string SCERTYPE { get; set; }
        public Int64 TOTAL { get; set; }

        public string P_NCODE { get; set; }//pruebas
        public string P_SMESSAGE { get; set; }//pruebas
        public string SFECHAINI { get; set; }//pruebas
        public string SFECHAFIN { get; set; }//pruebas
        public Boolean VALIDADOR { get; set; }
        public Int64 NTIPO { get; set; }
    }
}
