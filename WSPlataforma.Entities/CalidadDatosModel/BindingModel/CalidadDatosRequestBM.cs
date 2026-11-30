using System.Collections.Generic;
using WSPlataforma.Entities.CalidadDatosModel.ViewModel;
using WSPlataforma.Entities.MapfreIntegrationModel.BindingModel;
using WSPlataforma.Entities.QuotationModel.ViewModel;

namespace WSPlataforma.Entities.CalidadDatosModel.BindingModel
{
    public class CalidadDatosRequestBM : CalidadDatosOthersBM
    {
        public string P_TIPOPER { get; set; }
        public string P_CODAPLICACION { get; set; }
        public string P_NIDDOC_TYPE { get; set; }
        public string P_SIDDOC { get; set; }
        public string P_NUSERCODE { get; set; }
        public string P_SFIRSTNAME { get; set; }
        public string P_SLASTNAME { get; set; }
        public string P_SLASTNAME2 { get; set; }
        public string P_SLEGALNAME { get; set; }
        public string P_SSEXCLIEN { get; set; }
        public string P_DBIRTHDAT { get; set; }
        public object P_NPRODUCT { get; set; }
        public string P_NBRANCH { get; set; }
        public string P_NSPECIALITY { get; set; }
    }

    public class CalidadadDatosInsBM : clientList
    {
        public string P_CODAPLICACION { get; set; }
        public object P_NPRODUCT { get; set; }
        public string P_NBRANCH { get; set; }
    }

    public class CalidadDatosOthersBM
    {
        public string P_NID_PROC { get; set; }
        public string P_NIDDOC_STYPE { get; set; }
        public string P_NID_REG { get; set; }
        public string P_NORDER { get; set; }
        public CotizarBM validaMapfre { get; set; }
    }

    public class InsuredDataQuality
    {
        public int P_NCOD_ERROR { get; set; }
        public string P_SMESSAGE { get; set; }
        public int P_FLAG_EXC { get; set; }
        public string P_SFILE { get; set; }
        public List<ErrorDataQuality> insuredErrorList { get; set; } = new List<ErrorDataQuality>();
        public List<ChangesVM> changeList { get; set; } = new List<ChangesVM>();
        public int P_FLAG_TOPE { get; set; } //AVS - SVL - 85 - MEJORA VL
        public int flagReniec { get; set; }
    }

    public class ErrorDataQuality : FixDataQuality
    {
        public string NORDER { get; set; }
        public string NIDDOC_TYPE { get; set; }
        public string SIDDOC { get; set; }
        public string SLASTNAME { get; set; }
        public string SLASTNAME2 { get; set; }
        public string SFIRSTNAME { get; set; }
        public string SSEXCLIEN { get; set; }
        public string DBIRTHDAT { get; set; }
        public string NMODULEC { get; set; }
        public string NREMUNERACION { get; set; }
        public string SE_MAIL { get; set; }
        public string SPHONE { get; set; }
        public string NIDCLIENTLOCATION { get; set; }
        public string NCOD_NETEO { get; set; }
        public string NNATIONALITY { get; set; }
        public string SROLE { get; set; }
        public string NIDDOC_TYPE_ASEG { get; set; }
        public string SIDDOC_ASEG { get; set; }
        public string NPARTICIPATION { get; set; }
        public string SRELATION { get; set; }
        public string REGISTRO { get; set; }
        public string DESCRIPCION { get; set; }
        public string NID_ERROR { get; set; }
    }

    public class FixDataQuality
    {
        public string NID_REG { get; set; }
        public string NID_PROC { get; set; }
        public string SERROR_TYPE { get; set; }
        public string SERROR_MESSAGE { get; set; }
        public string SLASTNAME_FIX { get; set; }
        public string SLASTNAME2_FIX { get; set; }
        public string SFIRSTNAME_FIX { get; set; }
        public string SSEXCLIEN_FIX { get; set; }
        public string DBIRTHDAT_FIX { get; set; }
        public int NERROR { get; set; }
        public string SAPE_CASADA_CORREC { get; set; }

    }

    public class DataQualityReniecBM
    {
        public string P_TIPOPER { get; set; }
        public string P_CODAPLICACION { get; set; }
        public string P_NIDDOC_TYPE { get; set; }
        public string P_SIDDOC { get; set; }
        public string P_NUSERCODE { get; set; }
        public string P_DBIRTHDAT { get; set; }
    }
}
