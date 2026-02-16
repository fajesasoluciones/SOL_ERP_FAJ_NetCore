
using LICL_ERP_FAJ.Core.Common;

namespace LICL_ERP_FAJ.Core.Entities
{
    public class Cls_Caja_BE : Cls_Common_BE
    {
        public string Caja { get; set; }                // varchar(24) NOT NULL (PK)
        public string Descripcion { get; set; }         // varchar(250) NULL
        public string Sede { get; set; }                // varchar(8) NULL
        public string Establecimiento { get; set; }     // varchar(160) NULL
        
    }
}

