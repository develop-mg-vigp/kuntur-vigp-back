using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WSPlataforma.Entities.CobranzasModel
{
    public class EntityReceiptBill
    {
        public string dateBill { get; set; }
        public string idBranch { get; set; }
        public string desBranch { get; set; }
        public string idPolicy { get; set; }
        public string idCertif { get; set; }
        public string dateBegin { get; set; }
        public string dateEnd { get; set; }
        public string numReceipt { get; set; }
        public string idStatusReceipt { get; set; }
        public string desStatusReceipt { get; set; }
        public string idIntermed { get; set; }
        public string desIntermed { get; set; }
        public string idClient { get; set; }
        public string nameclient { get; set; }
        public string numDocClient { get; set; }
        public string idTypeDocClient { get; set; }
        public string desTypeDocClient { get; set; }
        public string sKeyAddressClient { get; set; }
        public string addressClient { get; set; }
        public string sRecType { get; set; }
        public string amouCom { get; set; }
        public string amouPremiumT { get; set; }
        public string amouPremiumN { get; set; }
        public string amouCapital { get; set; }
        public string idCurrency { get; set; }
        public string desCurrency { get; set; }
        public string billAccoun { get; set; }
        public string newBill { get; set; }
        public string sBillType { get; set; }
        public string nInsur_Area { get; set; }
        public string nBillNum { get; set; }
        public string stRentas { get; set; }
        public string cantReceiptCob { get; set; }
        public string nBillStat { get; set; }
        public string desStateFac { get; set; }
        public string factSunat { get; set; }
        public string intProd { get; set; }
        public string intCobr { get; set; }
        public string igvBill { get; set; }
        public string actionRefac { get; set; }
        public string nProduct { get; set; }
        public string desProduct { get; set; }
        public int nCode { get; set; }
        public string sMessage { get; set; }

    }
}
