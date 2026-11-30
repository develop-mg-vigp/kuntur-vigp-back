using Microsoft.AspNetCore.Http;
using System;
using WSPlataforma.DA;
using WSPlataforma.Entities.AgencyModel.BindingModel;
using GenericResponseVM = WSPlataforma.Entities.AgencyModel.ViewModel.GenericResponseVM;

namespace WSPlataforma.Core
{
    public class AgencyCORE
    {
        AgencyDA DataAccessQuery = new AgencyDA();
        public GenericResponseVM GetBrokerAgencyList(AgencySearchBM dataToSearch)
        {
            return DataAccessQuery.GetBrokerAgencyList(dataToSearch);
        }

        public GenericResponseVM AddAgency(AgencyBM agencyData, IFormFile file)
        {
            return DataAccessQuery.AddAgency(agencyData, file);
        }

        public GenericResponseVM GetLastBrokerList(String clientId, string nbranch, string nproduct, int limitPerpage, int pageNumber)
        {
            return DataAccessQuery.GetLastBrokerList(clientId, nbranch, nproduct, limitPerpage, pageNumber);
        }
    }
}