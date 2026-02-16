using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace LICL_ERP_FAJ.Core.Entities
{
    public class Cls_Proforma_BE
    {
        public string CodEmpresa { get; set; }
        public string CodUnidadNegocio { get; set; }
        public string NroProforma { get; set; }
        public string RefNroProforma { get; set; }
        public string NroInvoice { get; set; }
        public string NroBL { get; set; }
        public string Procedencia { get; set; }
        public string Condicion { get; set; }
        public string Container { get; set; }
        public DateTime FechaProforma { get; set; }
        public DateTime FechaPactEntrega { get; set; }
        public string CodPersona { get; set; }
        public Int16 CodMoneda { get; set; }
        public Int16 CodFormaPago { get; set; }
        public decimal MontoAdelanto { get; set; }
        public decimal Descuento { get; set; }
        public decimal SubTotal { get; set; }
        public decimal MontoIgv { get; set; }
        public decimal MontoPercep { get; set; }
        public decimal ImporteTotal { get; set; }
        public string UsuarioAutorizacion { get; set; }
        public DateTime FechaAutorizacion { get; set; }
        public string FlagTipoPedido { get; set; }
        public string Aduana { get; set; }
        public decimal FracAduanaAplic { get; set; }
        public Int16 CodEstado { get; set; }
        public string Observacion { get; set; }
        public Int16 CodCondEntrega { get; set; }
        public string UsuarioIngreso { get; set; }

        public string XMLDetProforma { get; set; }


        public int Fila { get; set; }

        public string Proveedor { get; set; }

        public string Moneda { get; set; }

        public string FormaPago { get; set; }

        public string Estado { get; set; }

        public string SWFECHAS { get; set; }

        public DateTime FECHA1 { get; set; }

        public DateTime FECHA2 { get; set; }

        public string FlagServicio { get; set; }
        public string Opcion { get; set; }
        
    }
}

