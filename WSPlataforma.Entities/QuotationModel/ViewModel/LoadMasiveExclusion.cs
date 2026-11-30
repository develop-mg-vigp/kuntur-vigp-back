namespace WSPlataforma.Entities.QuotationModel.ViewModel
{
    public class LoadMasiveExclusion
    {
        public LoadMasiveExclusion(string[] line_array)
        {
            Ramo = line_array[0];
            Producto = line_array[1];
            Poliza = line_array[2];
            TipoDocumento = line_array[3];
            NumeroDocumento = line_array[4];
            ApePaterno = line_array[5];
            ApeMaterno = line_array[6];
            Nombres = line_array[7];
            Prima = line_array[8];
            FechaExclusion = line_array[9];

        }

        public string Ramo { get; set; }
        public string Producto { get; set; }
        public string Poliza { get; set; }
        public string TipoDocumento { get; set; }
        public string NumeroDocumento { get; set; }
        public string ApePaterno { get; set; }
        public string ApeMaterno { get; set; }
        public string Nombres { get; set; }
        public string Prima { get; set; }
        public string FechaExclusion { get; set; }
    }
}
