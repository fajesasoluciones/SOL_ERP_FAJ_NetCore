using System;

namespace LICL_ERP_FAJ.Core.Entities
{
    public class Cls_ComprobanteDeta_BE
    {
        public string CodEmpresa { get; set; }
        public string CodUniNegocio { get; set; }
        public string CodSubDiario { get; set; }
        public string NroComprobante { get; set; }
        public DateTime FechaComprobante { get; set; }
        public string NroOpeVenta { get; set; }
        public string CodCuenta { get; set; }
        public string Cuenta { get; set; }
        public string Secuencia { get; set; }
        public string Anexo { get; set; }
        public decimal CodigoCC { get; set; }
        public string TipoPago { get; set; }
        public string TipoPagoDes { get; set; }

        public string DebeHaber { get; set; }
        public decimal Cantidad { get; set; }
        public decimal Precio { get; set; }
        public string TipoDocumento { get; set; }
        public string TipoDocumentoDes { get; set; }

        public string NroDocumento { get; set; }
        public DateTime FecDocumento { get; set; }
        public DateTime FecVsnto { get; set; }
        public string Area { get; set; }
        public string AnexoRefe { get; set; }
        public string TipoDocumentoRef { get; set; }
        public string TipoDocumentoRefDes { get; set; }

        public string NroDocumentoRefe { get; set; }
        public DateTime FecDocumentoref { get; set; }
        public string TipoTasa { get; set; }
        public string Tasa { get; set; }
        public string Glosa { get; set; }
        public string InsertExtendido { get; set; }

        public decimal TCambio { get; set; }
        public string Mes { get; set; }
    }
}

