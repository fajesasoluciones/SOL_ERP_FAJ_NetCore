using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace LICL_ERP_FAJ.Core.Entities
{
    public class Cls_Parametros_BE
    {
        public decimal PresMin { get; set; }
        public decimal PresMinPerGra { get; set; }
        public decimal PresMaxUnAval { get; set; }
        public decimal PresMax { get; set; }
        public byte PerMin { get; set; }
        public byte PerMax { get; set; }
        public decimal IGV { get; set; }
        public decimal MoraDiariaPEN { get; set; }
        public decimal MoraDiariaUSD { get; set; }
        public decimal PorcIngCuota { get; set; }

    }
}

