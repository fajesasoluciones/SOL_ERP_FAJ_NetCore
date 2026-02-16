using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace LICL_ERP_FAJ.Core.Entities
{
    public class Cls_Cotizacion_BE
    {
        public string COTPOOPE { get; set; }
        public string Fila { get; set; }
        public string CodEmpresa { get; set; }
        public string CodUnidadNegocio { get; set; }
        public string CodTerminal { get; set; }
        public string CodDocumento { get; set; }
        public string NroPedidoCliente { get; set; }
        public String NroOCompraCliente { get; set; }
        public string NroCotizacion { get; set; }
        public string TipoCotizacion { get; set; }

        public string CodigoPersona { get; set; }
        public String DescCliente { get; set; }
        public String Contacto { get; set; }
        public String Adjuntos { get; set; }
        /// <summary>
        /// Telefono del Cliente
        /// </summary>
        public String Telefono { get; set; }
        /// <summary>
        /// Email del Cliente
        /// </summary>
        public String Email { get; set; }
        public String CodTipoCambio { get; set; }

        public DateTime FechaCotizacion { get; set; }
        public string CodigoFormaPago { get; set; }
        public String FormaPago { get; set; }
        public string CodMoneda { get; set; }
        public String Moneda { get; set; }
        public string ModoEnvioOferta { get; set; }
        public string TiempoEntrega { get; set; }
        public DateTime FechaProgEntrega { get; set; }
        public DateTime FechaVencimiento { get; set; }
        public string FlagFabrica { get; set; }
        public Decimal MontoDetraccion { get; set; }
        public Decimal MontoSubTotal { get; set; }
        public Decimal MontoDescuento { get; set; }
        public Decimal MontoImpuesto { get; set; }
        public Decimal MontoISC { get; set; }
        public Decimal MontoPercepcion { get; set; }
        /// <summary>
        /// Sumatoria del porcentaje del descuento de los Items
        /// </summary>
        public Decimal PorcentajeDescuento { get; set; }
        public Decimal MontoTotal { get; set; }
        public string UserCotEncargado { get; set; }
        public string Observacion { get; set; }
        public string FlagExtorno { get; set; }
        public string CodEstado { get; set; }
        public string DescEstado { get; set; }
        public string UserReg { get; set; }
        public string FechReg { get; set; }
        public List<Detalle> listDetalle { get; set; }
        public Detalle detalle { get; set; }


        //  ******* DATOS PARA REPORTE
        public byte[] Logo { get; set; }
        public Int32 Item { get; set; }
        public Decimal Cantidad { get; set; }
        /// <summary>
        /// Cantidad por Empaque es un campo del Catalogo.
        /// </summary>
        public int CantEmpaque { get; set; }

        public int CantCajas
        {
            get { return (CantEmpaque == 0 ? 0 : (int)Cantidad / CantEmpaque); }
        }

        public int Unidades
        {
            get { return Convert.ToInt32(Cantidad - CantEmpaque * CantCajas); }
        }

        public string CodProducto { get; set; }
        public string DescProduct { get; set; }
        public string CodUnidadMedida { get; set; }
        public string DescUMediad { get; set; }
        public Decimal Precio { get; set; }

        public Decimal CostoFOB { get; set; }
        
        /// <summary>
        /// Poncentaje de Descuento del Detalle
        /// </summary>
        public Decimal PorcentajeDsto { get; set; }
        public Decimal Importe { get; set; }
        public String Glosa { get; set; }

        public String Telefono2 { get; set; }
        public String Nextel { get; set; }

        /// <summary>
        /// Celular del Cliente
        /// </summary>
        public String Celular { get; set; }

        public Cls_Cotizacion_BE()
        {
            listDetalle = new List<Detalle>();
        }

        /*********************************************************************************************************************
        *
        *  Detalle Cotización
        * 
        * *******************************************************************************************************************/

        public class Detalle
        {
            public Cls_Cotizacion_BE ent_Cotizacion { get; set; }
            public Detalle()
            {
                ent_Cotizacion = new Cls_Cotizacion_BE();
            }

            public string COTPOOPE { get; set; }
            public Int32 Fila { get; set; }
            public string CodEmpresa { get; set; }
            public string CodUnidadNegocio { get; set; }

            public string CodDocumento { get; set; }
            public string NroCotizacion { get; set; }
            public Int32 Item { get; set; }
            public string CodProducto { get; set; }
            public string DescProduct { get; set; }
            public string CodProductoCliente { get; set; }
            public Decimal Cantidad { get; set; }
            public Decimal CantFaltante { get; set; }
            public Decimal CantEntregada { get; set; }

            public Decimal Precio { get; set; }
            public Decimal Importe { get; set; }
            public string CodUnidadMedida { get; set; }
            public string DescUMediad { get; set; }
            public Decimal PorcentajeDsto { get; set; }
            public DateTime FechaSolicitada { get; set; }
            public bool FlagBonificacion { get; set; }
            public string Glosa { get; set; }
            public string CodEstado { get; set; }
            public bool FlagExtorno { get; set; }
            public DateTime FechaVigencia { get; set; }
            public bool FlagFabricacion { get; set; }
            public bool FlagDetraccion { get; set; }
            public bool FlagAfectoIgv { get; set; }
            public DateTime FechAutorizacion { get; set; }
            public string UserAutorizacion { get; set; }
            public string UserReg { get; set; }
            public string FechReg { get; set; }
            public string UserMod { get; set; }
            public string FechMod { get; set; }
            public String xmlDetaCotizacion { get; set; }

            //******
            public String CodAlmacen { get; set; }
            public Decimal Stock { get; set; }
        }


        public Int16 ValidesOferta { get; set; }

        public string DesModoEnvioOferta { get; set; }

        public string CelularContacto { get; set; }

        /// <summary>
        /// Direccion del Cliente
        /// </summary>
        public string Direccion { get; set; }

        public bool SeparaStock { get; set; }
    }
}

