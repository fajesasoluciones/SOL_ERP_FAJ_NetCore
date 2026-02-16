using System;

namespace LICL_ERP_FAJ.Core.Entities
{
    public class Cls_DetaCtaCorriente_BE : Cls_Base_BE
    {
        public string CodCtaCorriente { get; set; }
        public string NroCtaCorriente { get; set; }

        public string DTComprobante { get; set; }
        public string CodDocumento { get; set; }
        public string NroDocumento { get; set; }
        public DateTime FechRegistro { get; set; }
        public string CodDocReferencia { get; set; }
        public string NroDocReferencia { get; set; }
        public DateTime FechReferencia { get; set; }
        public short CodMoneda { get; set; }
        public string Concepto { get; set; }
        public decimal Debe { get; set; }
        public decimal Haber { get; set; }
        public decimal Saldo { get; set; }
        public string ModoPago { get; set; }

        public string CodTipoTarjeta { get; set; }
        public string NroTarjeta { get; set; }
        public bool TipoCheque { get; set; }
        public string NroCheque { get; set; }
        public DateTime FechaCheque { get; set; }
        public string NroCajaChica { get; set; }
        public string NroLiquidacion { get; set; }
        
        public string CodL670 { get; set; }
        public string CodI670 { get; set; }
        public string xmlDetaCtaCorriente { get; set; }
        public string xmlLibroBanco { get; set; }

        public short CodBanco  { get; set; }
        public string Banco { get; set; }
        
        public string NroCuenta { get; set; }

        public string NroComprobante { get; set; }
        public decimal TipoCambio { get; set; }
        public string CodBeneficiario { get; set; }
        public decimal MontoDebe { get; set; }
        public string NroControl { get; set; }
        public string Moneda { get; set; }
        public string CodPersona { get; set; }

    }

}

