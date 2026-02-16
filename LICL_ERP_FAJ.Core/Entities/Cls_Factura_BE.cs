using System;
using System.Collections.Generic;


namespace LICL_ERP_FAJ.Core.Entities
{
    public class Cls_Factura_BE
    {
        public string COTPOOPE { get; set; }
        public string Fila { get; set; }
        public string SWFECHAS { get; set; }
        public string CodEmpresa { get; set; }
        public string CodUnidadNegocio { get; set; }
        public string CodTerminal { get; set; }
        public string CodDocumento { get; set; }

        public string SerieDocumento { get; set; }
        /// <summary>
        /// Aqui se guarda la Serie concatenada con el Numero
        /// </summary>
        public string NroFactura { get; set; }

        /// <summary>
        /// Aqui se guarda solo el Numero Correlativo
        /// </summary>
        public string NroDocumento { get; set; }

        /// <summary>
        /// Aqui se Guarda el Tipo de CE segun SUNAT.
        /// </summary>
        public string TIPDOC { get; set; }
        
        public string CodigoTipoDocumento { get; set; }
        
        
        public DateTime FechEmision { get; set; }
        public DateTime FECHA1 { get; set; }
        public DateTime FECHA2 { get; set; }

        public string CodTipDocPerso { get; set; }
        public string Periodo { get; set; }
        public string Mes { get; set; }
        public decimal Cantidad { get; set; }
        
        public string CodPersona { get; set; }
        public string DescCliente { get; set; }
        public string CodFormaPago { get; set; }
        public string FormaPago { get; set; }
        public string CodMoneda { get; set; }
        public string Moneda { get; set; }
        public string NroPlaca { get; set; }
        public string CodVehiculo { get; set; }
        public string CodMarca { get; set; }
        public string CodModelo { get; set; }
        
        public string Conductor { get; set; }
        public decimal MontoTotal { get; set; }
        public decimal SubMonto { get; set; }

        public decimal MontoIGV { get; set; }
        public decimal ImporteTotInacfecta { get; set; }
        public decimal DesctoFinal { get; set; }
        public string NroInicio { get; set; }
        public string NroFin { get; set; }
        public decimal MontoDescuento { get; set; }
        public decimal MontoPercepcion { get; set; }
        public string FlagIGV { get; set; }
        public string FlagImpresion { get; set; }
        public DateTime FechCancelacion { get; set; }
        public string CodVendedor { get; set; }
        public decimal TipoCambio { get; set; }
        public string NroPedido { get; set; }
        public string NroOrdenCompra { get; set; }
        public string NroCotizacion { get; set; }
        public string NroOrdenFabricacion { get; set; }
        public string NroGRemision { get; set; }
        public DateTime FechVencimiento { get; set; }

        public string Cuenta70 { get; set; }
        public string Cuenta12 { get; set; }
        public string CodLibCorrel { get; set; }

        public string CodEstado { get; set; }
        public string Estado { get; set; }

        public string FlagExtorno { get; set; }
        public string UserReg { get; set; }
        public string Anio { get; set; }

        // ---- DOCUMETOS DE REFERENCIA
        public DateTime FECDOCREF { get; set; }
        public string TIPDOCREF { get; set; }
        public string SERDOCREF { get; set; }
        public string NRODOCREF { get; set; }
        public decimal PROC_IGV { get; set; }

        //para saber si esta chekeado en el formulario canje de factura
        public bool chekeado { get; set; }

        //----------
        public decimal VAL_FAC_EXP { get; set; }
        public decimal EXONERADA { get; set; }
        public decimal INAFECTA { get; set; }
        public decimal ISC { get; set; }
        public decimal OTROS_TRIBUTOS { get; set; }

        public List<Detalle> listDetalle { get; set; }

        public Cls_Factura_BE()
        {
            listDetalle = new List<Detalle>();
        }

        public class Detalle
        {
            public Cls_Factura_BE ent_Factura { get; set; }
            public Detalle()
            {
                ent_Factura = new Cls_Factura_BE();
            }

