using System;
using System.Collections.Generic;

namespace LICL_ERP_FAJ.Core.Entities
{
    public class Cls_RegCompras_BE : Cls_Base_BE
    {

        public string DetaRegComprobantes { get; set; }
        public bool chekeado { get; set; }
        public string CodInterno { get; set; }
        public string CodPersona { get; set; }
        public string CodFormaPago { get; set; }
        public string Proveedor { get; set; }
        public string NroDocProv { get; set; }

        public string CodDocumento { get; set; }
        public string SerDocumento { get; set; }
        public string NroDocumento { get; set; }
        public string CodigoTipoDocumento { get; set; }
        
        public string Sucursal { get; set; }
        public string CodAlmacen { get; set; }
        public string CodSubAlmac { get; set; }
        public DateTime FecRegistro { get; set; }
        public DateTime FecEmision { get; set; }
        public DateTime FecVcto { get; set; }
        public string Periodo { get; set; }
        public string Mes { get; set; }
        public string IdentCOU { get; set; }
        public string CodLibCorrel { get; set; }

        public string NroComprobante { get; set; }
        public string NroOrdCompra { get; set; }
        public string DiaVCto { get; set; }
        public int DiaVencidos { get; set; }

        public string CodTipConv { get; set; }
        public decimal TCambio { get; set; }
        public string FecDocReferen001 { get; set; }
        public string CodMoneda { get; set; }
        public string Moneda { get; set; }

        public string FlagDetraccion { get; set; }
        public string CodBienServ { get; set; }
        public string NroDetraccion { get; set; }
        public DateTime FecDetraccion { get; set; }
        public decimal ImportDetracc { get; set; }
        public string TipDocReferen { get; set; }
        public string SerDocReferen { get; set; }
        public string NroDocReferen { get; set; }
        public decimal IGV { get; set; }
        public DateTime FecDocReferen { get; set; }
        public decimal TotSolDocFic { get; set; }
        public decimal TotDolDocFic { get; set; }
        public decimal SolInafecto { get; set; }
        public decimal SolAfecto { get; set; }
        public decimal SolAjuste { get; set; }
        public decimal SolIGV { get; set; }
        public decimal SolRegulaIVG { get; set; }
        public decimal SolTotal { get; set; }
        public decimal DolInafecto { get; set; }
        public decimal DolAfecto { get; set; }
        public decimal DolAjuste { get; set; }
        public decimal DolIGV { get; set; }
        public decimal DolRegulaIVG { get; set; }
        public decimal IGV1 { get; set; }

        
        public decimal DolTotal { get; set; }
        
        public decimal SolTotAfecto { get; set; }
        public decimal TotBaseImponible { get; set; }
        
        public decimal SolTotInafecto { get; set; }
        public decimal SolTotIGV { get; set; }
        public decimal SolTotPercepcion { get; set; }
        public decimal SolTotalDoc { get; set; }
        public int NumCaracteres { get; set; }
        
        public decimal DolTotAfecto { get; set; }
        public decimal DolTotInafecto { get; set; }
        public decimal DolTotIGV { get; set; }
        public decimal DolTotPercepcion { get; set; }
        public decimal DolTotalDoc { get; set; }

        public string NroOrdTrabajo { get; set; }
        public string SerieDocumento { get; set; }
        
        public string SWFECHAS { get; set; }
        public DateTime FECHA1 { get; set; }
        public DateTime FECHA2 { get; set; }
        public string Anio { get; set; }

        public List<Deta_RegCompras> listDeta_RegCompras { get; set; }
        public List<Deta_RegCParIng> listDeta_RegCParIng { get; set; }
        public Deta_RegCompras deta_RegCompras { get; set; }
        public Deta_RegCParIng deta_RegCParIng { get; set; }

        public string NROPLACA { get; set; }
        public string MODVEHIC { get; set; }

        public Cls_RegCompras_BE()
        {
            listDeta_RegCompras = new List<Deta_RegCompras>();
            listDeta_RegCParIng = new List<Deta_RegCParIng>();
        }

        /*********************************************************************************************************************
        *  DETALLE DE REGISTRO DE COMPRAS 
        * *******************************************************************************************************************/

