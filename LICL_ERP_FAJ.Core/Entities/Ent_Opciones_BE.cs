using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace LICL_ERP_FAJ.Core.Entities
{
    public class Ent_Opciones_BE : Ent_Modulo_BE 
    {
        string _CodObj = "";
        public string Cod_Objeto
        {
            get { return _CodObj; }
            set { _CodObj = value; }
        }

        string _TipObj = "";
        public string TipoObjeto
        {
            get { return _TipObj; }
            set { _TipObj = value; }
        }

        int _Nivel = 0;
        public int Nivel
        {
            get { return _Nivel; }
            set { _Nivel = value; }
        }

        int _SecPri = 0;
        public int Sec_Principal
        {
            get { return _SecPri; }
            set { _SecPri = value; }
        }

        string _Obj = "";
        public string Objeto
        {
            get { return _Obj; }
            set { _Obj = value; }
        }

        int _Sec = 0;
        public int Secuencia
        {
            get { return _Sec; }
            set { _Sec = value; }
        }

        string _Ident = "";
        public string Identificador
        {
            get { return _Ident; }
            set { _Ident = value; }
        }

        string _DesObj = "";
        public string Des_Objeto
        {
            get { return _DesObj; }
            set { _DesObj = value; }
        }

        int _SecDep = 0;
        public int Sec_Dependiente
        {
            get { return _SecDep; }
            set { _SecDep = value; }
        }

        bool _EstPrfOpc = false;
        public bool Est_OpcionPerfil
        {
            get { return _EstPrfOpc; }
            set { _EstPrfOpc = value; }
        }

        bool _EstUsrOpc = false;
        public bool Est_OpcionUsuario
        {
            get { return _EstUsrOpc; }
            set { _EstUsrOpc = value; }
        }

    }
}

