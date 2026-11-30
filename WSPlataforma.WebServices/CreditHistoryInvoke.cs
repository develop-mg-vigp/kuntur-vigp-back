using System;
using System.IO;
using System.Linq;
using System.Xml.Linq;
using WSPlataforma.Entities.HistoryCreditServiceModel.BindingModel;
using WSPlataforma.Entities.HistoryCreditServiceModel.ViewModel;
using WSPlataforma.WebServices.Interfaces;
using WSPlataforma.WebServices.Interfaces.Implement;

namespace WSPlataforma.WebServices
{
    public class CreditHistoryInvoke
    {
        private ICreditHistory _creditHistory;

        public CreditHistoryInvoke()
        {

        }
        public ConsultVM consultar(ConsultBM consultBM)
        {
            ConsultVM response = new ConsultVM();
            _creditHistory = new CreditHistoryImpl();
            response.state = "0";
            try
            {
                //ELog.save(this, "ANETES DE SERVICIO XPERIAN");
                string resws = _creditHistory.consultar(consultBM);
                //ELog.save(this, "LEE SERVICIO XPERIAN" + resws);
                XDocument doc = XDocument.Load(new StringReader(resws));
                XElement root = doc.Root;
                XNamespace ns = root.GetDefaultNamespace();

                XElement firstItem = doc.Descendants(ns + "informe").FirstOrDefault();
                XElement scoreItem = firstItem.Descendants(ns + "score").FirstOrDefault();
                if (scoreItem != null)
                    response.score = scoreItem.Attribute("puntaje").Value;
                else
                    response.score = "-1";
            }
            catch (Exception ex)
            {
                response.state = "-1";
                response.score = "-1";
                response.error = ex.Message;
            }

            return response;
        }
    }
}