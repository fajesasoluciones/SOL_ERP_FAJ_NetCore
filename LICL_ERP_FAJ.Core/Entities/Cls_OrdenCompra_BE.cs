using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace LICL_ERP_FAJ.Core.Entities
{
    public class Cls_OrdenCompra_BE
    {
        public string COTPOOPE { get; set; }
        public string Fila { get; set; }
        public string CodEmpresa { get; set; }
        public string CodUnidadNegocio { get; set; }
        public string NroOrdCompra { get; set; }
        public DateTime FechaOrdCompra { get; set; }
        public DateTime FechaPactEntrega { get; set; }
        public string CodPersona { get; set; }
        public string PROVEEDOR { get; set; }
        public string CodMoneda { get; set; }
        public String CodTipoCambio { get; set; }

        public string DESCMONEDA { get; set; }
        public string CodFormaPago { get; set; }
        public string FORMAPAGO { get; set; }
        public string NroReqArea { get; set; }
        public string AREA { get; set; }
        public decimal Descuento { get; set; }
        public decimal SubTotal { get; set; }
        public decimal MontoIgv { get; set; }
        public decimal MontoPercep { get; set; }
        public decimal ImporteTotal { get; set; }
        public string CodAlmacen { get; set; }
        public string LugarEntrega { get; set; }
        public string FlagExtorno { get; set; }
        public string UsuarioAutorizacion { get; set; }
        public string FechaAutorizacion { get; set; }

        public string FlagTipoPedido { get; set; }
        public string Aduana { get; set; }
        public decimal FracAduanaAplic { get; set; }

        public string CodEstado { get; set; }
        public string Estado { get; set; }
        public string FlagImpresion { get; set; }
        public string Observacion { get; set; }
        public string FlagServicio { get; set; }
        public string CodCondEntrega { get; set; }
        public string CODISIONENTREGA { get; set; }
        public string CodJMFlota { get; set; }
        public string CodJTaller { get; set; }
        public String NroProforma { get; set; }

        public string UsuarioIngreso { get; set; }
        public string FechaIngreso { get; set; }
        public List<Detalle> listDetalle { get; set; }
        public Detalle detalle { get; set; }

        //******************* DATOS . REPORTE ********************
        public byte[] Logo { get; set; }
        public Int32 ItemOCompra { get; set; }
        public String CodProducto { get; set; }
        public String DESCPRODUCTO { get; set; }
        public String CodUnidadMedida { get; set; }
        public String DESCUMEDIDA { get; set; }
        public Decimal CantPedida { get; set; }
        public Decimal PrecioCompra { get; set; }
        public String DTObservacion { get; set; }
        public String NomJTaller { get; set; }
        public String NomJMFlota { get; set; }

        public Decimal Importe { get; set; }
        public Decimal IGV { get; set; }
        public String SWFECHAS { get; set; }
        public DateTime FECHA1 { get; set; }
        public DateTime FECHA2 { get; set; }

        public String RUC { get; set; }
        public String DirecccionProv { get; set; }
        public String contacto { get; set; }
        public String xmlDetOCompra { get; set; }
        public String UserElabora { get; set; }
        public String UserAutoriza { get; set; }
        public String NroOrdenProduccion { get; set; }
        public String NroRequerimiento { get; set; }
        public String NROCentroCosto { get; set; }

        public Cls_OrdenCompra_BE()
        {
            listDetalle = new List<Detalle>();
        }

        /*********************************************************************************************************************
        *
        *  Detalle 
        * 
        * *******************************************************************************************************************/

        public class Detalle
        {
            public Cls_OrdenCompra_BE ent_OrdenCompra { get; set; }
            public Detalle()
            {
                ent_OrdenCompra = new Cls_OrdenCompra_BE();
            }
            public string COTPOOPE { get; set; }
            public Int32 Fila { get; set; }
            public string CodEmpresa { get; set; }
            public string CodUnidadNegocio { get; set; }
            public string NroOrdCompra { get; set; }
            public String xmlDetOCompra { get; set; }

            public string ItemOrdCompra { get; set; }
            public DateTime FechaProgramada { get; set; }
            public string NroRequerimiento { get; set; }
            public string CodProducto { get; set; }
            public string Descripl { get; set; }
            public string InafectoIgv { get; set; }
            public string AfecPercepcion { get; set; }
            public DateTime FechaEntregada { get; set; }
            public DateTime FechaCierre { get; set; }
            public string PrecioCompra { get; set; }
            public string CodUnidadMedida { get; set; }
            public string DesUniMed { get; set; }
            public string NROORDPROD { get; set; }

            public string CantFalt { get; set; }
            public string CantPedida { get; set; }
            public string CantEntregada { get; set; }
            public string Importe { get; set; }
            public string CodEstado { get; set; }
            public string Estado { get; set; }
            public string FlagExtorno { get; set; }
            public string NroReqArea { get; set; }
            public string ItemReq { get; set; }
            public string CodArea { get; set; }
            public string NroOrdenProduccion { get; set; }
            public String Observacion { get; set; }
            public string UsuarioIngreso { get; set; }
            public string CantAntesRecep { get; set; }
            public string CantFaltante { get; set; }

            //---------------
            public string DescripUMKrdexAlmacen { get; set; }
            public string CantUMKrdAlmacen { get; set; }
            public string UMKrdAlmacen { get; set; }
            public String FlagTipoPedido { get; set; }


        }

        public string CodPresupuesto { get; set; }
    }
}

