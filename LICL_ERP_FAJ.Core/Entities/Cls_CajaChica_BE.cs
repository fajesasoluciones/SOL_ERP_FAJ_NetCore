using LICL_ERP_FAJ.Core.Common;
using System;

namespace LICL_ERP_FAJ.Core.Entities
{
    public class Cls_CajaChica_BE:Cls_Common_BE   
    {
        public string idCajachica { get; set; }
        public string Descripcion { get; set; }
        public double importeasignado { get; set; }
        public string idSede { get; set; }
        public string Sede { get; set; }
        public string idArea { get; set; }
        public string Area { get; set; }
        public string idCuentaContable { get; set; }
        public string PlanDeCuenta { get; set; }
        public string idResponsable { get; set; }
        public string Responsable { get; set; }
        public string TipoCaja { get; set; }
        public string TipoCajaDescripcion { get; set; }
        public double MontoMaxComprobante { get; set; }

    }
}

