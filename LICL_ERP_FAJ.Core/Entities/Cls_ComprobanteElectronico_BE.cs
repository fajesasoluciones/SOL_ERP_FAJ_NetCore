using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace LICL_ERP_FAJ.Core.Entities
{
    public class Cls_ComprobanteElectronico_BE
    {
        public string CodEmpresa { get; set; }
        public string CodUniNegocio { get; set; }

        public double NroOpeVenta { get; set; }

        public string FecInicio { get; set; }
        public string FecFin { get; set; }
        public string FecPago { get; set; }

        public string CodDocumento { get; set; }
        public string SerieDocumento { get; set; }
        public string NroDocumento { get; set; }
        public string TipoComprobante { get; set; }
        public string DescTipoComprobante { get; set; }
        public string IdComprobante { get; set; }
        public string FlagTipoComprobante { get; set; }
        
        public string NroComprobante { get; set; }
        public string SerieComprobante { get; set; }

        public string CodTerminal { get; set; }
        public string TIPDOC { get; set; }
        public string NroFactura { get; set; }
        public string CodigoTipoDocumento { get; set; }


        public DateTime FechEmision { get; set; }

    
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

        public string CodAlmacen { get; set; }

        public string NroComprobanteCompleto { get; set; }



        public string RucCliente { get; set; }
        public string RazonSocialCliente { get; set; }
        public string CodigoTipoDocumentoCliente { get; set; }
        public string NroDocumentoCliente { get; set; }
        public string NombreCompletoCliente { get; set; }
        public string DireccionFacturacion { get; set; }

        public string CodAlumno { get; set; }
        public string NombreCompletoAlumno { get; set; }

        public string CodComprobante { get; set; }

        public string MontoLetras { get; set; }


        public string Cajero { get; set; }

        public Decimal TotalInafecta { get; set; }
        public Decimal TotalExonerada { get; set; }
        public Decimal TotalGravada { get; set; }
        public Decimal TotalGratuito { get; set; }

        public string IDNroComprobante { get; set; }
        public string QRCode { get; set; }
        public byte[] QRCodeByte { get; set; }


        /*Inicio - Datos Emisor*/
        public string NumeroRuc { get; set; }
        public string NombreLargo { get; set; }
        public string NombreCorto { get; set; }
        public string Direccion { get; set; }
        public string SubDivisionCiudad { get; set; }
        public string DireccionCompleta { get; set; }
        public string CodUbigeo { get; set; }
        /*Fin - Datos Emisor*/

        /*Fecha de Vencimiento*/
        public string FlagFecDue { get; set; }
        public DateTime FecDue { get; set; }

        public string TipoComprobanteSunat { get; set; }
        public string TipoMonedaSunat { get; set; }
        public int CantidadItems { get; set; }

        /*Datos para Entrega de Bienes*/
        public string FlagEntregaBienes { get; set; }
        public string DireccionEntrega { get; set; }
        public string NombreProvinciaEntrega { get; set; }
        public string NombreDepartamentoEntrega { get; set; }
        public string CodUbigeoDistritoEntrega { get; set; }
        public string NombreDistritoEntrega { get; set; }
        public string PaisEntregaEntrega { get; set; }

        public string FlagDescuentoGlobal { get; set; }
        public string ChargeIndicatorGlobal { get; set; }
        public string AllowanceChargeReasonCodeGlobal { get; set; }
        public string MultiplierFactorNumericGlobal { get; set; }
        public string AmountGlobal { get; set; }
        public string BaseAmountGlobal { get; set; }

        /*Detalle Comprobante*/
        public string CodProducto { get; set; }
        public string DescProduct { get; set; }

        public string TipoAfectoIgv { get; set; }
        public string TipoAfectoIGVSunat { get; set; }
        public Decimal PrecioUnitario { get; set; }
        public Decimal ValorUnitarioItem { get; set; }
        public Decimal ValorBrutoItem { get; set; }

        public Decimal ValorVentaItem { get; set; }
        public Decimal IGVItem { get; set; }

        public Decimal ValorBrutoItemTotal { get; set; }
        public Decimal DescuentoItemTotal { get; set; }
        public Decimal ValorVentaItemTotal { get; set; }
        public Decimal IGVItemTotal { get; set; }
        public Decimal ImporteVentaTotal { get; set; }

        public string TipoUnidad { get; set; }
        public string TipoUnidadSunat { get; set; }

        public string FlagDescuentoItem { get; set; }
        public string CodigoDescuentoRazon { get; set; }
        public decimal PorcentajeDescuentoItem { get; set; }
        public decimal MontoDescuentosItem { get; set; }
        public decimal MontoBaseDescuentoItem { get; set; }

        public string FlagCargoItem { get; set; }
        public string CodigoCargoRazon { get; set; }
        public decimal PorcentajeCargoItem { get; set; }
        public decimal MontoCargoItem { get; set; }
        public decimal MontoBaseCargoItem { get; set; }

        public string IDTaxCategory { get; set; }
        public string IDTaxScheme { get; set; }
        public string NameTaxScheme { get; set; }
        public string TaxTypeCodeTaxScheme { get; set; }
        public string IDAdditionalMonetaryTotal { get; set; }

        public string TipoBusca { get; set; }
        public string ParamBusca { get; set; }
        public string TipoCon { get; set; }

        public string TipoComprobanteE { get; set; }
        public string NroComprobanteE { get; set; }
        public string NomArchivo { get; set; }
        public string ContenidoArchivo { get; set; }
        public string CodigoQR { get; set; }
        public string UsrRegistra { get; set; }
        public string TipoDocElectronico { get; set; }

        public string MedioPago { get; set; }
        public string HoraEmision { get; set; }

        public string CodEscuela { get; set; }
        public string Escuela { get; set; }

        public string NroComprobanteDel { get; set; }
        public string NroComprobanteAl { get; set; }

        /*Archivo CDR - XML Sunat*/
        public decimal IDEnvioSunat { get; set; }
        public string FecEnvioSunat { get; set; }
        public string FecRespuestaSunat { get; set; }
        public int CodRespuestaSunat { get; set; }
        public string DescRespuestaSunat { get; set; }
        public string MensajesRespuestaSunat { get; set; }

        /*Nota de Credito*/
        public string NroComprobanteAfectado { get; set; }
        public string TipoComprobanteAfectado { get; set; }
        public string NroComprobanteAfectadoSunat { get; set; }
        public string TipoComprobanteAfectadoSunat { get; set; }
        public DateTime FechEmisionAfectado { get; set; }
        public string TipoNotaCredito { get; set; }
        public string DescTipoNotaCredito { get; set; }

        public string NomUnidadNegocio { get; set; }
        public string NumeroRucUnidadNegocio { get; set; }
        public string DireccionCompletaUnidadNegocio { get; set; }
        public string TelefonoUnidadNegocio { get; set; }
        public string UbigeoCompletoUnidadNegocio { get; set; }
        public string DatosCompletosUnidadNegocio { get; set; }


        public string DiscrepancyResponseReferenceID { get; set; }
        public string DiscrepancyResponseCode { get; set; }
        public string DiscrepancyResponseDescription { get; set; }

        public string ConditionCode { get; set; }
        public string DescConditionCode { get; set; }

        /*ComunicacionBaja*/
        public string IdCorrelativoComunicacionBaja { get; set; }
        public string FecGeneracionComunicacionBaja { get; set; }

        public string XMLComprobantes { get; set; }

        /*Resumen diario*/
        public string IdCorrelativoResumen { get; set; }
        public string FecGeneracionResumen { get; set; }



        /*Detalle ComprobantePago - Electronico*/
        public decimal CantidadLinea { get; set; }
        public string UnidadMedidaLinea { get; set; }
        public string ConceptoLinea { get; set; }
        public decimal MontoBaseLinea { get; set; }
        public decimal DescuentoLinea { get; set; }
        public decimal MoraLinea { get; set; }
        public decimal MontoTotalLinea { get; set; }
    }
    public class RptSunat_BE
    {
        /*Valores de Respuesta - del Archivo CDR Sunat*/
        public string Des { get; set; }
        public string Val { get; set; }
    }
    public class ComunicacionBaja_BE
    {
        public int IdComprobanteBaja { get; set; }
        public string TipoComprobanteBaja { get; set; }
        public string NroComprobanteBaja { get; set; }
        public string SerieComprobanteBaja { get; set; }
        public string MotivoComprobanteBaja { get; set; }
        public string NroComprobanteCompletoBaja { get; set; }
    }
}

