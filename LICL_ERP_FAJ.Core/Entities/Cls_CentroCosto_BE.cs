namespace LICL_ERP_FAJ.Core.Entities
{
    public class Cls_CentroCosto_BE : Cls_Base_BE
    {
        public decimal CodigoCC { get; set; }
        public string CodTipo { get; set; }
        public string Descripcion { get; set; }
        public string DescTipo { get; set; }

        public string DescAbreviada { get; set; }

        public decimal Porcentaje { get; set; }

        public decimal CuentaDebe { get; set; }

        public decimal CuentaHaber { get; set; }
        public string CuentaNatura { get; set; }

        public string CodigoArea { get; set; }

        public string Observacion { get; set; }

        public string FlagUbigeo { get; set; }

        
    }
}

