namespace LICL_ERP_FAJ.Core.Entities
{
    public class Cls_DetaAjustePago_BE : Cls_Base_BE
	{
        public string NroOperacion { get; set; }
        public int Item { get; set; }
        public string CodCtaCorriente { get; set; }
        public string NroCtaCorriente { get; set; }
        public string CodDocumento { get; set; }
        public string NroDocumento { get; set; }
        public decimal Importe { get; set; }
        public decimal ImporteOriginal { get; set; }
        public short CodMoneda { get; set; }
        public string Moneda { get; set; }


    }
}

