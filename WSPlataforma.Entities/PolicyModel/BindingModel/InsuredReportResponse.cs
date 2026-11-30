using System.Collections.Generic;

namespace WSPlataforma.Entities.PolicyModel.BindingModel
{
    public class InsuredReportResponse
    {
        public int NCODE { get; set; }
        public string MESSAGE { get; set; }
        public string BASE64_EXCEL { get; set; }
        public string BASE64_PDF { get; set; }
    }

    public class InsuredReportIn
    {
        public string NPOLICY { get; set; }
    }

    public class InsuredReportObj
    {
        public int NCODE { get; set; }
        public string MESSAGE { get; set; }
        public string POLICY { get; set; }
        public string SCLIENAME { get; set; }
        public string POLICY_VIGENCY { get; set; }

        public List<InsuredReportData> DATA { get; set; } = new List<InsuredReportData>();
    }

    public class InsuredReportData
    {
        public string NPOLICY { get; set; }
        public string SCLIENAME { get; set; }
        public string SASEG_NAME { get; set; }
        public string SLAST_NAME { get; set; }
        public string SLAST_NAME2 { get; set; }
        public string SFIRST_NAME { get; set; }
        public string SGENDER { get; set; }
        public string STYPE_DOCUMENT { get; set; }
        public string NID_DOCUMENT { get; set; }
        public string DBIRTHDAY { get; set; }
        public string DINI_VIG { get; set; }
        public string DEND_VIG { get; set; }
        public string SSALARY { get; set; }
        public string STYPE_WORKER { get; set; }
        public int NCERTIFICAT { get; set; }
        public double STASA_CERTIFICAT { get; set; }
        public string DSTART_DATE_POLICY { get; set; }
        public string DEXPIRT_DATE_POLICY { get; set; }

    }
}
