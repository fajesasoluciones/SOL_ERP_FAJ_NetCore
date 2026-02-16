using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LICL_ERP_FAJ.Core.Entities
{
    public class Cls_SituacionTrabajador_BE
    {
        public string CodigoSituacion { get; set; }

        public string Nombre { get; set; }

        public string AfiliadoEPS { get; set; }

        public string Estado { get; set; }

        public DateTime FechaSistema { get; set; }

        public string Usuario { get; set; }
    }
}

