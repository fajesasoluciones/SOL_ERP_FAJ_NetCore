using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
namespace LICL_ERP_FAJ.Core.Entities
{
	public class Cls_DetaCuentaCompra_BE
	{
		public string CodEmpresa { get; set; }
		public string CodUnidadNegocio { get; set; }
		public string CodInterno { get; set; }
        public string CodigoCuenta { get; set; }
        public string Cuenta { get; set; }
        public byte ID { get; set; }
		public string CodigoCC { get; set; }
		public string CodLocal { get; set; }
		public decimal Importe { get; set; }

	}
}