            public string COTPOOPE { get; set; }
            public Int32 Fila { get; set; }
            public string CodEmpresa { get; set; }
            public string CodUnidadNegocio { get; set; }

            public string CodTerminal { get; set; }
            public string CodDocumento { get; set; }
            public string NroFactura { get; set; }
            public Int32 Item { get; set; }
            public string CodProducto { get; set; }
            public string DescProduct { get; set; }
            public string CodProductCliente { get; set; }
            public string CodUnidadMedida { get; set; }
            public string DescUMediad { get; set; }

            public Decimal CantFaltante { get; set; }
            public Decimal CantEntregada { get; set; }
            public Int32 Hora { get; set; }
            public Int32 Minuto { get; set; }
            public Decimal Cantidad { get; set; }

            public Decimal Precio { get; set; }

            /// <summary>
            /// Valor de Venta Bruto (Cantidad x Precio). Si hay descuento se le aplica a este.
            /// </summary>
            public Decimal ValorBruto { get; set; }
            /// <summary>
            /// Valor de Venta Item (Cantidad x Precio - Descuento)
            /// </summary>
            public Decimal ValorVentaItem { get; set; }

            public Decimal OrgiPrecio { get; set; }

            /// <summary>
            /// Este campo Incluye el IGV
            /// </summary>
            public Decimal Importe { get; set; }
            public Decimal MontoIgv { get; set; }
            public Decimal Descuento { get; set; }
            public Decimal PorcGanancia { get; set; }
            public string Serie { get; set; }
            public string Lote { get; set; }
            public string NroGRemision { get; set; }
            public string FlagAfectoIGV { get; set; }
            public string NroPedido { get; set; }
            public string NroOrdenCompra { get; set; }
            public string NroCotizacion { get; set; }
            public string NroOrdenProduccion { get; set; }
            public string FlagExtorno { get; set; }
            public String Flag { get; set; }
            public string CodEstado { get; set; }
            public string UserReg { get; set; }
            public String xmlDETAFactura { get; set; }



            public string idUM { get; set; }

            public decimal PesoUnitario { get; set; }
        }

        public string Glosa { get; set; }

        public string Referencia { get; set; }

        public string xmlDETAFactura { get; set; }

        public string DetaRegComprobantes { get; set; }

        public decimal TotalDetalle { get; set; }

        public string FlagEstDTRegComp { get; set; }
        public int Item { get; set; }

        public string Contacto { get; set; }

        public string Direccion { get; set; }


        /// <summary>
        /// Ubigeo del Cliente
        /// </summary>
        public string CodigoUbigeo { get; set; }
        
        public string Telefono { get; set; }

        public string Marca { get; set; }

        public string Modelo { get; set; }

        public decimal TotalBruto { get; set; }

        public decimal Total { get; set; }

        public int Minuto { get; set; }

        public string CodProducto { get; set; }

        public string DescProduct { get; set; }

        public string CodUnidadMedida { get; set; }

        public string DescUMediad { get; set; }

        public string Flag { get; set; }

        public string DsecFlag { get; set; }

        public decimal Descuento { get; set; }
        public decimal Importe { get; set; }
        public decimal Precio { get; set; }
        public string wIIDescuento { get; set; }
        public string wIIPrecio { get; set; }
        public string wIIImporte { get; set; }
        public string SerieComprobante { get; set; }
        /// <summary>
        /// Se guarda el Numero de Comprobante completo (F001-1, B001-1) para el XML
        /// </summary>
        public string NroComprobante { get; set; }
        public string Archivo { get; set; }
        public string NomArchivo { get; set; }


        public string CodAlmacen { get; set; }

        public int CantidadItems { get; set; }

        public string MontoLetras { get; set; }

        public string IdCorrelativoComunicacionBaja { get; set; }

        public bool EnviadoSUNAT { get; set; }

        public byte[] QRCodeByte { get; set; }
        
    }
}

