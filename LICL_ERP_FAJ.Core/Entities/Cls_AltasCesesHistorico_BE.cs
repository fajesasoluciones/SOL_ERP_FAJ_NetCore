using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LICL_ERP_FAJ.Core.Common;

namespace LICL_ERP_FAJ.Core.Entities
{
    public class Cls_AltasCesesHistorico_BE : Cls_Common_BE
    {
        public int numRow {  get; set; }
        public int id { get; set; }
        public string codigo { get; set; }
        public Cls_Trabajador_BE trabajador { get; set; }
        public DateTime fecha { get; set; }
        public DateTime fecha_alta { get; set; }
        public DateTime fecha_cese { get; set; }
        public string cargoestructura { get; set; }
        public string estructura { get; set; }
        public string categoriacontrato { get; set; }
        public string periodoescala { get; set; }
        public string escalaremunerativa { get; set; }
        public string codigomotivo { get; set; }
        public string motivocese { get; set; }
        public string tipo { get; set; }
        public string nomtipo { get; set; }
        public DateTime fechatipo { get; set; }
        public string usuario { get; set; }
        public DateTime fechasistema { get; set; }
        public string usuario_anula { get; set; }
        public DateTime? fecha_anula { get; set; }
        public DateTime? fechasunat { get; set; }
        public int cantidad { get; set; }
    }
}

