using System;

namespace LICL_ERP_FAJ.Core.Entities
{
    public class Cls_CabeNotaCreditoDebito_BE : Cls_Base_BE
    {
        public string SerDocumento { get; set; }
        public string CodDocumento { get; set; }
        public string NroDocumento { get; set; }
        public string NroDocumentoCompleto { get; set; }

        public DateTime FechEmision { get; set; }
        public short CodTipMov { get; set; }
        public string Motivo { get; set; }

        public string CodPersona { get; set; }
        public string DescCliente { get; set; }
        public string DireccionFacturacion { get; set; }

        public decimal TipoCambio { get; set; }
        public short CodMoneda { get; set; }
        public string Moneda { get; set; }

        public string RefSerDoc { get; set; }
        public string RefCodDoc { get; set; }
        public string RefNroDoc { get; set; }
        public DateTime RefFecha { get; set; }
        public string DelvSerDoc { get; set; }
        public string DelvCodDoc { get; set; }
        public string DelvNroDoc { get; set; }
        public DateTime DelvFecha { get; set; }
        public string ProPagSerDoc { get; set; }
        public string ProPagCodDoc { get; set; }
        public string ProPagNroDoc { get; set; }
        public DateTime ProPagFecha { get; set; }
        public bool AplOtroCliente { get; set; }
        public string CodPersona2 { get; set; }
        public decimal TotAplicado { get; set; }
        public decimal TotSalAplicado { get; set; }
        public decimal ImpBruto { get; set; }
        public decimal ImpIGV { get; set; }
        public decimal ImpNeto { get; set; }
        public decimal Dscto { get; set; }
        //public Int16 CodEstado { get; set; }
        public string Deta_Nota { get; set; }
        public string DETA_NOTA_C_D_PORDOC { get; set; }

        ///PARA FILTROS
        public DateTime fechaini { get; set; }
        public DateTime fechafin { get; set; }
        public string CodTipoMotivoSunat { get; set; }

        public string TipoDocumentoRef { get; set; }

        public string CodigoTipoDocumento { get; set; }        
        
    }
}

