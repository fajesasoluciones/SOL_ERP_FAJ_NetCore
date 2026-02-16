using System;

namespace LICL_ERP_FAJ.Core.Entities
{
    public class Cls_TipoEstructura_BE
    {
        public string CodigoTipoEstructura { get; set; }

        public string Descripcion { get; set; }

        public int Activo { get; set; }

        public string Academico { get; set; }

        public string Mostrar { get; set; }

        public int Orden { get; set; }

        public string Grado { get; set; }

        public string AplicaCategoria { get; set; }

        public string UsuarioCreacion { get; set; }

        public DateTime FechaCreacion { get; set; }

        public string UsuarioModifica { get; set; }

        public DateTime FechaModifica { get; set; }
    }
}

