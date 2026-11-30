/*************************************************************************************************/
/*  NOMBRE              :   FiltradoVM.CS                                                          */
/*  DESCRIPCION         :   Capa Entitie View Model, declaración de entidades.                   */
/*  AUTOR               :   MATERIAGRIS - JOSUE CORONEL FLORES                                   */
/*  FECHA               :   08-11-2022                                                           */
/*  VERSION             :   1.0                                                                  */
/*************************************************************************************************/
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WSPlataforma.Entities.ReporteNotaCreditoModel.ViewModel
{
    public class BranchVM
    {
        public int nBranch { get; set; }
        public string sDescript { get; set; }
    }
    public class ProductVM
    {
        public Int64 nBranch { get; set; }
        public Int64 nProduct { get; set; }
        public string sDescript { get; set; }
        public string tipProduct { get; set; }
        public int nParameter { get; set; }
        public string sDes_para { get; set; }
    }
    public class TipoConsultaVM
    {
        public int nTipoConsulta { get; set; }
        public string sDescript { get; set; }
    }

    public class PermisoUserVM
    {
        public int p_ncode { get; set; }
    }

    public class PerfilVM
    {
        public int nPerfil { get; set; }
        public string sDescript { get; set; }
    }

    public class ListPerPerfil
    {
        public List<P_TABLE> lista { get; set; }
        public class P_TABLE
        {
            public string estado { get; set; }
            public string fecha_modf { get; set; }
            public string comentario { get; set; }
            public string usuario { get; set; }
            public string perfil { get; set; }
            public string diasref { get; set; }
            public int checkmod { get; set; }
        }
        public int P_EST { get; set; }
        public string P_MENSAGE { get; set; }
    }

}
