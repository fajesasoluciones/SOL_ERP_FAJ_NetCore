using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace LICL_ERP_FAJ.Core.Entities
{
    public class Cls_DetaProforma_BE : Cls_Proforma_BE
    {
        public Int16 ItemProforma { get; set; }
        public string CodProducto { get; set; }
        public bool InafectoIgv { get; set; }
        public bool AfecPercepcion { get; set; }
        public decimal PrecioCompra { get; set; }
        public string CodUnidadMedida { get; set; }
        public decimal CantFalt { get; set; }
        public decimal CantPedida { get; set; }
        public decimal CantEntregada { get; set; }
        public decimal Importe { get; set; }
        public Int16 CodEstado { get; set; }
        public string UsuarioIngreso { get; set; }



        public string Descripl { get; set; }

        public string DescripUMKrdexAlmacen { get; set; }

        public string DesUniMed { get; set; }

        public string CantUMKrdAlmacen { get; set; }

        public string UMKrdAlmacen { get; set; }
    }
}

