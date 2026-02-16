using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace LICL_ERP_FAJ.Core.Entities
{
    public class Cls_HiPresupuestoDeta_BE
    {
        public string CodEmpresa { get; set; }
        public string CodUnidadNegocio { get; set; }
        public string NroPPTO { get; set; }
        public string Anio { get; set; }
        public string CodFacultad { get; set; }
        public string CodEscuela { get; set; }
        public string CodParametriza { get; set; }
        public string NroMeta { get; set; }
        public int Item { get; set; }
        public string CodGasto { get; set; }
        public string CodTipoGasto { get; set; }
        public string CodUniMed { get; set; }
        public decimal Monto { get; set; }
        public DateTime FechPPTO { get; set; }
        public string UserReg { get; set; }


        public string Gasto { get; set; }

        public string TipoGasto { get; set; }

        public string UniMed { get; set; }

        public DateTime FechDocumento { get; set; }

        public byte CodEstado { get; set; }

        public string Estado { get; set; }

        public string CodSubTipoGasto { get; set; }

        public string SubTipoGasto { get; set; }

        public string DesActividad { get; set; }

        public string Responsable { get; set; }

        public string Nro { get; set; }

        public string PE_I { get; set; }

        public string PE_II { get; set; }

        public string PE_III { get; set; }

        public string PE_IV { get; set; }

        public string CodParametrizaCabe01 { get; set; }

        public string DesActividadCabe01 { get; set; }

        public string CodParametrizaCabe02 { get; set; }

        public string DesActividadCabe02 { get; set; }

        public Cls_HiPresupuestoDeta_BE()
        {
            DetaMaterial = new List<Cls_HiPPTODetaMaterial_BE>();
        }

        public List<Cls_HiPPTODetaMaterial_BE> DetaMaterial { get; set; }
    }
}

