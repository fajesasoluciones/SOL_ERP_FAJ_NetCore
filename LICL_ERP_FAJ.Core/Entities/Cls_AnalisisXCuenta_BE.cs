using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;


      namespace LICL_ERP_FAJ.Core.Entities
{
    public class Cls_AnalisisXCuenta_BE
    {
        public string CodEmpresa { get; set; }
        public string coduninegocio { get; set; }
        public int anio { get; set; }
        public string Mes { get; set; }
        public string NroComprobante { get; set; }
        public string NroOpeVenta { get; set; }
        public string CodCuenta { get; set; }

        public string CodCtaComp { get; set; }
        public string Descripcion { get; set; }
        public decimal SaldoAnterior { get; set; }
        public decimal Debe { get; set; }
        public decimal Haber { get; set; }
        public decimal DeudorAct { get; set; }
        public DateTime FechaComprobante { get; set; }
        public DateTime FecDocumento { get; set; }
        public string TipoDocumento { get; set; }
        public string NroDocumento { get; set; }
        public string Glosa { get; set; }
        public string TipoMoneda { get; set; }
        public string TITULO { get; set; }

        public string Cta1  { get; set; }
        public string Cta2 { get; set; }

    }
}

