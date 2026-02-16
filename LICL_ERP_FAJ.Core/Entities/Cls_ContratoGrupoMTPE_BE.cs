using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LICL_ERP_FAJ.Core.Entities
{
    public class Cls_ContratoGrupoMTPE_BE
    {
        public string EnvioMTPE { get; set; }

        public string GrupoMTPE { get; set; }

        public Cls_ModalidadContrato_BE ModalidadContrato { get; set; }

        public string NumeroExpediente { get; set; }

        public string  Descripcion { get; set; }

        public string DireccionReginal { get; set; }

        public string ZonaTrabajo { get; set; }

        public DateTime FechaPresentacion { get; set; }

        public string Empaquetar { get; set; }

        public string UsuarioRegistra { get; set; }

        public DateTime FechaRegistra { get; set; }

        public string UsuarioModifica { get; set; }

        public DateTime FechaModifica { get; set; }
    }
}

