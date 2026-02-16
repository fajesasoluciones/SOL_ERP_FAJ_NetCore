using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace LICL_ERP_FAJ.Core.Entities
{
    public class Cls_Terminal_BE
    {
        public string COTPOOPE { get; set; }
        public Int32 Fila { get; set; }
        public string CodEmpresa { get; set; }
        public string CodUnidadNegocio { get; set; }
        public string CodAlmacen { get; set; }
        public string CodTerminal { get; set; }
        public string DescripCorta { get; set; }
        public string DescripLarga { get; set; }
        public string NombrePC { get; set; }
        public string NumeroIP { get; set; }
        public string FlagExtorno { get; set; }
        public string CodEstado { get; set; }
        public string DescripEstado { get; set; }
        public string UserReg { get; set; }
    }
}

