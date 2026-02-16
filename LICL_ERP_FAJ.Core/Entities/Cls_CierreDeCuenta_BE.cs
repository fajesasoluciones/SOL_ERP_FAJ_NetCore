using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web;
namespace LICL_ERP_FAJ.Core.Entities
{
    public class Cls_CierreDeCuenta_BE 
    {
        public string CodEmpresa { get; set; }
        public Int16 fila { get; set; }
        public string CodUnidadNegocio { get; set; }
        public string CodCuenta { get; set; }
        public string CodMoneda { get; set; }
        public Int32 cantidadcodigos { get; set; }
        public string codigocuenta { get; set; }
        public decimal SaldoActual { get; set; }
        public decimal SaldoAnterior { get; set; }
        public string Descripcion_Larga { get; set; }
        public string Año { get; set; }
        public Byte Mes { get; set; }
        public String Meses { get; set; }
        public string NroControl { get; set; }
        public decimal debe { get; set; }
        public decimal haber { get; set; }
        public string Dato { get; set; }
        public string Dato1 { get; set; }
        public string Dato2 { get; set; }
        public string Dato3 { get; set; }
        public string Dato4 { get; set; }
        public string Dato5 { get; set; }
        public string codEstado { get; set; }
        public string Estado { get; set; }
        public string UserReg { get; set; }
        public DateTime FechReg { get; set; }
        public string UserMod { get; set; }
        public DateTime FechMod { get; set; }
        public DateTime Fech_Pasado_Fin { get; set; }

        public decimal DebeDol { get; set; }
		public decimal HaberDol { get; set; }
		public decimal SaldoActualDol { get; set; }
        public decimal SaldoAnteriorDol { get; set; }
        public string CodAlmacen { get; set; }

    }
}

