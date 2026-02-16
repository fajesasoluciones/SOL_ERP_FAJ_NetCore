using System;
namespace LICL_ERP_FAJ.Core.Entities
{
    public class Cls_DetaPagare_BE : Cls_Base_BE
	{
        public string SerDocumento { get; set; }
        public string CodDocumento { get; set; }
        public string NroDocumento { get; set; }
        public int NroCuota { get; set; }
        public int Dias { get; set; }
        public DateTime FechaVencimiento { get; set; }
        public decimal Importe { get; set; }
        public decimal Interes { get; set; }
        public decimal ImpTotal { get; set; }
        public string Observacion { get; set; }
        public string DescEstado { get; set; }
        
    }
}

