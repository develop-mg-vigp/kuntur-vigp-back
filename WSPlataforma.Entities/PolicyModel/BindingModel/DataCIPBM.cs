namespace WSPlataforma.Entities.PolicyModel.BindingModel
{
    public class DataCIPBM
    {
        public int tipoSolicitud { get; set; }
        public string monto { get; set; }
        public string correo { get; set; }
        public string conceptoPago { get; set; }
        public string nombres { get; set; }
        public string Apellidos { get; set; }
        public string ubigeoINEI { get; set; }
        public string tipoDocumento { get; set; }
        public string numeroDocumento { get; set; }
        public string telefono { get; set; }
        public string ramo { get; set; }
        public string producto { get; set; }
        public string producto_EPS { get; set; } //AVS - INTERCONEXION SABSA 19/08/2023
        public string ExternalId { get; set; }
        public string ExternalId_EPS { get; set; } //AVS - INTERCONEXION SABSA 19/08/2023
        public string quotationNumber { get; set; }
        public string codigoCanal { get; set; }
        public int codUser { get; set; }
        public string Moneda { get; set; }
        public string monto_pension { get; set; } //AVS - INTERCONEXION SABSA 19/08/2023
        public string monto_salud { get; set; } //AVS - INTERCONEXION SABSA 19/08/2023
        public int mixta { get; set; } //AVS - INTERCONEXION SABSA 
        public int flagProducto { get; set; } //AVS - INTERCONEXION SABSA 
        public int eps { get; set; } //AVS - INTERCONEXION SABSA 
        public string tipoPago { get; set; }
    }
}
