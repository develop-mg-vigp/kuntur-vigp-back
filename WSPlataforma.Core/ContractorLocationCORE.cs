using System;
using WSPlataforma.DA;
using WSPlataforma.Entities.BindingModel;
using WSPlataforma.Entities.ViewModel;

namespace WSPlataforma.Core
{
    public class ContractorLocationCORE
    {
        private ContractorLocationDA DataAccessQuery = new ContractorLocationDA();

        public ResponseVM GetContractorLocationList(string contractorId, Int32 limitPerPage, Int32 pageNumber)
        {
            return DataAccessQuery.GetContractorLocationList(contractorId, limitPerPage, pageNumber);
        }
        public ResponseVM UpdateContractorLocation(ContractorLocationBM contractorLocation)
        {
            return DataAccessQuery.UpdateContractorLocation(contractorLocation);
        }
        public ResponseVM DeleteContact(Int32 contactId, Int32 userCode)
        {
            return DataAccessQuery.DeleteContact(contactId, userCode);
        }
        public ResponseVM GetSuggestedLocationType(string contractorId, Int32 userCode) // 1:error , 2: crear sucursal, 3: crear principal
        {
            return DataAccessQuery.GetSuggestedLocationType(contractorId, userCode);
        }
    }
}
