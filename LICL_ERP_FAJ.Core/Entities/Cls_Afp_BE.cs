using LICL_ERP_FAJ.Core.Common;

namespace LICL_ERP_FAJ.Core.Entities
{
    public class Cls_Afp_BE : Cls_Common_BE
    {
        public string codigoRegimen { get; set; }
        public string descripcion { get; set; }
        public string proveedor { get; set; }
        public string persona { get; set; }
        public string tiporegimen { get; set; }
        public decimal aporteFondo { get; set; }
        public decimal comisionFlujo { get; set; }
        public decimal comisionMixtaAnual { get; set; }
        public decimal primaSeguro { get; set; }
        public string conceptoPlanilla { get; set; }
        public string abreviatura { get; set; }        
    }
}

