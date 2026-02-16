using System;

namespace LICL_ERP_FAJ.Core.Entities
{
    public class Cls_DetaNotaCreditoDebitoPorDoc_BE : Cls_Base_BE
    {
        public string SerDocumento { get; set; }
        public string CodDocumento { get; set; }
        public string NroDocumento { get; set; }
        public DateTime FechEmision { get; set; }
        public short CodTipMov { get; set; }
        public string NroLetra { get; set; }
        public string NroRenovacion { get; set; }
        public DateTime FechaEmiLet { get; set; }
        public short CodMoneda { get; set; }
        public string Moneda { get; set; }
        public decimal TotSaldo { get; set; }
        public decimal TotAplicado { get; set; }
        public DateTime FechaAplicacion { get; set; }
        public decimal TipoCambio { get; set; }
        public decimal Importe { get; set; }
        public string Periodo { get; set; }
        public string NroCtaCorriente { get; set; }
        public string NroDocOrigen { get; set; }
        public string CodDocOrigen { get; set; }
        public string CodCtaCorriente { get; set; }
        public string Dato4 { get; set; }
        public string Dato5 { get; set; }
        public short CodEstado { get; set; }
        public string UserReg { get; set; }

        public string DescCliente { get; set; }
        public string FormaPago { get; set; }
        public bool chekeado { get; set; }

    }
}

