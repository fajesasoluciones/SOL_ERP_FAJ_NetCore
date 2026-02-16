using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LICL_ERP_FAJ.Core.Entities
{
    public class Cls_TipoCambio_BE
    {
        public DateTime Fecha { get; set; }
        public string Moneda { get; set; }
        public decimal Compra { get; set; }
        public decimal Venta { get; set; }
        public DateTime FechaCrea { get; set; }
        public DateTime FechaModifica { get; set; }
        public string UsuarioCrea { get; set; }
        public string UsuarioModifica { get; set; }
         public string TipoCon { get; set; }
        public string Anio { get; set; }
        public string Mes { get; set; }
    }
}

