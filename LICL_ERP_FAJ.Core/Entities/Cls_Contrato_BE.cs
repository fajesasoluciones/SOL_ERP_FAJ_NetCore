using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LICL_ERP_FAJ.Core.Common;

namespace LICL_ERP_FAJ.Core.Entities
{
    public class Cls_Contrato_BE : Cls_Common_BE
    {
        public int numRow { get; set; }

        public Cls_Trabajador_BE Trabajador { get; set; }

        public string Contrato { get; set; }             
        public string XmlContratos { get; set; }

        public List<Cls_DetalleContrato_BE> ContratoDetalle { get; set; } = new List<Cls_DetalleContrato_BE>();
    }
}

