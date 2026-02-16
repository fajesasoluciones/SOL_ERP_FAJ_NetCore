using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace LICL_ERP_FAJ.Core.Entities
{
    public class Cls_DocPorTerminal_BE
    {
        public string COTPOOPE { get; set; }
        public int Fila { get; set; }
        public string CodEmpresa { get; set; }
        public string CodUnidadNegocio { get; set; }
        public Int32 Item { get; set; }
        public string CodTerminal { get; set; }
        public string CodDocumento { get; set; }
        public string SerieDocumento { get; set; }
        public string NroDocIni { get; set; }
        public string NroDocAct { get; set; }
        public string NroDocFin { get; set; }
        public string CodFormato { get; set; }
        public string FlagExtorno { get; set; }
        public string CoModulo { get; set; }
        public string CodEstado { get; set; }
        public string UserReg { get; set; }

        public string NroDocIniOri { get; set; }

        public string NroDocFinOri { get; set; }

        public string DescripEstado { get; set; }

        public string Documento { get; set; }
    }
}

