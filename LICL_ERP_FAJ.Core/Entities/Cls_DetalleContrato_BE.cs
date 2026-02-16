using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LICL_ERP_FAJ.Core.Common;

namespace LICL_ERP_FAJ.Core.Entities
{
    public class Cls_DetalleContrato_BE : Cls_Common_BE
    {
        //public Cls_Trabajador_BE Trabajador { get; set; }
        public Cls_Contrato_BE Contrato { get; set; }

        //public string Contrato { get; set; }

        public int indice { get; set; }
        public string Adenda { get; set; }

        public Cls_TipoContrato_BE TipoContrato { get; set; }

        public Cls_ModeloContrato_BE ModeloContrato { get; set; }

        public Cls_CategoriaContrato_BE CategoriaContrato { get; set; }

        public Cls_Sede_BE Sede { get; set; }

        public Cls_Estructura_BE Estructura { get; set; }

        public Cls_Semestre_BE Semestre { get; set; }

        public int HorasLectivas { get; set; }

        public Cls_CategoriaHoraDocente_BE CategoriaCosto { get; set; }

        public decimal Costo { get; set; }  

        public Cls_EscalaRemunerativa_BE EscalaRemunerativa { get; set; }

        public int ResolucionContrato { get; set; }

        public string  ResolucionCostoVida { get; set; }

        public int CursoCategoria { get; set; }

        public DateTime FechaInicio { get; set; }

        public DateTime FechaTermino { get; set; }

        public DateTime FechaFirma { get; set; }

        public string Vigente { get; set; }

        public Cls_ContratoGrupoMTPE_BE ContratoGrupoMTPE { get; set; }

        public string ContratoEstado { get; set; }
        public string nomcurso { get; set; }
        public string  Estado { get; set; }
    }
}

