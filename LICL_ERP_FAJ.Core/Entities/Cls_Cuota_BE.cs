using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace LICL_ERP_FAJ.Core.Entities
{
    public class Cls_Cuota_BE
    {
        public int IdCuota { get; set; }
        public int IdSolicitud { get; set; }
        public byte NroCuota { get; set; }
        public DateTime FechaCuota { get; set; }
        public string CodMoneda { get; set; }
        public double SaldoPrestamo { get; set; }
        public double Interes { get; set; }
        public double IGVInteres { get; set; }
        public double InteresCom
        {
            get { return this.Interes + this.IGVInteres; }
        }
        
        public double Amortizacion { get; set; }
        public double Cuota { get; set; }

        public double SaldoAlFinal { get; set; }
        public string CuotaLetras { get; set; }
        public string CuotaLetras2 { get; set; }
        public string CodEstado { get; set; }


        public string xmlCuotas { get; set; }

        public string Estado { get; set; }

        public double Pago { get; set; }

        public DateTime FechaPago { get; set; }

        public string apepatsolicita { get; set; }

        public string apematsolicita { get; set; }

        public string nombresolicita { get; set; }

        public string CodBancario { get; set; }
    }
}

