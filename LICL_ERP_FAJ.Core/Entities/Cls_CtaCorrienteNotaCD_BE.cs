using System;

namespace LICL_ERP_FAJ.Core.Entities
{
    public class Cls_CtaCorrienteNotaCD_BE : Cls_Base_BE
    {
        public string CodCtaCorriente { get; set; }
        public string NroCtaCorriente { get; set; }
        public string SerDocumento { get; set; }
        public string CodDocumento { get; set; }
        public string NroDocumento { get; set; }
        public DateTime FechEmision { get; set; }
        public short CodTipMov { get; set; }
        public string TipoMotivo { get; set; }
        public string NroLetra { get; set; }
        public string NroRenovacion { get; set; }
        public DateTime FechaEmiLet { get; set; }
        public short CodMoneda { get; set; }
        public string Moneda { get; set; }

        public string Periodo { get; set; }
        public string CodLibro { get; set; }
        public short NroCuota { get; set; }

        public string CodPersona { get; set; }
        public string Cliente { get; set; }

        public decimal TipoCambio { get; set; }
        public string CodPersona2 { get; set; }
        public decimal TotAplicado { get; set; }
        public decimal TotSalAplicado { get; set; }
        public decimal ImpBruto { get; set; }
        public decimal ImpIGV { get; set; }
        public decimal ImpNeto { get; set; }
        public decimal Amotizacion { get; set; }
        public decimal TotSaldo { get; set; }
        public string Observacion { get; set; }
        public string Dato1 { get; set; }
        public string Dato2 { get; set; }
        public string Dato3 { get; set; }
        public string Dato4 { get; set; }
        public string Dato5 { get; set; }
        public short CodEstado { get; set; }
        public string UserReg { get; set; }
        public DateTime FECHA1 { get; set; }
        public DateTime FECHA2 { get; set; }


    }
}

