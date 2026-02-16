using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace LICL_ERP_FAJ.Core.Entities
{
    public class Cls_Expediente_BE
    {
        public string codempresa { get; set; }
        public string coduninegocio { get; set; }
        public string numeroexpediente { get; set; }
        public string codtramite { get; set; }
        public int aniacademico { get; set; }
        public int peracademico { get; set; }
        public string codinstitucion { get; set; }

        public string codsedeinstitucion { get; set; }

        public string codfacultad { get; set; }
        public string codescuela { get; set; }
        public string flagmesapartes { get; set; }
        public string flagmiarea { get; set; }
        public string tiposolicita { get; set; }
        public string codsolicita { get; set; }
        public string apepatsolicita { get; set; }
        public string apematsolicita { get; set; }
        public string nombresolicita { get; set; }
        public string tipodocumentosolicita { get; set; }
        public string numerodocumentosolicita { get; set; }
        public string direccionsolicita { get; set; }
        public string telefonosolicita { get; set; }
        public string emailsolicita { get; set; }
        public string asunto { get; set; }
        public DateTime fechaexpediente { get; set; }
        public DateTime fechaexamen { get; set; }
        public DateTime fechaconsejo { get; set; }
        public string tipodocumentoexpediente { get; set; }
        public string numerodocumentoexpediente { get; set; }
        public int numerofolio { get; set; }
        public string observacion { get; set; }
        public string estado { get; set; }
        public string userregistra { get; set; }
        public string ipregistra { get; set; }
        public string usermodifica { get; set; }
       
        public string ipmoifica { get; set; }
        public decimal importeaprobado { get; set; }
        public string flagsolicitudbecacredito { get; set; }


        public int ciclo { get; set; }

        public decimal costociclo { get; set; }

        public decimal importesolicitado { get; set; }

        public string EstadoSolicitud { get; set; }

        public string CodSubTipoModalidad { get; set; }
        /// <summary>
        /// Propiedad para saber si el expediente tiene un cronograma de pago. 0 - No, 1 - Si.
        /// </summary>
        public byte FlagCronograma { get; set; }
    }
}

