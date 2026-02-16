using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace LICL_ERP_FAJ.Core.Entities
{
    public class Cls_CuentaDestino_BE
    {
        public string CodigoEmpresa { get; set; }
        public string UnidadNegocio { get; set; }
        public string CodigoCuenta { get; set; }
        public byte Nro { get; set; }
        public string Cuenta_cargo { get; set; }
        public string Cuenta_de_abono { get; set; }
        public decimal Porcentaje { get; set; }
        public bool CodEstado { get; set; }
        public string UsuarioRegistra { get; set; }

    }
}

