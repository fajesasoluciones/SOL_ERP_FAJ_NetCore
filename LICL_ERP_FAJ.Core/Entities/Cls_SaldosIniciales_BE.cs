using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace LICL_ERP_FAJ.Core.Entities
{
    public class Cls_SaldosIniciales_BE
    {
        public string COTPOOPE { get; set; }
        public Int32 Fila { get; set; }
        public string CodEmpresa { get; set; }
        public string CodUnidadNegocio { get; set; }

        public string CodAlmacen { get; set; }
        public string NroParteEntrada { get; set; }
        public string TipoRegistro { get; set; }
        public string TipoMovimiento { get; set; }
        public string CodDocumento { get; set; }
        public string NroDocumento { get; set; }
        public string NroOrdenCompra { get; set; }
        public string NroFactura { get; set; }
        public string NroGuiaRemision { get; set; }
        public string CodProducto { get; set; }
        public DateTime FecMovimiento { get; set; }
        public Decimal CantOrdenCompra { get; set; }
        public Decimal PrecUnitOCompra { get; set; }
        public string CodUnidadMedida { get; set; }
        public Decimal StockActual { get; set; }
        public Decimal PrecPromedio { get; set; }
        public string CodUMedKrd { get; set; }
        public string CentroCosto { get; set; }
        public string Ejercicio { get; set; }
        public String PeriodoAAMM { get; set; }
        public string UserReg { get; set; }
        public Int32 NroRegistro { get; set; }
        public string Glosa { get; set; }

        public String xmlSaldIni { get; set; }
        public string Result { get; set; }
    }
}

