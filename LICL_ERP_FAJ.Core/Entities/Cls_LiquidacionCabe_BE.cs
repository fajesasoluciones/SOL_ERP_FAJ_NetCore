using System;

namespace LICL_ERP_FAJ.Core.Entities
{
    public class Cls_LiquidacionCabe_BE : Cls_Base_BE
    {
        public string NroLiquidacion { get; set; }
        public string CodEntregaRendir { get; set; }

        public DateTime FechRegistro { get; set; }
        public DateTime FechEntrRendir { get; set; }

        public string CodMoneda { get; set; }
        public string Moneda { get; set; }
        public string CodBeneficiario { get; set; }
        public string Beneficiario { get; set; }
        public string Referencia { get; set; }
        public decimal Monto { get; set; }
        public decimal TotImporte { get; set; }
        public decimal Saldo { get; set; }
        public int FlagCierre { get; set; }
        public DateTime FechCierre { get; set; }

        // Datos Para detalle 
        public string TipDocumento { get; set; }
        public string NroDocumento { get; set; }
        public DateTime FecDocumento { get; set; }
        public string Movimiento { get; set; }
        public string Concepto { get; set; }
        public decimal TCambio { get; set; }
        public string CodigoCC { get; set; }
        public string CentroGasto { get; set; }
        public string NroOrdenTrabajo { get; set; }
        public decimal DetaTotImp { get; set; }
        
        public string Proveedor { get; set; }
        public string FlagLiquidacion { get; set; }
        
        public string Deta_Liquidacion { get; set; } //para guardar el insert extendido
        public string Deta_xmlRegCompras { get; set; } //XML Para Actualizar Registro de Compras.

        // REPORTE -----------
        public string Mes { get; set; }
        public string anio { get; set; }
        public string RendirPor { get; set; }

        public DateTime Fecha01 { get; set; }
        public DateTime Fecha02 { get; set; } 


    }
}

