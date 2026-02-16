using LICL_ERP_FAJ.Core.Common;

namespace LICL_ERP_FAJ.Core.Entities
{
    public class Cls_UnidadMedida_BE : Cls_Common_BE
    {
        public string CodUnidadMedida { get; set; }
        public string CodSunat { get; set; }

        public string Descripcion { get; set; }
    }

    public class Cls_UnidadMedidaSunat_BE
    {
        public string CodSunat { get; set; }
        public string Descripcion { get; set; }
    }
}
