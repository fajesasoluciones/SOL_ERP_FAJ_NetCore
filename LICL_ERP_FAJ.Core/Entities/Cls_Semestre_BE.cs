using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LICL_ERP_FAJ.Core.Entities
{
    public class Cls_Semestre_BE
    {
        public int Orden { get; set; }

        public string Semestre { get; set; }

        public string Descripcion { get; set; }

        public DateTime FechaInicio { get; set; }

        public DateTime FechaFin { get; set; }

        public Cls_TipoSemestre_BE TipoSemestre { get; set; }   

        public int Vigente { get; set; }

        public int Activo { get; set; }

        public string Cerrado { get; set; }
    }
}

