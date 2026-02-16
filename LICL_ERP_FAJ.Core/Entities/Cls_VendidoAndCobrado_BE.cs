using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace LICL_ERP_FAJ.Core.Entities
{
    public class Cls_VendidoAndCobrado_BE
    {
        public Int32 AnioV { get; set; }
        /// <summary>
        /// Total vendido
        /// </summary>
        public Decimal TotalV { get; set; }
        /// <summary>
        /// Total Cobrado
        /// </summary>
        public Decimal TotalC { get; set; }
        public Decimal PorCobrar { get; set; }
        public Int32 CantComprobantes { get; set; }
        public Int32 CantCobrados { get; set; }
        public Int32 CantPorCobrar { get; set; }

    }
}

