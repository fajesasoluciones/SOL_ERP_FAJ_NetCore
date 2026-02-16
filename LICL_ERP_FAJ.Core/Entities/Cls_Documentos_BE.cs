using System;

namespace LICL_ERP_FAJ.Core.Entities
{
    public class Cls_Documentos_BE : Cls_Base_BE
    {
        public string CodDocumento { get; set; }
        public string CodDoc02 { get; set; }
        public string TipoDocumento { get; set; }
        public DateTime FechaVigencia { get; set; }
        public string SerieDocumento { get; set; }

        public string NroDocIni { get; set; }
        public string NroDocAct { get; set; }
        public string NroDocFin { get; set; }
        public int Quedan { get; set; }
        public string UserDocAct { get; set; }
        public string Descrip { get; set; }
        public string Estado { get; set; }
        public string DescripEstado { get; set; }
        public string FlagExtorno { get; set; }
    }
}

