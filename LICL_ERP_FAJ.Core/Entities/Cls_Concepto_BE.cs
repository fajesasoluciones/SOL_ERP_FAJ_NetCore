using LICL_ERP_FAJ.Core.Common;
using System.Text.RegularExpressions;

namespace LICL_ERP_FAJ.Core.Entities
{
    public class Cls_Concepto_BE : Cls_Common_BE
    {
        public string concepto { get; set; }
        public string categoria { get; set; }
        public Cls_ConceptoCategoria_BE conceptoCategoria_BE { get; set; }
        public string tipoestructura { get; set; }
        public string especifica { get; set; }
        public Cls_Especifica_BE especifica_BE { get; set; }
        public string referencia { get; set; }
        public string descripcioncorta { get; set; }
        public string descripcioncompleta { get; set; }
        public string descripcionbanco { get; set; }
        public decimal importe { get; set; }
        public string permitirpagosacuenta { get; set; }
        public string conigv { get; set; }
        public string activoparacaja { get; set; }
        public string esprogramable { get; set; }
        public string espagableenbanco { get; set; }
        public string cuentaventasdebe { get; set; }
        public string cuentaventashaber { get; set; }
        public string cuentacobranzadudosadebe { get; set; }
        public string cuentacobranzadudosahaber { get; set; }
        public string cuentacastigocobranzadudosadebe { get; set; }
        public string cuentacastigocobranzadudosahaber { get; set; }
        public string cuentaordendebe { get; set; }
        public string cuentaordenhaber { get; set; }
        public string cuentarecuperacionincobrable { get; set; }
        public string cuentadescuentos { get; set; }
        public string cuentafondogarantia { get; set; }
        public string provisionable { get; set; }
        public string penalidad { get; set; }
        public string temporal { get; set; }
        public string aplicadescuento { get; set; }
        public string aplicafondogarantia { get; set; }
        public string aplicacobranzadudosa { get; set; }
        public string sededestino { get; set; }
        public string estructuradestino { get; set; }
        public string codigosunat { get; set; }

    }

    public class Cls_ConceptoCategoria_BE : Cls_Common_BE
    {
        public string categoria { get; set; }
        public string descripcion { get; set; }
        public string sede { get; set; }
        public string estructura { get; set; }
        public string establecimiento { get; set; }
        public string venta { get; set; }

    }

    public class Cls_ConceptoGrupo_BE : Cls_Common_BE
    {
        public string grupo { get; set; }
        public string descripcion { get; set; }
        
    }

    public class Cls_ConceptoGrupoDetalle_BE : Cls_Common_BE
    {
        public string grupo { get; set; }
        public string concepto { get; set; }
        public Cls_Concepto_BE Concepto_BE { get; set; }

    }

}

