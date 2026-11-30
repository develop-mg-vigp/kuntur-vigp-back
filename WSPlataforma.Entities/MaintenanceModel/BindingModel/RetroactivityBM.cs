namespace WSPlataforma.Entities.MaintenanceModel.BindingModel
{
    public class RetroactivityBM
    {
        public long NBRANCH { get; set; }
        public long NPRODUCT { get; set; }
        public long NTYPE_TRANSAC { get; set; }
        public long NPERFIL { get; set; }
        public long NRETROACTIVIDAD { get; set; }
        public long NRETRO_DIAS_RETROACTIVOS { get; set; }
        public long NRETRO_DIAS_POSTERIORES { get; set; }
        public string SCOMMENT { get; set; }
        public long NVIGENCIA_COTIZACION { get; set; }
        public long NVIG_DIAS { get; set; }
        public int NUSER_CODE { get; set; }
        public string INICIO_VIGENCIA { get; set; }
        public string P_SISCLIENT_GBD { get; set; }
    }
}
