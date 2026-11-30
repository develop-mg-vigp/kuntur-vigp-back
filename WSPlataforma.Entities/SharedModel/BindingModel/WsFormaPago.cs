namespace WSPlataforma.Entities.SharedModel.BindingModel
{
    public class WsFormaPago
    {
        public int scodchannel { get; set; }
        public int scodsalepoint { get; set; }
        public int code { get; set; }
        public int ntypechannel { get; set; }
        public int sdeschannel { get; set; }
        public int sdessalepoint { get; set; }
        public int bpagoefectivo { get; set; }
        public int bvisa { get; set; }
        public int bvoucher { get; set; }
        public int ntipo { get; set; }
        public int bdelivery { get; set; }
        public int splaceholder { get; set; }
        public int ncountcupon { get; set; }
        public int ntotalcupon { get; set; }
        public int nidplan { get; set; }
        public int ncheckcupon { get; set; }
        public int nid { get; set; }
        public int iddoC_TYPE { get; set; }
        public int bfactura { get; set; }
        public int btiporeporte { get; set; }
        public int nsoatgratis { get; set; }
        public int navisomailfact { get; set; }
        public int ncredito { get; set; } //AVS PRY NC

        public int bpagoefectivocredito { get; set; } //AVS PRY NC
    }
}
