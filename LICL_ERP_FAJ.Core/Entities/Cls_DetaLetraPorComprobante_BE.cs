using System;

namespace LICL_ERP_FAJ.Core.Entities
{
    public class Cls_DetaLetraPorComprobante_BE : Cls_Base_BE
    {
        public string Periodo { get; set; }
        public int NroInterno { get; set; }
        public string NroCanje { get; set; }
        public string NroRenovacion { get; set; }
        public string CodPersona { get; set; }
        public string DescCliente { get; set; }

        public decimal TipoCambio { get; set; }
        public short CodMoneda { get; set; }
        public string Moneda { get; set; }
        public short CodFormaPago { get; set; }
        public string FormaPago { get; set; }

        public string CodDocumento { get; set; }
        public string NroDocumento { get; set; }
        public DateTime FechEmision { get; set; }
        public DateTime FechVencimiento { get; set; }
        public decimal TotSaldo { get; set; }
        public decimal Retencion { get; set; }
        public decimal TotCanje { get; set; }
        public decimal TotImporte { get; set; }
        public string UserReg { get; set; }

        public string NroLetra { get; set; }
        public string CodCtaCorriente { get; set; }
        public string NroCtaCorriente { get; set; }

        public string Cliente { get; set; }

        public decimal TotSalLetOrig { get; set; }
        public string NroRenov { get; set; }
        public string NroLetInicial { get; set; }


    }
}

