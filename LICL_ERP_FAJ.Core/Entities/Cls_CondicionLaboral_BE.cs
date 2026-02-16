using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LICL_ERP_FAJ.Core.Entities
{
    public class Cls_CondicionLaboral_BE
    {
        public string CodigoCondicion { get; set; }

        public string Descripcion { get; set; }

        public string Activo { get; set; }

        public string Usuario { get; set; }

        public DateTime FechaSistema { get; set; }

        public string UsuarioModifica { get; set; }

        public DateTime FechaModifica { get; set; }
    }
}

