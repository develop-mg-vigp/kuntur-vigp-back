using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WSPlataforma.Entities.MapfreIntegrationModel.ViewModel;
using WSPlataforma.Entities.QuotationModel.BindingModel;

namespace WSPlataforma.Entities.QuotationModel.ViewModel
{
    public class TariffVM : ResponseGenericVM
    {
        public List<ProductCotVM> fields { get; set; } = new List<ProductCotVM>();
        public string errorDescription { get; set; }
        public string codProcess { get; set; }
        //public int flagAttach { get; set; }
        public List<ResponseSctr> data { get; set; } = new List<ResponseSctr>();
        public Errors errors { get; set; } = new Errors();

    }

    public class Errors
    {
        public string code { get; set; }
        public string message { get; set; }
    }

    public class ResponseSctr
    {
        public string productCore { get; set; }
        public decimal discount { get; set; }
        public decimal activityVariation { get; set; }
        public decimal commission { get; set; }
        public decimal dEmisionPro { get; set; }
        public decimal igvPro { get; set; }
        public decimal prima_min { get; set; }
        public decimal prima_end { get; set; }
        public decimal primaNetaPrev { get; set; }
        public decimal totalNeto { get; set; }
        public decimal primaCom { get; set; }
        public decimal igv { get; set; }
        public decimal totalBruto { get; set; }
        public decimal totalNetoPre { get; set; }
        public decimal primaComPre { get; set; }
        public decimal igvPre { get; set; }
        public decimal totalBrutoPre { get; set; }
        public decimal totalNetoAut { get; set; }
        public decimal primaComAut { get; set; }
        public decimal igvAut { get; set; }
        public decimal totalBrutoAut { get; set; }
        public decimal prima_minPro { get; set; }
        public decimal prima_minAut { get; set; }
        public decimal prima_minAutBk { get; set; }
        public string mode { get; set; }
        public string process { get; set; }
        public string mensaje { get; set; }
        public string rma { get; set; }
        public string desdeRma { get; set; }
        public string finRma { get; set; }
        public string mes_vencido { get; set; }
        public int valprimaMin { get; set; }
        public string sclient { get; set; }
        public bool factVencido { get; set; }
        public int reload { get; set; }
        public string codProcess { get; set; }
        public int rateType { get; set; }
        public List<RulesSctr> rulesList { get; set; } = new List<RulesSctr>();
        public List<NetRateVM> tasasList { get; set; }
        public List<BrokerTariffVM> brokerList { get; set; }
        public NetRateVM itemTasa { get; set; }
    }

    public class blockRateVM
    {
        public string id { get; set; }
        public bool value { get; set; }
    }
}