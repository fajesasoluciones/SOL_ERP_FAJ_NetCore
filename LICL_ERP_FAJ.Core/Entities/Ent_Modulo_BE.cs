using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace LICL_ERP_FAJ.Core.Entities
{
    public class Ent_Modulo_BE : Ent_Sistema_BE
    {
        string _CodMod = "";
        public string Cod_Modulo
        {
            get { return _CodMod; }
            set { _CodMod = value; }
        }

        string _DesMod = "";
        public string Des_Modulo
        {
            get { return _DesMod; }
            set { _DesMod = value; }
        }
       
    }
    }

