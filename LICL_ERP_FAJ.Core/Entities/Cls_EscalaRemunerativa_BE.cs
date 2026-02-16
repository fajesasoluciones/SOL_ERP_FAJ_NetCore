using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LICL_ERP_FAJ.Core.Entities
{
    public class Cls_EscalaRemunerativa_BE
    {
        public string CodigoEscalaRemunerativa { get; set; }

        public string Periodo { get; set; }

        public Cls_TipoEscalaRemunerativa_BE TipoEscala { get; set; }

        public string Descripcion { get; set; }

        public int HorasAdministrativas { get; set; }

        public int HorasLectivas { get; set; }

        public int HorasNoLectivas { get; set; }

        public Decimal RemuneracionBasica { get; set; }

        public string Activa { get; set; }
    }
}

