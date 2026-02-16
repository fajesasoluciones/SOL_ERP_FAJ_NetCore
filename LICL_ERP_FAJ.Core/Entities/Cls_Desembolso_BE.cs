using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace LICL_ERP_FAJ.Core.Entities
{
    public class Cls_Desembolso_BE : Cls_Expediente_BE
    {
        
        public DateTime Fecha { get; set; }
        public decimal Monto { get; set; }



        
        /// <summary>
        /// Propiedad para saber si hubo un desembolso de un expediente.
        /// 0 - No, 1 = Si
        /// </summary>
        public byte FlagDesem { get; set; }
    }
}

