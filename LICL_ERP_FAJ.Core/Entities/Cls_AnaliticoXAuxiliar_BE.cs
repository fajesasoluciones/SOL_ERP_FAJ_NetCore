using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace  LICL_ERP_FAJ_BE.Reporte
{
   public  class Cls_AnaliticoXAuxiliar_BE
    {
       public string CodEmpresa { get; set; }
       public string coduninegocio { get; set; }
       public int anio { get; set; }
       public string Mes{get;set;}
       public int NroComprobante { get; set; }
       public string NroOpeVenta { get; set; }
       public string CodCuenta { get; set; }
       public DateTime FechaComprobante { get; set; }
       public int codSubDiario { get; set; }
       public int CodigoCC { get; set; }
       public decimal TCambio { get; set; }
       public string TipoMoneda { get; set; }
       public string Anexo { get; set; }
       public string NroDocumento { get; set; }
       public DateTime FecDocumento { get; set; }
       public DateTime FecVsnto { get; set; }
       public string Glosa { get; set; }
       public decimal Debe { get; set; }
       public decimal Haber { get; set; }
       
       public decimal SAL_ACTU { get; set; }
       public decimal SaldoAnterior { get; set; }

       public string PD { get; set; }
       public string ND { get; set; }
       public string TD { get; set; }
       public string GLo_DETA { get; set; }
       public string TITULO { get; set; }
       public string Cuenta { get; set; }
       
    }
}

