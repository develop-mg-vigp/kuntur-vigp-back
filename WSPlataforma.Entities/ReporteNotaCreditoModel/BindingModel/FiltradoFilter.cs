/*************************************************************************************************/
/*  NOMBRE              :   FiltradoFilter.CS                                                  */
/*  DESCRIPCION         :   Capa Entitie Binding model, declaración de entidades.                */
/*  AUTOR               :   MATERIAGRIS - JOSUE CORONEL FLORES                                   */
/*  FECHA               :   08-11-2022                                                           */
/*  VERSION             :   1.0                                                                  */
/*************************************************************************************************/
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WSPlataforma.Entities.ReporteNotaCreditoModel.BindingModel
{
    public class ProductoFilter
    {
        public int nBranch { get; set; }
    }

    public class NuserCodeFilter
    {
        public int nusercode { get; set; }
        public int nBranch { get; set; }
        public int nProduct { get; set; }
    }
    public class PerfilFilter
    {
        public int nBranch { get; set; }
        public int nProduct { get; set; }
        public int nPerfil { get; set; }
        public int nDias_Ref { get; set; }
        public int nChkPermiso { get; set; }
        public int nusercode { get; set; }
        public string sComentario { get; set; }

    }
}
