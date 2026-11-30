using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WSPlataforma.DA;
using WSPlataforma.Entities.AwsDesgravamenModel.ViewModel;
using WSPlataforma.DA;
using System.Data;
//using WSPlataforma.Entities.MaintenancePlanesAsistModel.ViewModel;

namespace WSPlataforma.Core
{
    public class AwsDesgravamenCORE
    {
        AwsDesgravamenDA awsDesgravamenDA = new AwsDesgravamenDA();

        public List<HorariosVM> getHorasList()
        {
            return awsDesgravamenDA.getHorasList();
        }

        public SimpModelVM SaveUsingOracleBulkCopy(DataTable data)
        {
            return awsDesgravamenDA.SaveUsingOracleBulkCopy(data);
        }


    }
}
