using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WSPlataforma.Entities.CobranzasModel
{
    public class ParamsRebill
    {
        public string SBILLTYPE { get; set; }
        public string NINSUR_AREA { get; set; }
        public string NBILLNUM { get; set; }
        public string SCLIENT { get; set; }
        public string SCLIENT_NEW { get; set; }
        public string NTYPCLIENTDOC { get; set; }
        public string SCLINUMDOCU { get; set; }
        public string BILLACCOUN { get; set; }
        public string NUSERCODE { get; set; }
        public string MESSAGE { get; set; }
        public string COD_ERR { get; set; }

        public int NTIPREF { get; set; }
    }
}
