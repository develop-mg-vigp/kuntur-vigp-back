using System;
using System.Collections.Generic;
using WSPlataforma.Entities.SharedModel.ViewModel;

namespace WSPlataforma.Entities.ProductModel.ViewModel
{
    public class ProductUserVM
    {
        public Int64 NIDPRODUCT { get; set; }
        public String SNAME { get; set; }
        public String SDESCRIPTION { get; set; }
        public String SSLUG { get; set; }
    }

    public class DataSctrVM
    {
        public List<ProductVM> productList { get; set; }
        public List<EpsVM> epsList { get; set; }
        public List<ProductUserVM> productUserList { get; set; }
        public string mensaje { get; set; }
    }


}
