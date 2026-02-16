using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LICL_ERP_FAJ.Core.Entities
{
    public class Cls_AsistHorario_BE
    {
        public string CodigoHorario { get; set; }

        public string Descripcion { get; set; }

        public string Tipo { get; set; }

        public string UsuarioRegistra { get; set; }

        public DateTime FechaRegistra { get; set; }
    }
}

