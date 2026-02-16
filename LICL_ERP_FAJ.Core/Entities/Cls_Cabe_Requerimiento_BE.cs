using LICL_ERP_FAJ.Core.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LICL_ERP_FAJ.Core.Entities
{
    public class Cls_Cabe_Requerimiento_BE : Cls_Common_BE
    {
        public string NroRequerimiento { get; set; }
        public Cls_Trabajador_BE SolicitanteModel { get; set; }
        public string FechaSolicitud { get; set; }
        public string FechaRequerida { get; set; }
        public string CodArea { get; set; }
        public string NroCentroCosto { get; set; }
        public Cls_Estructura_BE CentroCostoModel { get; set; }
        public string CodPresupuesto { get; set; }
        public string NroOrdenProduccion { get; set; }
        public string UsuarioAutorizacion { get; set; }
        public string FechaAutorizacion { get; set; }
        public string FlagRequim { get; set; }
        public string CodTerminal { get; set; }
        public string Observacion { get; set; }
        public string FlagExtorno { get; set; }
        public string CodEstado { get; set; }
        public List<Cls_Deta_Requerimiento_BE> listaDetalle { get; set; }


    }

    public class Cls_Deta_Requerimiento_BE : Cls_Common_BE
    {
        public string NroRequerimiento { get; set; }
        public string CodProducto { get; set; }
        public string DescripProducto { get; set; }
        public string FechaRequerida { get; set; }
        public string FechaEntrega { get; set; }
        public string FechaCierre { get; set; }
        public string CodUnidadMedida { get; set; }
        public double Cantidad { get; set; }
        public double CantAprobada { get; set; }
        public double CantFaltante { get; set; }
        public string CodEstado { get; set; }
        public string FlagExtorno { get; set; }
        public string FlagFactura { get; set; }
        public string FlagRecepcion { get; set; }
        public Cls_UnidadMedida_BE UnidadMedidaModel { get; set; }


    }

}

