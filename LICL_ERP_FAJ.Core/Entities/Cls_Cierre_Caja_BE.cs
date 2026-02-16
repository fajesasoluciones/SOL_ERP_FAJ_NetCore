using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace LICL_ERP_FAJ.Core.Entities
{
    public class Cls_Cierre_Caja_BE
    {
        public string CodEmpresa { get; set; }
        public string CodUniNegocio { get; set; }

        public DateTime FecPago { get; set; }
        public string TipoMovimiento { get; set; }
        public string Concepto { get; set; }
        public string CodFormaPago { get; set; }
        public string TipoComprobante { get; set; }
        public string NroComprobante { get; set; }
        public string CheqTransf { get; set; }
        public decimal Monto { get; set; }
        public decimal Comprobantes { get; set; }
        
        public string Observacion { get; set; }
        public string UsrRegistra { get; set; }
        public string OptOBT { get; set; }
        public string CodTerminal { get; set; }
        public string Terminal { get; set; }
        public string CodLocal { get; set; }
        public DateTime FecRegistra { get; set; }
        public String cobranazaXML { get; set; }

        public DateTime FechaCierre { get; set; }
        
    }
}

