using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace LICL_ERP_FAJ.Core.Entities
{
    public class Cls_TbReglasComprobantePago_BE
    {
        public string CodigoTipoDocumento { get; set; }
        public string CodDocumento { get; set; }
        public byte SerLongitud { get; set; }
        public bool SerLonExacta { get; set; }
        public bool SerTipo { get; set; }
        public bool SerObligatorio { get; set; }
        public byte NumLongitud { get; set; }
        public bool NumLonExacta { get; set; }
        public bool NumTipo { get; set; }
        public bool NumObligatorio { get; set; }
        public bool RegVentas { get; set; }
        public bool RegCompras { get; set; }
        public bool Estado { get; set; }


        public string Consignar { get; set; }

        public string Valor { get; set; }
    }
}

