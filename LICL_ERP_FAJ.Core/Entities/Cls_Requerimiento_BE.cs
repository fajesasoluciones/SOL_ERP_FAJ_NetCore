using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace LICL_ERP_FAJ.Core.Entities
{
    public class Cls_Requerimiento_BE
    {
        public string COTPOOPE { get; set; }
        public string Fila { get; set; }
        public string CodUnidadNegocio { get; set; }
        public string CodEmpresa { get; set; }
        public string CodAreaCC { get; set; }
        public string DESCRIPAREA { get; set; }
        public string NroCentroCosto { get; set; }

        public string NroRequerimiento { get; set; }
        public string CodPresupuesto { get; set; }
        public DateTime FechaSolicitud { get; set; }
        public DateTime FechaRequerida { get; set; }
        public string CodSolicitante { get; set; }
        public string HoraRegistro { get; set; }

        public String Empleado { get; set; }
        public string NroOrdenProduccion { get; set; }
        public string UsuarioAutorizacion { get; set; }
        public DateTime FechaAutorizacion { get; set; }
        public string CodTerminal { get; set; }
        public string Observacion { get; set; }
        public string FlagExtorno { get; set; }
        public string FlagRequim { get; set; }

        public string CodEstado { get; set; }
        public string Estado { get; set; }
        public string UsuarioIngreso { get; set; }
        public string FechaIngreso { get; set; }
        public List<Detalle> listDetalle { get; set; }
        public Detalle detalle { get; set; }
        public Cls_Catalogos_BE catalogos { set; get; }
        public String xmlDETARequerimiento { set; get; }


        //******************* DATOS . REPORTE ********************
        public byte[] Logo { get; set; }
        public Int32 IdItemReq { get; set; }

        public String CodProducto { get; set; }
        public String DescProduct { get; set; }
        public String CodUnMed { get; set; }
        public String DescUMedida { get; set; }
        public Decimal Cantidad { get; set; }
        public String EstadoDT { get; set; }
        public String DescripProducto { get; set; }
        public String NroOrdCompra { get; set; }


        public String SWFECHAS { get; set; }
        public DateTime FECHA1 { get; set; }
        public DateTime FECHA2 { get; set; }

        public Cls_Requerimiento_BE()
        {
            listDetalle = new List<Detalle>();
        }

        /*********************************************************************************************************************
        *
        *  Detalle Requerimientos
        * 
        * *******************************************************************************************************************/

        public class Detalle
        {
            public Cls_Requerimiento_BE ent_Requerimiento { get; set; }
            public Detalle()
            {
                ent_Requerimiento = new Cls_Requerimiento_BE();
            }
            public string COTPOOPE { get; set; }
            public string Fila { get; set; }
            public string CodEmpresa { get; set; }
            public string CodUnidadNegocio { get; set; }
            public string CodAreaCC { get; set; }
            public String DescArea { get; set; }
            public string NroRequerimiento { get; set; }
            public string CodSolicitante { get; set; }
            public String Empleado { get; set; }
            public Int32 IdItemReq { get; set; }
            public string CodProducto { get; set; }
            public string NewCodProducto { get; set; }
            public string DescripProducto { get; set; }
            public DateTime FechaRequerida { get; set; }
            public DateTime FechaEntrega { get; set; }
            public DateTime FechaCierre { get; set; }
            public string CodCentroCosto { get; set; }
            public string CodUnMed { get; set; }
            public string DISCUMT { get; set; }
            public decimal Cantidad { get; set; }
            public decimal CantAprobada { get; set; }
            public decimal CantFaltante { get; set; }
            public string Glosa { get; set; }
            public string FlagExtorno { get; set; }
            public string CodEstado { get; set; }
            public string Estado { get; set; }
            public bool FlagFact { get; set; }
            public string UsuarioIngreso { get; set; }
            public string FechaIngreso { get; set; }
            public string CantRequeri { get; set; }
            public String OCOMPRA { get; set; }
            public String NroOrdenProduccion { get; set; }

            public String PrecioCompra { get; set; }
            public Decimal StockActual { get; set; }

            public Decimal CantAntesRecep { get; set; }
            public Decimal CantFaltEntreg { get; set; }
            public String FlagEstado { get; set; }


            public string CodPresupuesto { get; set; }
        }


    }
}

