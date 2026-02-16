using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace LICL_ERP_FAJ.Core.Entities
{
   public class Cls_PagoCuota_BE
    {
        public int IdSolicitud { get; set; }
        public byte NroCuota { get; set; }
        public byte IdCuenta { get; set; }
        public decimal Pago { get; set; }
        public string FlagMora { get; set; }
        public decimal Mora { get; set; }
        public string FlagPrepago { get; set; }
        public string FlagPagoFinal { get; set; }
        public string NroBoleta { get; set; }
        public string NroBoletaMora { get; set; }
        public string NroReciboCaja { get; set; }
        public string FlagConcar { get; set; }
        public string NroCompIngresos { get; set; }
        public string NroCompVentas { get; set; }
        public string NroCompVentasMora { get; set; }


        public DateTime FechaPago { get; set; }

        public string TipoPago { get; set; }

        public string UserReg { get; set; }

        public decimal MoraAplicar { get; set; }
    }
}

