using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace LICL_ERP_FAJ.Core.Entities
{
    public class Cls_HiPPTODetaMaterial_BE
    {
        public string CodEmpresa { get; set; }
        public string CodUnidadNegocio { get; set; }
        public string NroPPTO { get; set; }
        public string Anio { get; set; }
        public string CodFacultad { get; set; }
        public string CodEscuela { get; set; }
        public string NroMeta { get; set; }
        public int Item { get; set; }
        public int SubItem { get; set; }
        public string CodParametriza { get; set; }
        public string CodProducto { get; set; }
        public string CodUniMed { get; set; }
        public int Cantidad { get; set; }
        public decimal Precio { get; set; }

        private decimal _Total;

        public decimal Total
        {
            get { return Precio * Cantidad; }
        }

        
        public byte CodEstado { get; set; }
        public string UserReg { get; set; }


        public string Producto { get; set; }

        public string Estado { get; set; }
    }
}

