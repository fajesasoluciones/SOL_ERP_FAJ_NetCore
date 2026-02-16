using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace LICL_ERP_FAJ.Core.Entities
{
    public class Cls_BalanceDeComprobacion_BE
    {
        public string CodEmpresa { get; set; }
        public string CodUniNegocio { get; set; }
        public short Anio { get; set; }
        public Byte Mes { get; set; }
        public string NumCuenta { get; set; }
        public string Cuenta { get; set; }
        public decimal DEBE_INI { get; set; }
        public decimal HABER_INI { get; set; }
        public decimal DEBE_EJER { get; set; }
        public decimal HABER_EJER { get; set; }
        public decimal DEBE_SUM { get; set; }
        public decimal HABER_SUM { get; set; }
        public decimal DEUDOR { get; set; }
        public decimal ACREEDOR { get; set; }
        public decimal HABER_TRANSACC { get; set; }
        public decimal DEBE_TRANSACC { get; set; }
        public decimal ACTIVO { get; set; }
        public decimal PASIVO { get; set; }
        public decimal PERDIDAS { get; set; }
        public decimal GANANCIAS { get; set; }
        public decimal N_PERDIDA { get; set; }
        public decimal N_GANANCIA { get; set; }
        public decimal F_PERDIDA { get; set; }
        public decimal F_GANANCIA { get; set; }
        public int cantDigitos { get; set; }
        public int TipoMoneda { get; set; }



    }
}

