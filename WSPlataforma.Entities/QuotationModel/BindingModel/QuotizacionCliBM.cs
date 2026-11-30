namespace WSPlataforma.Entities.QuotationModel.BindingModel
{
    public class QuotizacionCliBM
    {
        public int idRamo { get; set; }
        public int idProducto { get; set; }
        public string externalId { get; set; }
        public int idTipoDocumento { get; set; }
        public string numeroDocumento { get; set; }
        public string nombre { get; set; }
        public string apellidoPaterno { get; set; }
        public string apellidoMaterno { get; set; }
        public string correo { get; set; }
        public string fechaNacimiento { get; set; }
        public int idUsuario { get; set; }
    }

    public class contratanteBM  //AVS  INTERCONEXION SABSA
    {

        public string codigoTipoDocumento { get; set; }
        public string numeroDocumento { get; set; }
        public string nombreCompleto { get; set; }
        public string nombres { get; set; }
        public string apellidoPaterno { get; set; }
        public string apellidoMaterno { get; set; }
        public string correoElectronico { get; set; }
        public string telefono { get; set; }
        public string direccion { get; set; }
        public string ubigeo { get; set; }
        public string sede { get; set; }
    }

    public class intermediariosBM
    {

        public string codigoExterno { get; set; }
        public string codigoTipoDocumento { get; set; }
        public string numeroDocumento { get; set; }
        public string nombreCompleto { get; set; }
        public string nombres { get; set; }
        public string apellidoPaterno { get; set; }
        public string apellidoMaterno { get; set; }
        public string codigoTipoCorredor { get; set; }
        public double gastoAsesoria { get; set; }
        public double gastoAsesoriaPropuesto { get; set; }
        public string ubigeo { get; set; }
        public string direccion { get; set; }
        public string correoElectronico { get; set; }
        public string telefono { get; set; }

    }

    public class riesgosBM
    {
        public string codigoProducto { get; set; }
        public string codigoPlan { get; set; }
        public string codigoCategoria { get; set; }
        public int cantidadTrabajador { get; set; }
        public double planillaTotal { get; set; }
        public double tasaCalculada { get; set; }
        public double tasaPropuesta { get; set; }
        public double primaMensualAutorizada { get; set; }
    }

}
