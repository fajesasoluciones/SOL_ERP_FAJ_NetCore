using System;

namespace LICL_ERP_FAJ.Core.Entities
{
    public class Cls_LibroMayor_BE
    {
        public string CodEmpresa { get; set; }
        public string CodUniNegocio { get; set; }
        public string Dia { get; set; }
        public DateTime FechaComprobante { get; set; }
        public string NroComprobante { get; set; }
        public string NroOpeVenta { get; set; }
        public string codSubDiario { get; set; }
        public string SubDiario { get; set; }
        public decimal CodigoCC { get; set; }
        public string Anexo { get; set; }
        public string NroDocumento { get; set; }
        public DateTime FecDocumento { get; set; }
        public DateTime FecVsnto { get; set; }
        public string Glosa { get; set; }
        public string TipoMoneda { get; set; }
        public string TipoDocumento { get; set; }
        public decimal Debe { get; set; }
        public decimal Deudor { get; set; }
        public decimal Acreedor { get; set; }
        public decimal DeudorAct { get; set; }
        public decimal AcreedorAct { get; set; }
        public decimal Haber { get; set; }
        public int Codmoneda { get; set; }
        public string CodCuentaDesde { get; set; }
        public string CodCuentaHasta { get; set; }
        public string TipoFiltro { get; set; }
        public DateTime Fech_Pasado_Fin { get; set; }
        public short Anio { get; set; }
        public String Mes { get; set; }
        public string CodCuenta { get; set; }
        public decimal SaldoAnterior { get; set; }
        public string Descripcion { get; set; }
        public int Digitos { get; set; }
        public String TITULO { get; set; }
        
    }
}

