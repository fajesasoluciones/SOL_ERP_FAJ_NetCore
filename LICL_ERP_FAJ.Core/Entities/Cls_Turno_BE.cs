using LICL_ERP_FAJ.Core.Common;

namespace LICL_ERP_FAJ.Core.Entities
{
    public class Cls_Turno_BE : Cls_Common_BE
    {
        public string turno { get; set; }
        public string descripcion { get; set; }
        public string tipo { get; set; }
        public string archivoenvio { get; set; }
        public string archivorecepcion { get; set; }
        public string codigocuentabanco { get; set; }
    }
}

