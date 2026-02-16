using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using LICL_ERP_FAJ.Core.Entities;

namespace LICL_ERP_FAJ.Core.Entities
{
    public class Cls_LiquidacionSubDeta_BE : Cls_Base_BE
    {
        public DateTime FecDocumento { get; set; }
        public string NroPLaca { get; set; }
        public string NroPedido { get; set; }
        public decimal Monto { get; set; }
        public string Glosa { get; set; }
        public Int32 Item { get; set; }
        public string CodigoPersona { get; set; }
        public string NombreORazonSocial { get; set; }


    }

}

