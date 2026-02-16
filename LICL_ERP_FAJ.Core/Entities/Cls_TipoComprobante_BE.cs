using LICL_ERP_FAJ.Core.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LICL_ERP_FAJ.Core.Entities
{
    public class Cls_TipoComprobante_BE : Cls_Common_BE
    {
        public string tipo { get; set; }
        public string descripcion { get; set; }
        public string nbf { get; set; }
        public string estado { get; set; }
        public string abreviatura { get; set; }
        public string abreviatura2 { get; set; }
        public string sunat { get; set; }
        public string almacen { get; set; }
        public string compras { get; set; }
        public string cobranzas { get; set; }
        public string personal { get; set; }
        public string detraccion { get; set; }
        public string felectronicacodigo { get; set; }
        public string clinica { get; set; }



    }
}

