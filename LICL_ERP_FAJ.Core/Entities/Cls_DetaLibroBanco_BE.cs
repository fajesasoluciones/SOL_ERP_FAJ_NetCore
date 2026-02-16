using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace LICL_ERP_FAJ.Core.Entities
{
    public class Cls_DetaLibroBanco_BE : Cls_Base_BE
    {
        public string NroControl { get; set; }
        public int Item { get; set; }
        public string CodPersona { get; set; }
        public string Persona { get; set; }
        public string TipoDocumento { get; set; }
        public string NroDocumento { get; set; }
        public string CuentaDebe { get; set; }
        public string CuentaHaber { get; set; }
        public string CodCentroCosto { get; set; }
        public string Concepto { get; set; }
        public decimal Importe { get; set; }
        public Int16 CodEstado { get; set; }

        public string CodBeneficiario { get; set; }
        public string NroLiquidacion { get; set; }
        public string CodEntregaRendir { get; set; }

    }
}

