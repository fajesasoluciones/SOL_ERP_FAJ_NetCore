using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace LICL_ERP_FAJ.Core.Entities
{
    public class Cls_Kardex_BE
    {
        public string COTPOOPE { get; set; }
        public string Fila { get; set; }

        public string CodEmpresa { get; set; }
        public string CodUnidadNegocio { get; set; }
        public string CodAlmacen { get; set; }
        public String Almacen { get; set; }

        public string TipoMovimiento { get; set; }
        public string NroParteEntrada { get; set; }
        public string CodDocumento { get; set; }
        public string NroDocumento { get; set; }
        public string NroOrdenCompra { get; set; }
        public string NroFactura { get; set; }
        public string NroGuiaRemision { get; set; }

        public string CodProducto { get; set; }
        public string DescripProduc { get; set; }

        public string TipoRegistro { get; set; }
        public string FecMovimiento { get; set; }
        public string CantOrdenCompra { get; set; }
        public string PrecUnitOCompra { get; set; }
        public string CodUnidadMedida { get; set; }
        public string StockActual { get; set; }
        public string PrecPromedio { get; set; }
        public string CodUMedKrd { get; set; }
        public string CentroCosto { get; set; }
        public string Ejercicio { get; set; }
        public string UserReg { get; set; }
        public String PeriodoAAMM { get; set; }
        public string NroRegistro { get; set; }
        public String xmlKardex { get; set; }


        public string descripUM { get; set; }
        public string DescripTM { get; set; }
        public DateTime FecMovimientodel { get; set; }


        public String SWFECHAS { get; set; }
        public DateTime FECHA1 { get; set; }
        public DateTime FECHA2 { get; set; }


        //  Entidades para Reporte
        public byte[] Logo { get; set; }
        public String NroMOA { get; set; }
        public String Embarcacion { get; set; }
        public decimal StockFrutales { get; set; }

        public DateTime FechaRetiro { get; set; }
        public decimal CantRetiro { get; set; }
        public String NroOProduccion { get; set; }

        // -----------
        public decimal CantIngreso { get; set; }
        public decimal PrecioUnitIng { get; set; }
        public decimal ValorIngreso { get; set; }

        public decimal CantSalida { get; set; }
        public decimal PrecioUnitSal { get; set; }
        public decimal ValorSalida { get; set; }
        public decimal ValorSaldo { get; set; }
        public string Result { get; set; }

        public string TipoDocumento { get; set; }

        public string Serie { get; set; }

        public string Numero { get; set; }

        public string TipoExistencia { get; set; }

        public decimal CostroTotal { get; set; }

        public DateTime Periodo { get; set; }


        //PROPIEDADES PARA REPORTE EN CRYSTAL
        public int CantE { get; set; }

        public decimal PrecioE { get; set; }

        public decimal CostoTotE { get; set; }

        public decimal CantS { get; set; }

        public decimal PrecioS { get; set; }

        public decimal CostoTotS { get; set; }

        public decimal SaldoCant { get; set; }

        public decimal SaldoCosto { get; set; }

        public decimal SaldoTotal { get; set; }

        public string Glosa { get; set; }
    }
}

