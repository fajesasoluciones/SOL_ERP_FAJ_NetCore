using LICL_ERP_FAJ.Core.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LICL_ERP_FAJ.Core.Entities
{
    public class Cls_LocalSeguridad_BE : Cls_Common_BE
    {

        public string IdLocal { get; set; }
        public string IdContrato { get; set; }
        public string DireccionServicio { get; set; }
        public string Coordenada { get; set; }
        public int CantidadAgentesLocal { get; set; }
        public string horaEntrada { get; set; }
        public string horaSalida { get; set; }
        public string HoraInicioRefrigerio { get; set; }
        public string HoraFinRefrigerio { get; set; }
        public Cls_ContratoSeguridad_BE Contrato { get; set; }

    }

    public class Cls_RemuneracionxEscala_BE : Cls_Common_BE
    {

        public string IdLocal { get; set; }
        public string IdContrato { get; set; }
        public string idTipoEscala { get; set; }
        public string TipoEscala { get; set; }
        public string idEscalaRemunerativa { get; set; }
        public string EscalaRemunerativa { get; set; }
        public double Valor { get; set; }
        public Cls_ContratoSeguridad_BE Contrato { get; set; }

    }

}

