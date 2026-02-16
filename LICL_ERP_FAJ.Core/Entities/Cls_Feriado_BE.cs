using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace LICL_ERP_FAJ.Core.Entities
{
    public class Cls_Feriado_BE
    {
        public DateTime Fecha { get; set; }
        public string  Descripcion { get; set; }


        public DateTime FechaAnterior { get; set; }

        public string Fijo { get; set; }
    }
}

