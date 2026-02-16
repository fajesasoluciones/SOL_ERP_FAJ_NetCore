using System;
namespace LICL_ERP_FAJ.Core.Entities
{
    public class Cls_ComprobanteCab_BE
    {
        public string CodEmpresa { get; set; }
        public string CodUniNegocio { get; set; }
        public string CodSubDiario { get; set; }
        public string NroComprobante { get; set; }
        public string NroOpeVenta { get; set; }
        public DateTime FechaComprobante { get; set; }
        public DateTime FechaComprobanteMES { get; set; }
        public short Anio{get;set;}
        public Byte Mes { get; set; }
        public string Month { get; set; }
        public string TipoMoneda { get; set; }
        public string Glosa { get; set; }
        public string fila { get; set; }
        public string Convercion { get; set; }
        public string CodTipConv { get; set; }
        public decimal TCambio { get; set; }
        public DateTime FechaCambio { get; set; }
        public string TipoOperacion { get; set; }
        public decimal NroOpeExtorno { get; set; }
        public string Estado { get; set; }
        public string DesEstado { get; set; }
        public string Situacion { get; set; }
        public decimal ValorSubTotal { get; set; }
        public decimal ValorIgv { get; set; }
        public decimal ValorTotal { get; set; }
        public DateTime FechaControl { get; set; }
        public string OtroTexto1 { get; set; }
        public string OtroTexto2 { get; set; }
        public decimal OtroNumerico1 { get; set; }
        public decimal OtroNumerico2 { get; set; }
        public string Flag { get; set; }
        public string Flag02 { get; set; }
        public string CodLocal { get; set; }
        public string CodTerminal { get; set; }
        public string UsrRegistra { get; set; }
        public DateTime FecRegistra { get; set; }
        public string UsrModifica { get; set; }
        public DateTime FecModifica { get; set; }
        public string Descripcion { get; set; }
        public string Cod_Tabla { get; set; }
        public string Des_Larga { get; set; }
        public string AÑO { get; set; }

        public string InsertExtendido { get; set; }

        public string Cuenta { get; set; }
        public string DEBE_INI { get; set; }
        public string HABER_INI { get; set; }
        public string DEBE_EJER { get; set; }
        public string HABER_EJER { get; set; }
        public string DEBE_SUM { get; set; }
        public string HABER_SUM { get; set; }
        public string DEUDOR { get; set; }
        public string ACREEDOR { get; set; }
        public string HABER_TRANSACC { get; set; }
        public string DEBE_TRANSACC { get; set; }
        public string ACTIVO { get; set; }
        public string PASIVO { get; set; }
        public string PERDIDAS { get; set; }
        public string GANANCIAS { get; set; }
        public String FECHAS_X { get; set; }
        public string Mes_X { get; set; }

    }
}

