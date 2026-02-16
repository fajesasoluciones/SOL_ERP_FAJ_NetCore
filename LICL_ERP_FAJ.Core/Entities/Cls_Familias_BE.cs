using LICL_ERP_FAJ.Core.Common;
using System;

namespace LICL_ERP_FAJ.Core.Entities
{
    public class Cls_Familias_BE : Cls_Common_BE
    {
        public string CodFamilia { get; set; }
        public string Especifica { get; set; }
        public string Descripcion { get; set; }
        public string CuentaGastos { get; set; }
        public string CuentaConsumo { get; set; }
        public string CuentaGastosVentas { get; set; }
        public string CuentaProvision { get; set; }
        public string CuentaRevaluacion { get; set; }
        public string CuentaEnajenacion { get; set; }
        public string CuentaRevalEnajenacion { get; set; }
        public string CuentaEntregaEnajenacion { get; set; }
        public string CuentaEntregaRevalEnajenacion { get; set; }
        public double DepreciacionAnual { get; set; }
        public double DepreciacionAnualReval { get; set; }
        public string CuentaTransitoSuministro { get; set; }
        public string CuentaTransitoActivo { get; set; }
        public string CuentaOrdenDebe { get; set; }
        public string CuentaOrdenHaber { get; set; }
        public string Clinica { get; set; }        
        public string CodOriginal { get; set; }
        public Cls_Especifica_BE Especifica_BE { get; set; }

    }
}

