using LICL_ERP_FAJ.Core.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LICL_ERP_FAJ.Core.Entities
{
    public class Cls_CargoEstructura_BE: Cls_Common_BE
    {
        public string CodigoCargoEstructura { get; set; }

        public Cls_Sede_BE sede { get; set; }

        public Cls_Estructura_BE Estructura { get; set; }

        public Cls_Cargo_BE Cargo { get; set; }

        public string Descripcion { get; set; }

        public string Funciones { get; set; }

        public string Multiple {  get; set; }

        public string JefeUnidad { get; set; }

        public string JefeUnidadSede { get; set; }

        public string Adjunto { get; set; }

        public string CargoConfianza { get; set; }

        public string Academico { get; set; }

        public string PlanOperativo { get; set; }

        public string Tramite { get; set; }

        public string Activo { get; set; }

        public string Perfil { get; set; }

        
    }
}

