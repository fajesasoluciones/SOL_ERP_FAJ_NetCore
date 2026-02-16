using System;

namespace LICL_ERP_FAJ.Core.Entities
{
    public class Cls_TipoCambioDiario_BE
    {
        public string Fila { get; set; }
        public string CodEmpresa { get; set; }
        public string CodUnidadNegocio { get; set; }
        public string CodTipoCambio { get; set; }

        public DateTime FechaTipoCambio { get; set; }
        public string CodMoneda { get; set; }
        public string Moneda { get; set; }
        public decimal ValorVenta { get; set; }
        public decimal ValorCompra { get; set; }
        public string FlagExtorno { get; set; }
        public string UserReg { get; set; }
        public string FechReg { get; set; }
        public string xmlTipoCambio { get; set; }
    }
}

