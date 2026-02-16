using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
namespace LICL_ERP_FAJ.Core.Entities
{
    public class Cls_Catalogos_BE
    {
        //public Ent_Familias familia { get; set; }
        //public Ent_Grupos grupo { get; set; }
        //public cls_Marca marca { get; set; }
        public Cls_UMTransaccional_BE ent_UMTransaccional { get; set; }
        public decimal PrecioxMayor { get; set; }
        public decimal PrecioPublico { get; set; }
        public string COTPOOPE { get; set; }
        public string Fila { get; set; }
        public string CodEmpresa { get; set; }
        public string CodUnidadNegocio { get; set; }
        public string CodProducto { get; set; }
        public string Descrip { get; set; }
        public string Descripl { get; set; }
        public string NroParte { get; set; }
        public string codAlmacen { get; set; }
        public string Observacion { get; set; }
        public string STOCKRD { get; set; }
        public String UNITPRECKRD { get; set; }
        public string IdUm { get; set; }
        public string DISCUMT { get; set; }

        public string CodFamilia { get; set; }
        public string CodSubFamilia { get; set; }
        public string CodGrupo { get; set; }
        public string CodSubGrupo { get; set; }
        public string CodMarca { get; set; }
        public string StockMin0 { get; set; }
        public string StockMin1 { get; set; }
        public string StockAct { get; set; }
        public decimal Stock
        {
            get
            {
                decimal varStock = 0; decimal.TryParse(this.StockAct, out varStock);
                return varStock;
            }
        }
        public decimal PrecioPromedio { get; set; }


        public decimal CostoTotal
        {
            get
            {
                return this.Stock * this.PrecioPromedio;
            }

        }


        public string Estado { get; set; }
        public String DescripEstado { get; set; }

        public String CodTipoCat { get; set; }
        public String TipoCatalogo { get; set; }

        public string UserReg { get; set; }
        public string FechReg { get; set; }
        public string CantRequerir { get; set; }
        //*********************
        public string descFamilia { get; set; }
        public string descSubFamilia { get; set; }
        public string descGrupo { get; set; }
        public string descSubGrupo { get; set; }
        public String Almacen { get; set; }
        public String FLAGSTOCK { get; set; }
        public string NroRegistro { get; set; }

        public DateTime Periodo { get; set; }

        public string CodModelo { get; set; }
        public string Marca { get; set; }
        public string Modelo { get; set; }

        public string SubFamDescripEN { get; set; }

        public string SubFamDescripES { get; set; }

        public string DescripEN
        {
            get { return string.Concat(this.SubFamDescripEN, " ", Marca, " ", Modelo, " ", Descrip); }

        }
        public string DescripES
        {
            get { return string.Concat(this.SubFamDescripES, " ", Marca, " ", Modelo, " ", Descrip); }

        }


        public bool FlagVenta { get; set; }

        public string Cta_Gasto { get; set; }

        public decimal PesoUnitario { get; set; }
        public decimal VolumenUnitario { get; set; }
        public int CantEmpaque { get; set; }
        public string CodEmpaque { get; set; }

        /// <summary>
        /// Es la sumatoria de todas las cotizaciones de este producto que separan Stock (tienen un check). Campo para informativo en la cotizacion
        /// </summary>
        public int CantCotizaciones { get; set; }
        /// <summary>
        /// Es el resultado de el StockActual menos la Suma de todas las cotizaciones del producto q separan stock.
        /// </summary>
        public int Saldo { get; set; }
    }
}

