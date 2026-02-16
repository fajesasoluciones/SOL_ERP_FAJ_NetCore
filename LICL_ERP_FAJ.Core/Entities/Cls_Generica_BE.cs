using LICL_ERP_FAJ.Core.Common;


namespace LICL_ERP_FAJ.Core.Entities
{
    public class Cls_Generica_BE : Cls_Common_BE
    {
        public string generica { get; set; }
        public string descripcion { get; set; }
        public string glocalizado { get; set; }
        
    }

    public class Cls_SubGenerica_BE : Cls_Common_BE
    {
        public string subgenerica { get; set; }
        public string generica { get; set; }
        public string descripcion { get; set; }
        public string subglocalizado { get; set; }
        public Cls_Generica_BE Generica { get; set; }

    }
    public class Cls_SubGenericaDetalle_BE : Cls_Common_BE
    {
        public string subgenericadetalle { get; set; }
        public string subgenerica { get; set; }
        public Cls_SubGenerica_BE SubGenerica { get; set; }
        public string descripcion { get; set; }
        public string sbglocalizado { get; set; }
    }



}

