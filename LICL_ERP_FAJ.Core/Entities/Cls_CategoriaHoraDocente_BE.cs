using LICL_ERP_FAJ.Core.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LICL_ERP_FAJ.Core.Entities
{
    public class Cls_CategoriaHoraDocente_BE : Cls_Common_BE
    {
        public string CategoriaCosto { get; set; }

        public string Descripcion { get; set; }

        public Decimal Costo { get; set; }

        public string Activo { get; set; }
    }
}

