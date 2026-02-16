using LICL_ERP_FAJ.Core.Common;
using System;

namespace LICL_ERP_FAJ.Core.Entities
{
    public class Cls_Producto_BE : Cls_Common_BE
    {
        public string CodProducto { get; set; }
        public string CodFamilia { get; set; }
        public Cls_Familias_BE Familias { get; set; }   
        public string Descripcion { get; set; }
        public string CodUnidadMedida { get; set; }
        public Cls_UnidadMedida_BE UnidadMedida { get; set; }
        public int StockMinimo { get; set; }
        public DateTime FechaBaja { get; set; }
        public string Ubicacion { get; set; }
        public double PrecioRef { get; set; }
        public string FlagImg { get; set; }
        public string Nom { get; set; }
        public double PrecioVenta { get; set; }
        public string TipoProducto { get; set; }
        public double CantidadEquivalente { get; set; }
        public string UnidadMedidaClinica { get; set; }
        public string AfectoIgv { get; set; }
        public double PrecioVentaEquivalente { get; set; }
        public Cls_Especifica_BE Especifica_BE { get; set; }  
        
    }
}

