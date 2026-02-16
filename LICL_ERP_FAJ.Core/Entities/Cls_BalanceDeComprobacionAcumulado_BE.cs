using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
namespace LICL_ERP_FAJ.Core.Entities
{
    public class Cls_BalanceDeComprobacionAcumulado_BE
    {
        public string CodEmpresa { get; set; }
        public string CodUniNegocio { get; set; }
        public short Anio { get; set; }
        public Byte Mes { get; set; }
        public string NumCuenta { get; set; }
        public string Cuenta { get; set; }
        public string CodCuenta { get; set; }
        public string Descripcion { get; set; }
        public Decimal SaldoAnterior { get; set; }
        public Decimal DeudorSaldoAnt { get; set; }
        public Decimal AccredSaldoAnt { get; set; }

        public Decimal Debe { get; set; }
        public Decimal Haber { get; set; }
        public Decimal DeudorAct { get; set; }
        public Decimal SALDEUDOR { get; set; }
        public Decimal SALACREEDOR { get; set; }
        public Int16 TIPOCTA { get; set; }
        public string TIPCTALET { get; set; }
        public Decimal CT_DEBE { get; set; }
        public Decimal CT_HABER { get; set; }
        public Decimal Activo { get; set; }
        public Decimal Pasivo { get; set; }
        public Decimal RPNPerdida { get; set; }
        public Decimal RPNGanancia { get; set; }
        public Decimal RPFPerdida { get; set; }
        public Decimal RPFGanancia { get; set; }

        public int cantDigitos { get; set; }
        public int TipoMoneda { get; set; }



    }
}

