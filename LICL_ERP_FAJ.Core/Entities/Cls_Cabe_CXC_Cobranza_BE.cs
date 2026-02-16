using System;

namespace LICL_ERP_FAJ.Core.Entities
{
    public class Cls_Cabe_CXC_Cobranza_BE : Cls_Base_BE
    {
        public string Periodo { get; set; }
        public string NroLiquidacion { get; set; }
        public string CodCliente { get; set; }
        public string Cliente { get; set; }
        public string Proveedor { get; set; }
        public string CodProveedor { get; set; }
        public short CodMoneda { get; set; }
        public string Moneda { get; set; }
        public DateTime FechaEmision { get; set; }
        public decimal TipoCambio { get; set; }
        public byte Estado { get; set; }
        public string GlosaContable { get; set; }
        public string NroComprobante { get; set; }
        public string DETA_CXC_COBRANZA { get; set; }
        public decimal Monto { get; set; }

        public short CodBanco { get; set; }
        public string NroCuenta { get; set; }
        public string MedioPago { get; set; }
        
        public byte Flag { get; set; }
        ///PARA FILTROS
        public DateTime fechaini { get; set; }
        public DateTime fechafin { get; set; }
        public string DescEstado { get; set; }


    }
}

