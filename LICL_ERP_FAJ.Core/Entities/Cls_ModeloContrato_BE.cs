using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LICL_ERP_FAJ.Core.Entities
{
    public class Cls_ModeloContrato_BE
    {
        public string IdContrato { get; set; }

        public string NombreFormato { get; set; }

        public string TipoContrato { get; set; }

        public string Contenido { get; set; }

        public string Activo { get; set; }

        public string UsuarioRegistro { get; set; }

        public DateTime FechaRegistro { get; set; }

        public string UsuarioModificacion { get; set; }

        public DateTime FechaModificacion { get; set; }
    }
}

