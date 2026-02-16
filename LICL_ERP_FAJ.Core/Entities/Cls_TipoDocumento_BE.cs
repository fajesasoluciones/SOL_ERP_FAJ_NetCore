using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LICL_ERP_FAJ.Core.Entities
{
    public class Cls_TipoDocumento_BE
    {
        public string CodigoTipoDocumento { get; set; }

        public string Descripcion { get; set; }

        public string DescripcionCorta { get; set; }

        public string AbrevBanco { get; set; }

        public int Longitud { get; set; }

        public string Proveedores { get; set; }

        public string TeleCredito { get; set; }

        public string FElectronicaCodigo { get; set; }

        public string PersonaNatural { get; set; }

        public string PersonaJuridica { get; set; }

        public int Codigo { get; set; }

        public int Activo { get; set; }
    }
}

