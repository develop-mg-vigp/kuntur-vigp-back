namespace WSPlataforma.Entities.MaintenanceModel.ViewModel
{
    public class RmaVM
    {
        public dynamic NUMERO { get; set; }
        public dynamic ESTADO { get; set; }
        public string FECHA_MODIF { get; set; }
        public dynamic RMA { get; set; }
        public string INICIO_VIG { get; set; }
        public string FIN_VIG { get; set; }
        public dynamic COMENTARIOS { get; set; }
        public dynamic USUARIO { get; set; }
        public dynamic PERFIL { get; set; }
        public int NTYPE_TRANSAC { get; set; }
        public int NBRANCH { get; set; }
        public int NPRODUCT { get; set; }
        public int NPERFIL { get; set; }
    }
}
