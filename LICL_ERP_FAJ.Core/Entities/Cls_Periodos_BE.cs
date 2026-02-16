using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace LICL_ERP_FAJ.Core.Entities
{
    public class Cls_Periodos_BE
    {
        public string COTPOOPE { get; set; }
        public Int32 Fila { get; set; }
        public string CodEmpresa { get; set; }
        public string CodUnidadNegocio { get; set; }

        public string CodAlmacen { get; set; }
        public string Almacen { get; set; }

        public string AnioPeriodo { get; set; }
        public string MesPeriodo { get; set; }
        public string MFacturacion { get; set; }
        public string MAlmacen { get; set; }
        public string MProduccion { get; set; }
        public string MCtasXCobrar { get; set; }
        public string MCtasXPagar { get; set; }
        public string MCaja { get; set; }
        public string MPlanilla { get; set; }
        public string MSistContable { get; set; }
        public string RegCompras { get; set; }
        public string RegVentas { get; set; }

        public string UserReg { get; set; }
        public string FechReg { get; set; }
        public string UserMod { get; set; }
        public string FechMod { get; set; }


        public string Mes { get; set; }
    }
}

