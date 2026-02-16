using System;


namespace LICL_ERP_FAJ.Core.Entities
{
    public class Cls_DetaLetra_BE : Cls_Base_BE
    {
        public string NroCanje { get; set; }
        public string NroLetra { get; set; }
        public DateTime FechaEmision { get; set; }
        public short Dias { get; set; }
        public DateTime FechaVencimiento { get; set; }
        public short codMoneda { get; set; }
        public decimal Importe { get; set; }
        public string observacion { get; set; }
        public string RefGirador { get; set; }
        public string LugarGiro { get; set; }
        public string CodLibroContable { get; set; }
        public string Periodo { get; set; }
        public string NroAsiento { get; set; }
        public string Avalista { get; set; }
        public string AvalDireccion { get; set; }
        public string AvalTelf { get; set; }
        public string AvalNroDocumento { get; set; }
        public decimal Retencion { get; set; }
        public decimal ImpRetencion { get; set; }
        public bool Protestada { get; set; }
        public short CodBanco { get; set; }
        public string Banco {get; set;}
        public string NroCuenta { get; set; }
        public string UserReg { get; set; }
        public string NroRenovacion { get; set; }

    }
}

