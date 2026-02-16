using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace LICL_ERP_FAJ.Core.Entities
{
    public class Cls_ProductoCredito_BE
    {
        public string CodProducto { get; set; }
        public decimal TEAMin { get; set; }
        public decimal TEAMax { get; set; }
        public byte PlazoAnioMax { get; set; }
        public byte PlazoMesMax { get; set; }
        public decimal LimiteCredito { get; set; }

    }
}

