using LICL_ERP_FAJ.Core.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LICL_ERP_FAJ.Core.Entities
{
    public class Cls_EstructuraCentroCosto_BE : Cls_Common_BE
    {
        public string anio { get; set; }
        public string mes { get; set; }
        public string estructura { get; set; }
        public string tipo { get; set; }
        public string centrocosto { get; set; }
        public decimal porcentaje { get; set; }
        public string descripcion { get; set; }
        public string marcar { get; set; }
        public string numeracion { get; set; }
        public Cls_EstructuraCentroCostoTipo_BE CentroCostoTipo { get; set; }

    }

    public class Cls_EstructuraCentroCostoTipo_BE : Cls_Common_BE
    {
        public string tipo { get; set; }
        public string descripcion { get; set; }

    }

}

