using System;
namespace LICL_ERP_FAJ.Core.Entities
{
    public class Cls_Deta_CXC_Cobranza_BE : Cls_Base_BE
    {
        public string Periodo { get; set; }
        public string NroLiquidacion { get; set; }
        public int Item { get; set; }
        public string CodDocumento { get; set; }
        public string NroDocumento { get; set; }
        public DateTime Fecha { get; set; }
        public short CodMoneda { get; set; }
        public string Moneda { get; set; }
        public short FormaPago { get; set; }
        public string DesFormaPago { get; set; }
        public short CodBanco { get; set; }
        public string Banco { get; set; }
        public string NroCuenta { get; set; }
        public string NroCheque { get; set; }
        public decimal Importe { get; set; }
        //public Int16 TipoMovi { get; set; }
        //public string CodBeneficiario { get; set; }
        
        public string Referencia { get; set; }
        public byte Estado { get; set; }
        public string DescEstado { get; set; }

        public string CodCtaCorriente { get; set; }
        public string NroCtaCorriente { get; set; }
        public string NroComprobante { get; set; }

        public decimal Detraccion { get; set; }
        public decimal ImpDetraccion { get; set; }

        /// <summary>
        /// Biene hacer el TotSaldo del documento de origen. Servira para que el Importe no supere.
        /// </summary>
        public decimal TotSaldo { get; set; }
        public decimal DiferenciaRedondeo { get; set; }
        public decimal ImpOrigen { get; set; }


    }
}

