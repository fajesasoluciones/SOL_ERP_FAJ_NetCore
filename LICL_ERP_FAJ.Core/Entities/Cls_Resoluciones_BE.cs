using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LICL_ERP_FAJ.Core.Entities
{
    public class Cls_Resoluciones_BE
    {
        public int indice { get; set; }

        public Cls_TipoResoluciones_BE tiporesolucion { get; set; }

        public string descripcion { get; set; }
        public string periodo  { get; set; }

        public string fecha { get; set; }
        public string observacion { get; set; }

        public string activo { get; set; }

        public string usuario { get; set; }
        public DateTime fechasistema { get; set; }

        public string  usuriomodifica { get; set; }
        public DateTime fechamodifica { get; set; }


    }
}

