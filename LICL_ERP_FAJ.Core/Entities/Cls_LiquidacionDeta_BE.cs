using System;

namespace LICL_ERP_FAJ.Core.Entities
{
    public class Cls_LiquidacionDeta_BE : Cls_Base_BE
    {
        public string NroLiquidacion { get; set; }
        public string Secuencia { get; set; }
        public string TipDocumento { get; set; }
        public string NroDocumento { get; set; }
        public DateTime FecDocumento { get; set; }
        public string CodMoneda { get; set; }
        public string Moneda { get; set; }
        public decimal TotImporte { get; set; }
        public string TipMovimiento { get; set; }
        public string Movimiento { get; set; }

        public string Concepto { get; set; }
        public decimal TCambio { get; set; }
        public string CodigoCC { get; set; }
        public string CentroGasto { get; set; }
        public string CodInterno { get; set; }
        public string NroOrdenTrabajo { get; set; }

        public string SalBeneficiario { get; set; }
        public string SalNroLiquidacion { get; set; }
        public string SalCodEntregaRendir { get; set; }
        public string Sub_Detalle { get; set; }
        
        public string RendirPor { get; set; }
        public string NroPLaca { get; set; }



    }
}

