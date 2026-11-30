namespace WSPlataforma.Entities.ReportModel.ViewModel
{
    public class ReportProcedureVM
    {
        public dynamic NPRODUCT { get; set; }
        public dynamic NBRANCH { get; set; }
        public dynamic NID_TRAMITE { get; set; }
        public dynamic NID_COTIZACION { get; set; }
        public dynamic POLICY { get; set; }
        public dynamic DFECHA_CREATE { get; set; }
        public dynamic DHORA_CREATE { get; set; }
        public dynamic SUUSERCODE_OPERA { get; set; }
        public dynamic STRANSAC_TYPE { get; set; }
        public dynamic SSTATUS_TRA { get; set; }
        public dynamic SCOMENTARIO_OPERA { get; set; }
        public dynamic TYPE_ACCOUNT { get; set; }
        public dynamic DFECHA_ASSIGNED_OPERA { get; set; }
        public dynamic DFECHA_ASSIGNED_OPERA_HORA { get; set; }
        public dynamic DFECHA_DER_TECNICA { get; set; }
        public dynamic DFECHA_DER_TECNICA_HOUR { get; set; }
        public dynamic DFECHA_RES_TECNICA { get; set; }
        public dynamic DFECHA_RES_TECNICA_HOUR { get; set; }
        public dynamic DFECHA_DER_EJECCOM { get; set; }
        public dynamic DFECHA_DER_EJECCOM_HOUR { get; set; }
        public dynamic DFECHA_RES_EJECCOM { get; set; }
        public dynamic DFECHA_RES_EJECCOM_HOUR { get; set; }
        public dynamic DFECHA_ATTENDED_OPERA { get; set; }
        public dynamic DFECHA_ATTENDED_OPERA_HOUR { get; set; }
        public dynamic NTIME_ATTENDED { get; set; }
        public dynamic SUUSERCODE_COMMER { get; set; }

        public dynamic NTIME_ATTENDED_TECNICA { get; set; }
        public dynamic NTIME_MIN_ATTEND_TECNICA { get; set; }
        public dynamic NTIME_MIN_ATTENDED { get; set; }
        public dynamic NTIME_MIN_ATTENDED_OPERA_TECNICA { get; set; }

        public dynamic NSTATUS_TRA_HOMOLOG { get; set; }
        public dynamic SSTATUS_TRA_HOMOLOG { get; set; }
        public dynamic SMOTIVO_RECHAZO { get; set; }
        public dynamic NTIME_MIN_TOTAL { get; set; }
        public dynamic NFLAG_HOURS { get; set; }
        public dynamic NTIME_COMM_TIME_TOTAL { get; set; }
        public dynamic NTIME_COMM_TIME_TOTAL_MINUTE { get; set; }
        public dynamic NTIME_HOUR_TOTAL { get; set; }
        public dynamic DFECHA_RES_CCOM { get; set; }
        public dynamic DFECHA_RES_CCOM_HOUR { get; set; }


    }

    public class ProcedureStatus
    {
        public object NSTATUS_TRA { get; set; }
        public object SDESCRIPT { get; set; }
        public object NEND_FLAG { get; set; }
    }
}
