namespace WSPlataforma.Entities.MaintenanceModel.ViewModel
{
    public class RetroactivityVM
    {
        public dynamic NPERFIL { get; set; }
        public dynamic SDESCRIPT { get; set; }

        public dynamic NUMERO { get; set; }
        public dynamic ESTADO { get; set; }
        public dynamic FECHA_MODIF { get; set; }
        public dynamic SCOMMENT { get; set; }
        public dynamic USUARIO { get; set; }
        public dynamic PERFIL { get; set; }

        public dynamic NCONFIG_DIAS { get; set; }

        public int NRETROACTIVIDAD { get; set; }
        public int NRETRO_DIAS_RETROACTIVOS { get; set; }
        public int NRETRO_DIAS_POSTERIORES { get; set; }
        public int NVIGENCIA_COTIZACION { get; set; }
        public int NVIG_DIAS { get; set; }

        public string DINI_VIGENCIA { get; set; }
        public string DFIN_VIGENCIA { get; set; }
    }

    public class RetroactivityMessageVM
    {
        public int NBRANCH { get; set; }
        public int NPRODUCT { get; set; }
        public int type { get; set; }
        public int transaction { get; set; }
        public int retroactivity { get; set; }
        public string message { get; set; }
    }
}
