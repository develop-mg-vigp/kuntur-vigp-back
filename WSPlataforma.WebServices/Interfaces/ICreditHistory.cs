using WSPlataforma.Entities.HistoryCreditServiceModel.BindingModel;

namespace WSPlataforma.WebServices.Interfaces
{
    public interface ICreditHistory
    {
        string consultar(ConsultBM consultBM);
    }
}