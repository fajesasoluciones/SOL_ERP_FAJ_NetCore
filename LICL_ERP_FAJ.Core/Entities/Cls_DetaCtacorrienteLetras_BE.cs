using System;
namespace LICL_ERP_FAJ.Core.Entities
{
	public class Cls_DetaCtaCorrienteLetras_BE : Cls_Base_BE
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
        public decimal Monto { get; set; }
        public decimal InteresesMas { get; set; }
        public decimal InteresesMen { get; set; }
        public decimal TotPortes { get; set; }
        public decimal TotComosion { get; set; }
        public decimal VenComosion { get; set; }
        public string NroRenov { get; set; }
        public decimal TotRenov { get; set; }
    }
}

