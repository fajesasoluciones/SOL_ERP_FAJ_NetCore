using System;

namespace LICL_ERP_FAJ.Core.Entities
{
    public class Cls_DetaNotaCreditoDebito_BE : Cls_Base_BE
    {
        public string SerDocumento { get; set; }
        public string CodDocumento { get; set; }
        public string NroDocumento { get; set; }
        public int ITEM { get; set; }
        public bool Flag { get; set; }
        public string Descripcion { get; set; }
        public decimal Importe { get; set; }
        public string UserReg { get; set; }

        //para mostrar en grilla solamente
        public DateTime FechEmision { get; set; }
        public decimal TotSaldo { get; set; }
        public decimal PorcDesc { get; set; }

        // Datos de Cabecera para Reporte
        public decimal ImpBruto { get; set; }
        public decimal ImpIGV { get; set; }
        public decimal ImpNeto { get; set; }

        public string Periodo { get; set; }
        public string NroCtaCorriente { get; set; }
        public string NroDocOrigen { get; set; }
        public string CodDocOrigen { get; set; }
        public string CodCtaCorriente { get; set; }



    }
}

