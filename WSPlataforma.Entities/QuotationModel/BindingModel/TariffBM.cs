namespace WSPlataforma.Entities.QuotationModel.BindingModel
{
    public class BrokerTariffVM
    {
        public string COD_CANAL { get; set; }
        public string CODCANAL { get; set; }
        public string RAZON_SOCIAL { get; set; }
        public string SCLIENT { get; set; }
        public string NTYPECHANNEL { get; set; }
        public string NTIPDOC { get; set; }
        public string NNUMDOC { get; set; }
        public string NCORREDOR { get; set; }
        public string STYPCLIENTDOC { get; set; }
        public string SCLINUMDOCU { get; set; }
        public string TYPE_INTERMEDIARY { get; set; }
        public string CODE_SBS { get; set; }
        public string NINTERTYP { get; set; }
        public string SFIRSTNAME { get; set; }
        public string SLASTNAME { get; set; }
        public string SLASTNAME2 { get; set; }
        public string SSTREET { get; set; }
        public string SPHONE1 { get; set; }
        public string SEMAILCLI { get; set; }
        public string NINTERMED { get; set; }
        public string SCLIENAME { get; set; }
        public string NMUNICIPALITY { get; set; }
        public decimal P_COM_SALUD { get; set; }
        public decimal P_COM_SALUD_PRO { get; set; }
        public decimal P_COM_PENSION { get; set; }
        public decimal P_COM_PENSION_PRO { get; set; }
        public string PROFILE { get; set; }
        public int BLOCK { get; set; }
        public bool valItemPen { get; set; }
        public bool valItemSal { get; set; }
        public int P_NPRINCIPAL { get; set; }

    }

    public class RulesGenericBM
    {
        public string scodProcess { get; set; }
        public string sclient_type { get; set; }
        public string stransac { get; set; }
        public int ntype_valid { get; set; }
        public int nproduct { get; set; }
    }

}