using LICL_ERP_FAJ.Core.Common;
using System;
using System.Runtime.Remoting;

namespace LICL_ERP_FAJ.Core.Entities
{
    public class Cls_Trabajador_BE : Cls_Common_BE
    {
        public int numRow { get; set; }

        public string CodigoTrabajador { get; set; }

        public Cls_TipoTrabajador_BE TipoTrabajador { get; set; }

        public Cls_CategoriaTrabajador_BE CategoriaTrabajador { get; set; }

        public DateTime FechaIngreso { get; set; }

        public DateTime FechaCese { get; set; }

        public Cls_Persona_BE Persona { get; set; }

        public Cls_SituacionTrabajador_BE SituacionTrabajador { get; set; }

        public Cls_CondicionLaboral_BE CondicionLaboral { get; set; }
        public Cls_ContratoSeguridad_BE ContratoSeguridad { get; set; }
        public string id_contrato { get; set; }
        public Cls_CategoriaContrato_BE CategoriaContrato { get; set; }
        public string id_local { get; set; }
        public string idEstructura { get; set; }
        public string idTipoEscala { get; set; }
        public Cls_LocalSeguridad_BE LocalSeguridad { get; set; }
        public Cls_CargoEstructura_BE CargoEstructura { get; set; }
         public Cls_EscalaRemunerativa_BE EscalaRemunerativa { get; set; }
        public Cls_Sede_BE Sede { get; set; }
        public Cls_AsistHorario_BE Horario { get; set; }
        public Cls_AsistHorario_BE HorarioRefrigerio { get; set; }
        public string TituliAbreviado { get; set; }
        public Cls_Banco_BE banco_haberes { get; set; }

        public Cls_Banco_BE banco_cts { get; set; }

        public Cls_TipoPago_BE TipoPago { get; set; }

        public Cls_Afp_BE Afp { get; set; }
        public Cls_TipoComision_BE TipoComision { get; set; }
        public Cls_Moneda_BE monedacts { get; set; }
        public string cuentahaberes { get; set; }
        public string cuentacts { get; set; }
        public DateTime fechainscripcionregimen { get; set; }
    }
}

