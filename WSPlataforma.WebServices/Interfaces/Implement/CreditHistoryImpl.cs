using System;
using WSPlataforma.Entities.HistoryCreditServiceModel.BindingModel;

namespace WSPlataforma.WebServices.Interfaces.Implement
{
    public class CreditHistoryImpl : ICreditHistory
    {
        public string consultar(ConsultBM consultBM)
        {
            string response = "";
            try
            {
                // CORRECCIÓN: Se agrega el sufijo 'Client' que usa .NET 10
                WSCreditHistoryReference.HCServiceImplClient ws = new WSCreditHistoryReference.HCServiceImplClient();

                response = ws.consultar1(consultBM.idsus, consultBM.clasus, consultBM.tipoid, consultBM.id, consultBM.papellido);
                //response = ws.consultar("", "", "" ,"", "");
                //ELog.save(this, "sale servicio credit history");
            }
            catch (Exception)
            {
                //ELog.save(this, ex.Message);
                throw;
            }
            return response;
        }
    }
}