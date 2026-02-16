using System;
namespace LICL_ERP_FAJ.Core.Entities
{
    public class Cls_CabeAjustePago_BE : Cls_Base_BE
    {
        public string NroOperacion { get; set; }
        public string AfectaCuenta { get; set; }
        public string TipoAjuste { get; set; }
        public string CodCliente { get; set; }
        public DateTime FechaRegistro { get; set; }
        public short codMoneda { get; set; }
        public string Periodo { get; set; }
        public short MedioPago { get; set; }
        public decimal TipoCambio { get; set; }
        public string GlosaContable { get; set; }
        public bool AfectaLibroBanco { get; set; }
        public short CodBanco { get; set; }
        public string NroCtaBancaria { get; set; }
        public string Afecta { get; set; }
        public string DETA_AJUSTE_PAGO { get; set; }

        public bool AfectaEntreRendir { get; set; }
        public string CodBeneficiario { get; set; }
        public string NroLiquidacion { get; set; }
        public string CodEntregaRendir { get; set; }

        /// <summary>
        /// Este propiedad es para pasarselo al libro banco
        /// </summary>
        public decimal Monto { get; set; }
        public DateTime fechaini { get; set; }
        public DateTime fechafin { get; set; }
        public string Cliente { get; set; }
        public string Moneda { get; set; }
        public string DescMedioPago { get; set; }
        public string Banco { get; set; }
        public string DescEstado { get; set; }
        public string NroControl { get; set; }

        public string XNroDocumento { get; set; }
        public string Anio { get; set; }
        public string Mes { get; set; }


    }
}

