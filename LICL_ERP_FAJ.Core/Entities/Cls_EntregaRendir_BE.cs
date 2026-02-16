using System;

namespace LICL_ERP_FAJ.Core.Entities
{
    public class Cls_EntregaRendir_BE //: Cls_Base_BE
    {
        public string NroInterno { get; set; }
        public DateTime FechRegistro { get; set; }
        public string CodMoneda { get; set; }
        public string Moneda { get; set; }
        public string CodFormaPago { get; set; }
        public string FormaPago { get; set; }

        public string CodBanco { get; set; }
        public string NroCuenta { get; set; }
        public string NroCheque { get; set; }
        public decimal Monto { get; set; }
        public decimal Saldo { get; set; }
        public string CodTipMovimiento { get; set; }
        public string TipMovimiento { get; set; }

        public string CodBeneficiario { get; set; }
        public string Beneficiario { get; set; }

        public string Referencia { get; set; }
        public bool FlagExtorno { get; set; }
        public string CodEstado { get; set; }
        public string Estado { get; set; }

        public string Dato1 { get; set; }
        public string Dato2 { get; set; }
        public string Dato3 { get; set; }
        public string Dato4 { get; set; }
        public string Dato5 { get; set; }
        public DateTime FechReg { get; set; }
        public string UserMod { get; set; }
        public DateTime FechMod { get; set; }
        public string Anio { get; set; }
        public string Mes { get; set; }
        public object CodUnidadNegocio { get; set; }
        public object CodEmpresa { get; set; }
        public object UserReg { get; set; }
        public object COTPOOPE { get; set; }
        public int Fila { get; set; }
    }
}