        public class Deta_RegCompras
        {
            public Cls_RegCompras_BE ent_RegCompras { get; set; }
            public Deta_RegCompras()
            {
                ent_RegCompras = new Cls_RegCompras_BE();
            }
            public string COTPOOPE { get; set; }
            public int Fila { get; set; }
            public string CodEmpresa { get; set; }
            public string CodUnidadNegocio { get; set; }

            public string CodInterno { get; set; }
            public string Periodo { get; set; }
            public string IdentCOU { get; set; }
            public string CodLibCorrel { get; set; }
            public string CodDocumento { get; set; }
            public string NroDocumento { get; set; }
            public int Item { get; set; }
            public string CodTipoItem { get; set; }
            public string TipoItem { get; set; }
            public string CodProducto { get; set; }
            public string Descripcion { get; set; }
            public string CodUnidadMedida { get; set; }
            public string UnidadMedida { get; set; }
            public decimal Cantidad { get; set; }
            public decimal CostoUnit { get; set; }
            public bool IndAfec { get; set; }
            public decimal DsctoOIncrem { get; set; }
            public decimal RegulaIVG { get; set; }
            public decimal ValAfecto { get; set; }
            public decimal ValInafecto { get; set; }
            public decimal ValIGV { get; set; }
            public decimal SolTotal { get; set; }
            public decimal DolTotal { get; set; }
            public decimal ValExonerado { get; set; }
            public decimal ValPercepcion { get; set; }
            public string CodCuenta { get; set; }
            public string CodigoCC { get; set; }
            public string CodEstado { get; set; }
            public string UserReg { get; set; }
            public string xmlDeta_Reg_Compras { get; set; }
            // Consulta Diaria
            public string NROPLACA { get; set; }
            public string MODVEHIC { get; set; }
            public string NroOrdTrabajo { get; set; }



            public DateTime FechaRegistro { get; set; }

            public string CodAlmacen { get; set; }

            public string CodProdAntigu { get; set; }
        }

        /*********************************************************************************************************************
        *  DETALLE DE REGISTRO DE COMPRAS PARTE DE INGRESO
        * *******************************************************************************************************************/

        public class Deta_RegCParIng
        {
            public Cls_RegCompras_BE ent_RegCompras { get; set; }
            public Deta_RegCParIng()
            {
                ent_RegCompras = new Cls_RegCompras_BE();
            }
            public string COTPOOPE { get; set; }
            public string Fila { get; set; }
            public string CodEmpresa { get; set; }
            public string CodUnidadNegocio { get; set; }

            public string CodInterno { get; set; }
            public string CodPersona { get; set; }
            public string CodDocumento { get; set; }
            public string NroDocumento { get; set; }
            public int Item { get; set; }
            public string Fecha { get; set; }
            public string NroOrdCompra { get; set; }
            public decimal SubTotal { get; set; }
            public decimal MontoIgv { get; set; }
            public decimal MontoPercep { get; set; }
            public decimal ImporteTotal { get; set; }
            public string CodEstado { get; set; }
            public string UserReg { get; set; }
            
        }
        public string ANIO_DUA_DSI { get; set; }
        public string TipDocProv { get; set; }
        public decimal BaseImponible { get; set; }
        public decimal BaseImponible2 { get; set; }
        public decimal IGV2 { get; set; }
        public decimal BaseImponible3 { get; set; }
        public decimal IGV3 { get; set; }
        public decimal ValAdquNOGrav { get; set; }
        public decimal ISC { get; set; }
        public decimal OtroTributos { get; set; }
        public decimal ImporteTotal { get; set; }
        public string NroCompPago { get; set; }
        public string CodInternoReferen { get; set; }

        public string xmlDetaCodCatalogo { get; set; }

        public string FlagTipIng { get; set; }

        public string Documento { get; set; }

        public decimal DUASeguro { get; set; }

        public decimal DUAFlete { get; set; }

        public decimal AdValorem { get; set; }

        public string NroInvoiceRef { get; set; }

        public string XMLNroProformas { get; set; }

        public decimal AjusteFOB { get; set; }

        public int Cantidad { get; set; }

        public decimal CostoUnit { get; set; }

        public decimal DolTotalDeta { get; set; }
    }


}

