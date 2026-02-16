using LICL_ERP_FAJ.Core.Common;

namespace LICL_ERP_FAJ.Core.Entities
{
    public class Cls_AperturaPresupuestal_BE : Cls_Common_BE
    {
        public Cls_Anio_BE anio { get; set; }
        public string planestrategico { get; set; }
        public string estado { get; set; }
    }
}

