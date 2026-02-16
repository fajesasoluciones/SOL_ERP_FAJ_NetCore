using System;
namespace LICL_ERP_FAJ.Core.Entities
{
	public class Cls_CabePagare_BE : Cls_Base_BE
	{
        public string SerDocumento { get; set; }
        public string CodDocumento { get; set; }
        public string NroDocumento { get; set; }
        public string CodProveedor { get; set; }
        public string Proveedor { get; set; }
        
        public DateTime fecha { get; set; }
        public short codMoneda { get; set; }
        public string Moneda { get; set; }
        public decimal TipoCambio { get; set; }
        public short CodBanco { get; set; }
        public string Banco { get; set; }
        public string CtaBancaria { get; set; }
        
        public string Concepto { get; set; }
        public string DescEstado { get; set; }
        public string Deta_Pagare { get; set; }
        public DateTime fechaini { get; set; }
        public DateTime fechafin { get; set; }
        public decimal Capital { get; set; }
        public decimal Interes { get; set; }
        public decimal ImpApagar { get; set; }
        public string NroControl { get; set; }
        
        public string NroBancario  { get; set; }
        public decimal MontoTotal { get; set; }

        public int DiasEntreVencimiento { get; set; }
        /// <summary>
        ///  PARA REPORTE DETALLE
        /// </summary>
        public string Mes { get; set; }
        public string Anio { get; set; }
        public int NroCuota { get; set; }
        public int Dias { get; set; }
        public DateTime FechaVencimiento { get; set; }
        public decimal Importe { get; set; }
        public decimal ImpTotal { get; set; }
        public decimal InteresDT { get; set; }
        
        public string Observacion { get; set; }
        public string CodBeneficiario { get; set; }
        public string TITULO { get; set; }
        

    }
}

