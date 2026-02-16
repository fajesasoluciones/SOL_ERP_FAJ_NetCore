using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace LICL_ERP_FAJ.Core.Entities
{
    public class Ent_Sistema_BE : Ent_Usuario_BE
    {
        string _CodSis = "";
        public string Cod_Sistema
        {
            get { return _CodSis; }
            set { _CodSis = value; }
        }
        string _DesSis = "";
        public string Des_Sistema
        {
            get { return _DesSis; }
            set { _DesSis = value; }
        }

    }
}

