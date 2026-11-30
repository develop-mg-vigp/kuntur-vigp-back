using System.Collections.Generic;
using WSPlataforma.Entities.QuotationModel.BindingModel;

namespace WSPlataforma.Entities.PolicyModel.BindingModel
{
    public class CIPGeneradoBM
    {
        public StatusChangeBM actualizarCotizacion { get; set; }
        public string token { get; set; }
        public string savedPolicyList { get; set; }
        public DataCIPBM dataCIPBM { get; set; }
        public int userCode { get; set; }
        public string idProcess { get; set; }
        public string idProcess_EPS { get; set; } //AVS - INTERCONEXION SABSA
        public int quotationNumber { get; set; }
        public int typeTransaction { get; set; }
        public int flagRelanzarCip { get; set; }  //AVS - INTERCONEXION SABSA
        public string jsonLnk { get; set; }
    }

    public class CIPRequest_Multiple //AVS - INTERCONEXION SABSA 19/09/2023
    {
        public int tipoSolicitud { get; set; }
        public string tipoPago { get; set; }
        public cliente_eps cliente { get; set; }
        public string codigoCanal { get; set; }
        public string idUsuario { get; set; }
        public string idMoneda { get; set; }
        public string conceptoPago { get; set; }
        public string idRamo { get; set; }
        public string montoTotal { get; set; }
        public string ubigeoINEI { get; set; }
        public List<detalle_eps> detalle { get; set; }
    }

    public class cliente_eps //AVS - INTERCONEXION SABSA 19/09/2023
    {
        public string nombres { get; set; }
        public string apellidos { get; set; }
        public string idTipoDocumento { get; set; }
        public string numeroDocumento { get; set; }
        public string correo { get; set; }
        public string telefono { get; set; }
    }
    public class detalle_eps //AVS - INTERCONEXION SABSA 19/09/2023
    {
        public string idProducto { get; set; }
        public string monto { get; set; }
        public string externalId { get; set; }
    }

    public class CIPRequest_Kushki
    {
        public int tipoSolicitud { get; set; }
        public string tipoPago { get; set; }
        public cliente_kushki cliente { get; set; }
        public string codigoCanal { get; set; }
        public string idUsuario { get; set; }
        public string idMoneda { get; set; }
        public string idRamo { get; set; }
        public string montoTotal { get; set; }
        public List<detalle_kushki> detalle { get; set; }
    }

    public class cliente_kushki
    {
        public string nombres { get; set; }
        public string apellidoPaterno { get; set; }
        public string idTipoDocumento { get; set; }
        public string numeroDocumento { get; set; }
        public string correo { get; set; }
        public string telefono { get; set; }
    }

    public class detalle_kushki
    {
        public string idProducto { get; set; }
        public string monto { get; set; }
        public string correo { get; set; }
        public string externalId { get; set; }
    }

    public class primaCIPRequest
    {
        public string nid_proc { get; set; }
        public int nbranch { get; set; }
        public int nproduct { get; set; }
    }

    public class primaCIPResponse
    {
        public string namo_afec { get; set; }
        public string niva { get; set; }
        public string namount { get; set; }
        public int cod_err { get; set; }
        public string mensaje { get; set; }
    }
}
