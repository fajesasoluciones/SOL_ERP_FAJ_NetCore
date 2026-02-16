using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace LICL_ERP_FAJ.Core.Entities
{
    public class Cls_CajaBancos_BE
    {
        public string CodEmpresa { get; set; }
        public string CodUnidadNegocio { get; set; }
        //public string CodSubDiario { get; set; }
        public string CABENUM { get; set; }
        public string NUMERO { get; set; }
        public DateTime FECHA { get; set; }
        public string TD { get; set; }
        public string NO_DOC { get; set; }
        public DateTime FECHA_D { get; set; }
        public decimal DEBE { get; set; }
        public decimal HABER { get; set; }
        public string GlOSA { get; set; }
        public string anio { get; set; }
        public string CodMoneda { get; set; }
        public int mes { get; set; }
        public DateTime Fecha_Inicio { get; set; }
        public DateTime Fecha_Fin { get; set; }
        public string BANCO { get; set; }
        public string CTABANCARIA { get; set; }


        public string TipoMoneda  { get; set; }
		public string CodCuenta { get; set; }
        public string TITULO { get; set; }



    }
}

