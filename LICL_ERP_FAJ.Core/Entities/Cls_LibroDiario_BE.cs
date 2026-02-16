using System;

namespace LICL_ERP_FAJ.Core.Entities
{
    public class Cls_LibroDiario_BE
    {

        public string CodEmpresa { get; set; }
        public string CodUniNegocio { get; set; }
        public string CodSubDiario { get; set; }
        public string SubDiario { get; set; }


        public string CodTipoCuenta { get; set; }
        public string CodCuenta { get; set; }
        public string Cuenta { get; set; }

        public decimal Total { get; set; }
        public decimal Debe { get; set; }
        public decimal Haber { get; set; }
        //public Int16 Anio { get; set; }z
        private short _Anio = 0;
        public string Glosa { get; set; }
        public string TipoMoneda { get; set; }
        public DateTime FechaComprobante { get; set; }
        public string NroComprobante { get; set; }
        public string TipoDocumento { get; set; }
        public string NroDocumento { get; set; }
        public short Anio
        {
            get { return _Anio; }
            set { _Anio = value; }
        }

     
       
        public Byte Mes { get; set; }
        public DateTime FecDocumento { get; set; }
        public Int64  Nroini { get; set; }
        public  Int64  Nrofin { get; set; }
        public string tipodfiltro { get; set; }

        public string Periodo { get; set; }
        public string Cuo { get; set; }
        public string CuoCorre { get; set; }
        public string CodigoCC { get; set; }
        public string CodigoCCDesde { get; set; }
        public string CodigoCCHasta { get; set; }
        public int CodigoTipoDocumento { get; set; }
        public string CodPersona { get; set; }
        public string Persona { get; set; }
        
        public string SerieDocumento { get; set; }
        public DateTime FecVsnto { get; set; }
        public string GlosaReferencial { get; set; }
        public string CodCatalogo { get; set; }
        public string CodRubro { get; set; }
        public string NroCuentaBan { get; set; }
        public int CodBanco { get; set; }
        public DateTime ini { get; set; }
        public DateTime fin { get; set; }
        public string Meses { get; set; }
    }
}

