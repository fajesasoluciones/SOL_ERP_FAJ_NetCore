using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace LICL_ERP_FAJ.Core.Entities
{
    public class Cls_ParteEntrada_BE
    {
        public string COTPOOPE { get; set; }
        public string Fila { get; set; }
        public string CodEmpresa { get; set; }
        public string CodUnidadNegocio { get; set; }
        public string NroParteEntrada { get; set; }
        public string CodDocumento { get; set; }
        public string NroDocumento { get; set; }
        public string CodAlmacen { get; set; }
        public String DescAlamcen { get; set; }
        public string TipoMovimiento { get; set; }
        public string DESCMOVIMIENTO { get; set; }
        public string NroOrdenProduccion { get; set; }
        public string CodCentroCosto { get; set; }
        public string NroOrdenCompra { get; set; }
        public string NroFactura { get; set; }
        public string NroCotizacion { get; set; }
        public string NroProcventa { get; set; }
        public string NroGuiaRemision { get; set; }
        public String NroMOA { get; set; }
        public DateTime FGuiaremision { get; set; }
        public string DocumentoRef { get; set; }
        public string RecibidoDe { get; set; }
        public string RecibidoPor { get; set; }
        public string RegistradoPor { get; set; }
        public string FechaRegistro { get; set; }
        public decimal TipoCambio { get; set; }
        public string Observacion { get; set; }
        public string CodEstado { get; set; }
        public string ESTADO { get; set; }
        public decimal SubTotal { get; set; }
        public decimal MontoIgv { get; set; }
        public decimal Total { get; set; }
        public string FlagExtorno { get; set; }
        public string UserMod { get; set; }
        public string FechMod { get; set; }
        public List<Detalle> listDetalle { get; set; }
        public Detalle detalle { get; set; }
        public List<Detalle> ListDTTransformacion { get; set; }
        public Detalle DTTransformacion { get; set; }

        //public List<Ent_Kardex> listKardex { get; set; }
        //public Ent_Kardex kardex { get; set; }
        public List<Cls_Documentos_BE> listDoc { get; set; }
        public Cls_Documentos_BE documentos { get; set; }
        //  *.* ENTIDAD PARA VALE ENTRADA Y SALIDA
        public string TipoRegistro { get; set; }
        public string ClienteArea { get; set; }
        public string DescripArea { get; set; }
        public string ClienteEmpresa { get; set; }
        public string ClienteOCompra { get; set; }
        public DateTime ClienteFOCompra { get; set; }
        public string ClientePedido { get; set; }
        public string ClienteTEntrega { get; set; }
        public string Dato1 { get; set; }
        public string Dato2 { get; set; }
        public string Dato3 { get; set; }
        public string Dato4 { get; set; }
        public string Dato5 { get; set; }

        //  ENTIDAD PARA TRANSFERENCIA ENTRE ALMACENES
        public string TEATipOperacion { get; set; }
        public DateTime TEAFEntrega { get; set; }
        public string TEACodAlmacen { get; set; }
        public String TEAAlmacen { get; set; }


        // Insertar Transformado
        public String xmlIngSalAutomatico { get; set; }
        public String xmlSalidaTransformado { get; set; }
        public String xmlIngresoTransformado { get; set; }
        public String WOP { get; set; }


        //**** Reporte ()-------
        public String DescServicio { get; set; }
        public byte[] Logo { get; set; }
        public Int32 Item { get; set; }
        public Decimal Cantidad { get; set; }
        public string IdUm { get; set; }
        public string UnidadMedida { get; set; }
        public string CodProducto { get; set; }
        public string PRODUCTO { get; set; }
        public Decimal PrecUnit { get; set; }
        public Decimal Importe { get; set; }
        public String DescTipoEntrega { get; set; }
        public String ObservacionVIT { get; set; }
        // SALIDA A TRANSFORMACION
        public Int32 ItemsSAL { get; set; }
        public String CodProductSAL { get; set; }
        public String DescProductSAL { get; set; }
        public String UMedidaSAL { get; set; }
        public Decimal CantidadSAL { get; set; }
        public Decimal PrecUnitSAL { get; set; }
        public Decimal PrecTotoalSAL { get; set; }
        public String ObservacionSAL { get; set; }

        public String userEntrega { get; set; }
        public String userAutoriza { get; set; }

        public String SWFECHAS { get; set; }
        public DateTime FECHA1 { get; set; }
        public DateTime FECHA2 { get; set; }

        public Cls_ParteEntrada_BE()
        {
            listDetalle = new List<Detalle>();
            //listKardex = new List<Ent_Kardex>();
            //listDoc = new List<Ent_Documentos>();
            ListDTTransformacion = new List<Detalle>();
        }

        /*********************************************************************************************************************
        *
        *  Detalle Requerimientos
        * 
        * *******************************************************************************************************************/

        public class Detalle
        {
            public Cls_ParteEntrada_BE ent_ParteEntrada { get; set; }
            public Detalle()
            {
                ent_ParteEntrada = new Cls_ParteEntrada_BE();
            }
            public string COTPOOPE { get; set; }
            //public Int32 wFla { get; set; }
            public Int32 Fila { get; set; }
            public string CodEmpresa { get; set; }
            public string CodUnidadNegocio { get; set; }
            public string CodAlmacen { get; set; }
            public string ALMACEN { get; set; }
            public string NroParteEntrada { get; set; }
            public string CodDocumento { get; set; }
            public string NroDocumento { get; set; }
            public Int32 Item { get; set; }
            public string CodProdReque { get; set; }
            public string CodProducto { get; set; }
            public string PRODUCTO { get; set; }

            public string TipoMovimiento { get; set; }
            public DateTime FecMovimiento { get; set; }

            public string CantEntregada { get; set; }
            public string CantPedida { get; set; }
            public int Cantidad { get; set; }

            public string PrecUnit { get; set; }
            public string IdUm { get; set; }
            public string UserReg { get; set; }
            public string FechReg { get; set; }
            public string UnidadMedida { get; set; }
            public String xmlDetParteEntrada { get; set; }
            public string Estado { get; set; }
            public Int32 CodServicio { get; set; }
            public String DescServicio { get; set; }
            public String Observacion { get; set; }
            public bool FlagFact { get; set; }

            //  *.* DATOS PARA KARDEX
            public string NroOrdenCompra { get; set; }
            public string NroFactura { get; set; }
            public string NroCotizacion { get; set; }
            public string NroGuiaRemision { get; set; }
            public string CentroCosto { get; set; }
            public String NroMOA { get; set; }
            public String NroOProduccion { get; set; }
            public String NroRequiMatIns { get; set; }
            public String TIPOENTREGA { get; set; }
            public Decimal StockActual { get; set; }

            //  *.* Unidad Medida Almacén
            public string CantUM { get; set; }
            public string CodUMKA { get; set; }
            public string CantKrd { get; set; }
            public Decimal ImporteKrd { get; set; }
            public Decimal PrecUnitKrd { get; set; }

            public Decimal NPzas_Obtener { get; set; }
            public String NroDocPedImp { get; set; }
            public String WOP { get; set; }
            public String CodTecnico { get; set; }


        }


    }
}

