/*************************************************************************************************/
/*  NOMBRE              :   HorariosVM.CS                                                         */
/*  DESCRIPCION         :   Capa Entitie View Model, declaración de entidades.                   */
/*  AUTOR               :   MATERIAGRIS - JOSUE CORONEL FLORES                                   */
/*  FECHA               :   18-10-2022                                                           */
/*  VERSION             :   1.0                                                                  */
/*************************************************************************************************/
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WSPlataforma.Entities.AwsDesgravamenModel.ViewModel
{
    public class HorariosVM
    {
        public int NBRANCH { get; set; }
        public string SBRANCH { get; set; }
        public int NPRODUCT { get; set; }
        public string SPRODUCT { get; set; }
        public int NDIA { get; set; }
        public string SDIA { get; set; }
        public int HoraSiguienteDia { get; set; }
        public string horaIniList { get; set; }
        public string minutoIniList { get; set; }
        public string horaFinList { get; set; }
        public string minutoFinList { get; set; }
        public Int64 NUSERCODE { get; set; }

        public DateTime DHORA_INICIO { get; set; }
        public DateTime DHORA_FIN { get; set; }
        public int NPOLICY { get; set; }

    }

    public class horaMigraVM {
        public string NPRODUCT { get; set; }
        public string NPOLICY { get; set; }
        public string NRUC { get; set; }
        public int NBILL { get; set; }
    }

    public class newHoraPolVM
    {
        public int NLEER { get; set; }
        public int NVALIDAR { get; set; }
        public int NEMITIR { get; set; }
        public int NFACTURAR { get; set; }
        public int NTOTAL { get; set; }

        public int NPRODUCT { get; set; }
        public int NPOLICY { get; set; }
    }

   
    public class SimpModelVM
    {
        public int Id { get; set; }
        public string Description { get; set; }
        
        public List<detHoraPolVM> detHora { get; set; }
        public class detHoraPolVM
        {
            public int NTIME { get; set; }
            public int NPROCESS { get; set; }
        }
    }
}
