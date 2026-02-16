using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace LICL_ERP_FAJ.Core.Entities
{
    public class Cls_VentasAnual_BE
    {
        public string CodEmpresa { get; set; }
        public string CodUniNegocio { get; set; }
        public int Nro { get; set; }
        public Int32 MesID { get; set; }
        public string Mes { get; set; }
        public string CodProducto { get; set; }
        public string CodPersona { get; set; }
        public string Cliente { get; set; }
        public string Producto { get; set; }
        public Int32 Cantidad { get; set; }
        public decimal Precio { get; set; }
        public decimal Importe { get; set; }
        public decimal TotalSoles { get; set; }
        public Decimal Ventas { get; set; }
        public Decimal Acumulado { get; set; }
        public Decimal Crecimiento { get; set; }
        public Decimal PorcFrenteAnterior { get; set; }
        public Decimal PorcDelTotalCant { get; set; }
        public Decimal PorcDelTotalImporte { get; set; }
        public int Anio { get; set; }
        public string FlagPDF { get; set; }
        
        public string CodDocumento { get; set; }
        public string NroComprobante { get; set; }
        public DateTime FechaEmision { get; set; }
       
    }
}

