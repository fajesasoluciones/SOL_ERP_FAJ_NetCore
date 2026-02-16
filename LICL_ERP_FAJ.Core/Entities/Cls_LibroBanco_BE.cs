using System;

namespace LICL_ERP_FAJ.Core.Entities
{
    public class Cls_LibroBanco_BE : Cls_Base_BE
    {
        public string NroControl { get; set; }
        public string Periodo { get; set; }
        
        public string CodControl { get; set; }
        public string NroControlCompleto { get; set; }
        public DateTime fecha { get; set; }
        public string CodDocumento { get; set; }
        public string SerieDocumento { get; set; }
        
        public string NroDocumento { get; set; }
        public string Afecta { get; set; }
        public string TipoMovimiento { get; set; }
        public string Movimiento { get; set; }
        public string CodBeneficiario { get; set; }
        public string Concepto { get; set; }
        public string Concepto2 { get; set; }
        public Int32 validado { get; set; }

        public short MedioPago { get; set; }
        public string DesMedioPago { get; set; }
        public string CheqTransf { get; set; }
        public decimal Monto { get; set; }
        public decimal MovDebe { get; set; }
        public decimal MovHaber { get; set; }
        public string DefContable { get; set; }
        public string Observacion { get; set; }
        public short CodFlujo { get; set; }
        public string CentroGasto { get; set; }
        public decimal TipoCambio { get; set; }
        public bool Procesado { get; set; }
        public short CodBanco { get; set; }
        public string Banco { get; set; }
        public string NroCuenta { get; set; }
        public short CodMoneda { get; set; }
        public string Moneda { get; set; }
        public decimal SaldoActual { get; set; }
        public string Anio { get; set; }
        public string Mes { get; set; }
        public string NroComprobante { get; set; }
        public string ContaNroComprobante { get; set; }
        public string ContaNroOpeVenta { get; set; }
        
        public DateTime fechaini { get; set; }
        public DateTime fechafin { get; set; }
        public decimal monto2 { get; set; }
        public decimal SaldoAnterior { get; set; }
        public bool chekeado { get; set; }

        public decimal TOTDEBE { get; set; }
        public decimal TOTHABER { get; set; }
        public string GeneraSaldoInicial { get; set; }
        public string Deta_LibroBanco { get; set; }
        public string CodigoTipoPersona { get; set; }
        public string  DesCliente { get; set; }

    }
}

