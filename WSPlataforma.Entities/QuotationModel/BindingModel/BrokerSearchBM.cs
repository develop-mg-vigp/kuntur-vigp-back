using System;

namespace WSPlataforma.Entities.QuotationModel.BindingModel
{
    public class BrokerSearchBM
    {
        public Int32 P_NTIPO_BUSQUEDA { get; set; }
        public Int32 P_NTIPO_DOC { get; set; }
        public string P_NNUM_DOC { get; set; }
        public string P_SNOMBRE { get; set; }
        public string P_SAP_PATERNO { get; set; }
        public string P_SAP_MATERNO { get; set; }
        public string P_SNOMBRE_LEGAL { get; set; }
        public string P_IS_AGENCY { get; set; }
        public string P_SCODSBS { get; set; }
    }

    public class validateBrokerVL
    {
        public string P_SCLIENT { get; set; }
        public string P_MESSAGE { get; set; }
        public int P_COD_ERR { get; set; }
        public int P_FLAG_BROKER { get; set; }
    }

    public class rea_Broker //AVS - INTERCONEXION SABSA 
    {
        public string NTYPECHANNEL { get; set; }
        public string COD_CANAL { get; set; }
        public string NNUMDOC { get; set; }
        public string SCLIENAME { get; set; }
        public string SCLIENT { get; set; }
        public string NINTERTYP { get; set; }
        public string NTIPDOC { get; set; }
        public string SFIRSTNAME { get; set; }
        public string SLASTNAME { get; set; }
        public string SLASTNAME2 { get; set; }
        public string SSTREET { get; set; }
        public string SPHONE1 { get; set; }
        public string SEMAILCLI { get; set; }
        public string NINTERMED { get; set; }
        public string NMUNICIPALITY { get; set; }
    }

    public class rmv_ACT
    {
        public double P_RMV { get; set; }
        public double P_RMV_MITAD { get; set; }

    }
}