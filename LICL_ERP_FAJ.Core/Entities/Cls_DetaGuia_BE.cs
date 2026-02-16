using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
namespace LICL_ERP_FAJ.Core.Entities
{
	public class Cls_DetaGuia_BE : Cls_GuiaRemision_BE
	{
		public byte Item { get; set; }
		public string CodProducto { get; set; }
        public string Producto { get; set; }
		public string CodUnidadMedida { get; set; }
        public string UnidadMedida { get; set; }
		public int Cantidad { get; set; }
        public decimal PrecioPublico { get; set; }
        public decimal PesoUnitario { get; set; }
    }
}

