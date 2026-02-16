using System;

namespace LICL_ERP_FAJ.Core.Entities
{
    public class CLS_CuentaBancaria_BE : Cls_Base_BE
    {
        public string CodEmpresa { get; set; }
        public string CodUnidadNegocio { get; set; }
        public string NroInterno { get; set; }
        public string CodBanco { get; set; }
        public string Banco { get; set; }
        public string NumeroCuenta { get; set; }
        public string CodEstado { get; set; }
        public string Estado { get; set; }
        public string CodMoneda { get; set; }
        public string Moneda { get; set; }
        public string Titular { get; set; }
        public string TipoCta { get; set; }
        public string CtaGeneral { get; set; }
        public string CtaEmpresarial { get; set; }
        public string TipoManejo { get; set; }
        public string ControlCheque { get; set; }
        public string TCNInicio { get; set; }
        public string TCNFin { get; set; }
        public decimal Debe { get; set; }
        public decimal Haber { get; set; }
        public decimal Saldo { get; set; }

        public string TCNActual { get; set; }
        public string TCDInicio { get; set; }
        public string TCDFin { get; set; }
        public string TCDActual { get; set; }
        public string CodPersona { get; set; }
        public string Sucursal { get; set; }
        public string Corresponsable { get; set; }
        public string Dato1 { get; set; }
        public string Dato2 { get; set; }
        public string Dato3 { get; set; }
        public string Dato4 { get; set; }
        public string Dato5 { get; set; }
        public string UserReg { get; set; }
        public DateTime FechReg { get; set; }
        public string UserMod { get; set; }
        public DateTime FechMod { get; set; }
        public string Referencia { get; set; }

    }
}

