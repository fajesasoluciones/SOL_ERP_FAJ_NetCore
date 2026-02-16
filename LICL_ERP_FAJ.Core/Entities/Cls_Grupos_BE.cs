using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace LICL_ERP_FAJ.Core.Entities
{
    public class Cls_Grupos_BE
    {
        public string COTPOOPE { get; set; }
        public string Fila { get; set; }
        public string CodEmpresa { get; set; }
        public string CodFamilia { get; set; }
        public string CodSubFamilia { get; set; }
        public string CodGrupo { get; set; }
        public string Descripl { get; set; }
        public string Descrip { get; set; }
        public string Estado { get; set; }
        public string UserReg { get; set; }
        public string UserMod { get; set; }
        public string FechReg { get; set; }
        public string FechMod { get; set; }

        public class Cls_SubGrupo_BE
        {
            public Cls_Grupos_BE grupos { get; set; }
            public string Fila { get; set; }
            public string COTPOOPE { get; set; }
            public string CodEmpresa { get; set; }
            public string CodFamilia { get; set; }
            public string CodSubFamilia { get; set; }
            public string CodGrupo { get; set; }
            public string CodSubGrupo { get; set; }
            public string Descripl { get; set; }
            public string Descrip { get; set; }
            public string Estado { get; set; }
            public string UserReg { get; set; }
            public string UserMod { get; set; }
            public string FechReg { get; set; }
            public string FechMod { get; set; }

        }
    }
}

