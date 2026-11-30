using System.Threading.Tasks;
using WSPlataforma.DA;
using WSPlataforma.Entities.CalidadDatosModel.BindingModel;
using WSPlataforma.Entities.CalidadDatosModel.ViewModel;
using WSPlataforma.Util;

namespace WSPlataforma.Core
{
    public class CalidadDatosCORE
    {
        public async Task<TokenResponseVM> getTokenCDatos(TokenDatosrequestBM data)
        {
            return await new CalidadDatosDA().getTokenCDatos(data);
        }

        public async Task<CalidadDatosResponseVM> postGestionarDatos(CalidadDatosRequestBM data, string token)
        {
            return await new CalidadDatosDA().postGestionarDatos(JsonHelper.Serialize(data), token);
        }

        public async Task<CalidadDatosResponseVM> postGestionarDatosIns(CalidadadDatosInsBM data, string token)
        {
            return await new CalidadDatosDA().postGestionarDatosIns(JsonHelper.Serialize(data), token);
        }

        public string GetDocumentType(string param)
        {
            return new CalidadDatosDA().GetDocumentType(param);
        }
    }
}
