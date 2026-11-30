using System.Collections.Generic;

namespace WSPlataforma.Entities.PolicyModel.ViewModel
{

    public class dataTransaccion
    {
        public string codigoCotizacion { get; set; }
        public string codigoProceso { get; set; }
        public string codigoContrato { get; set; }
        public string fechaVencimientoPago { get; set; }
        public string fechaEfectoAseguradoRecibo { get; set; }
        public string fechaExpiracionAseguradoRecibo { get; set; }
        public string fechaEfectoPoliza { get; set; }
        public string fechaExpiracionPoliza { get; set; }
        public bool asignacionActividadAltoRiesgo { get; set; }
        public string codigoMoneda { get; set; }
        public string codigoFrecuenciaPago { get; set; }
        public string codigoFrecuenciaRenovacion { get; set; }
        public string codigoFormaPago { get; set; }
        public bool asignacionFacturacionAnticipada { get; set; }
        public bool asignacionRegulaMesVencido { get; set; }
        public int? tipoFacturacionRMV { get; set; } //SCTR-1347
        public string codigoTipoTransaccion { get; set; }
        public string fechaTransaccion { get; set; }
        public string codigoUsuarioRegistro { get; set; }
        public decimal primaMinimaAutorizada { get; set; }
        public decimal primaComercial { get; set; }
        public decimal igv { get; set; }
        public decimal? derechoEmision { get; set; }
        public decimal primaTotal { get; set; }
        public string cipPagoEfectivo { get; set; }
        public string sede { get; set; }
        public List<Riesgos> riesgos { get; set; }
        public List<Asegurados> asegurados { get; set; }
        public List<Document_EPS> documentos { get; set; } // Relazamiento
    }


    public class Riesgos
    {
        public string codigoProducto { get; set; }
        public string codigoPlan { get; set; }
        public string codigoCategoria { get; set; }
        public int cantidadTrabajador { get; set; }
        public decimal planillaTotal { get; set; }
        public decimal tasaAutorizada { get; set; }
    }

    public class Asegurados
    {
        public string nombres { get; set; }
        public string apellidoPaterno { get; set; }
        public string apellidoMaterno { get; set; }
        public string codigoPlan { get; set; }
        public string codigoTipoDocumento { get; set; }
        public string numeroDocumento { get; set; }
        public string fechaNacimiento { get; set; }
        public decimal remuneracion { get; set; }
        public string codigoUnicoCliente { get; set; }
        public decimal primaCobrada { get; set; }
        public decimal igvCobrado { get; set; }
        public decimal derechoEmisionCobrado { get; set; }
        public decimal primaBrutaCobrada { get; set; }
        public string codigoGenero { get; set; }
        public string correoElectronico { get; set; }
        public string codigoTipoTelefono { get; set; }
        public string telefono { get; set; }
        public string codigoNeteo { get; set; }
    }

    public class Document_EPS
    {
        public int idDocumento { get; set; }
        public string nombreDocumento { get; set; }
    }

    public class Data_EPS
    {
        public int idContrato { get; set; }
        public string codigoContrato { get; set; }
        public int idCotizacion { get; set; }
        public List<Document_EPS> documentos { get; set; }
    }

    public class Response_EPS_Transaccion
    {
        public bool success { get; set; }
        public string message { get; set; }
        public Data_EPS data { get; set; }
    }

}