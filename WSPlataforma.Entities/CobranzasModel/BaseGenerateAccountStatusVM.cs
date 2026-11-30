using System.Collections.ObjectModel;

namespace WSPlataforma.Entities.CobranzasModel
{
    public class BaseGenerateAccountStatusVM
    {
        public dynamic CONTRATANTE { get; set; }
        public dynamic DOCUMENTO { get; set; }
        public dynamic FECHA_ACTUAL { get; set; }
        public ObservableCollection<GenerateAccountStatusVM> clientList = new ObservableCollection<GenerateAccountStatusVM>();
    }
}
