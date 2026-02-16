using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace LICL_ERP_FAJ.Core.Entities
{
    public class Cls_GGPP_Naturaleza_Funcion_BE
    {
        public string CodEmpresa { get; set; }
        public string CodUnidadNegocio { get; set; }
        public string CodMoneda { get; set; }

        public int Digitos { get; set; }
        public string Anio { get; set; }
        public int Mes { get; set; }
        
        public string CodCta2Dig   { get; set; }
		public string CodCuenta   { get; set; }
        public string Descripcion { get; set; }

		public decimal SAL_DEBE   { get; set; }
		public decimal SAL_HABER   { get; set; }
		public decimal ACUM_DEBE   { get; set; }
		public decimal ACUM_HABER  { get; set; }

        public string TITULO { get; set; }

    }
}

