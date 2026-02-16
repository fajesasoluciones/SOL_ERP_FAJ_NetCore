using System;

namespace LICL_ERP_FAJ.Core.Entities
{
    public class Cls_CtaCorriente_BE : Cls_Base_BE
    {
        public string NroInterno { get; set; }
        public string CodCtaCorriente { get; set; }
        public string NroCtaCorriente { get; set; }
        public string CodDocumento { get; set; }
        public int TOTDOC { get; set; }
        
        public string NroDocumento { get; set; }
        public DateTime FechEmision { get; set; }
        public DateTime FechVencimiento { get; set; }
        public string Periodo { get; set; }
        public string NroCuota { get; set; }
        public string CodPersona { get; set; }
        public string DescCliente { get; set; }
        public string Cliente { get; set; }
        public decimal TipoCambio { get; set; }
        public short CodMoneda { get; set; }
        public string Moneda { get; set; }
        public short CodFormaPago { get; set; }
        public string FormaPago { get; set; }
        public decimal ImpDscto { get; set; }
        public decimal OtrosDsctos { get; set; }
        public decimal DsctoProntoPago { get; set; }
        public string NroDecreto { get; set; }
        public decimal ImpBruto { get; set; }
        public decimal ImpIGV { get; set; }
        public decimal ImpNeto { get; set; }
        public decimal TotCargo { get; set; }
        public decimal TotDevol { get; set; }
        public decimal TotLetra { get; set; }
        public decimal TotCheque { get; set; }
        public decimal Amotizacion { get; set; }
        public decimal TotSaldo { get; set; }
        public decimal TotSaldoAumentado { get; set; }
        public decimal Retencion { get; set; }

        public decimal TotAplicado { get; set; }
        public string Observacion { get; set; }

        //para saber si esta chekeado
        public bool chekeado { get; set; }
        public DateTime fechaini { get; set; }
        public DateTime fechafin { get; set; }
        public string Anio { get; set; }
        public string Mes { get; set; }
        public string TIPO_REG { get; set; }
        public string TITULO { get; set; }


    }

}

