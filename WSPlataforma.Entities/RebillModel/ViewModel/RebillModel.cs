/*************************************************************************************************/
/*  NOMBRE              :   CorreoVM.CS                                                          */
/*  DESCRIPCION         :   Capa Entitie View Model, declaración de entidades.                   */
/*  AUTOR               :   MATERIAGRIS - FRANCISCO AQUIÑO RAMIREZ                               */
/*  FECHA               :   17-11-2023                                                           */
/*  VERSION             :   1.0                                                                  */
/*************************************************************************************************/
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WSPlataforma.Entities.RebillModel.ViewModel
{
    public class CorreoVM
    {
        public string CABMAIL { get; set; }
        public string DETMAIL { get; set; }

    }

    public class EmailVM
    {
        public int NIDPROCESS { get; set; }
        public int NIDMAILCONF { get; set; }
        public string CSUBJECT { get; set; }
        public string CBODYHTM { get; set; }
        public string MAIL_TO { get; set; }
        public string MAIL_CC { get; set; }
        public string MAIL_BCC { get; set; }
        public string CABMAIL { get; set; }
        public string DETMAIL { get; set; }

    }
}
