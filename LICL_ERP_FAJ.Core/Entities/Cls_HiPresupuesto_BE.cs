using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace LICL_ERP_FAJ.Core.Entities
{
    public class Cls_HiPresupuesto_BE
    {
        public string CodEmpresa { get; set; }
        public string CodUnidadNegocio { get; set; }
        public string NroPPTO { get; set; }
        public string Anio { get; set; }
        public string CodFacultad { get; set; }
        public string CodEscuela { get; set; }
        public string CodParametriza { get; set; }
        public string NroMeta { get; set; }
        public string Descripcion { get; set; }
        public string CodEstado { get; set; }
        public DateTime FechDocumento { get; set; }
        public Int16 SituaPPTO { get; set; }
        public string Flag1 { get; set; }
        public string Falg_2 { get; set; }
        public string UserReg { get; set; }


        public string InsertExtendidoDetaPresupuesto { get; set; }



        public string Escuela { get; set; }

        public string NomLocal { get; set; }

        public string Facultad { get; set; }

        public string XmlDetaMaterial { get; set; }
    }
}

