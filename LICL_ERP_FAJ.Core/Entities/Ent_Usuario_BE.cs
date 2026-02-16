using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace LICL_ERP_FAJ.Core.Entities
{
    public class Ent_Usuario_BE
    {
        string _CodEmp = "";
        public string Cod_Empresa
        {
            get { return _CodEmp; }
            set { _CodEmp = value; }
        }
        string _codUninegocio = "";
        public string codUninegocio
        {
            get { return _codUninegocio; }
            set { _codUninegocio = value; }
        }
        
        string _CodUsr = "";
        public string Cod_Usuario
        {
            get { return _CodUsr; }
            set { _CodUsr = value; }
        }
        string _NomUsr = "";
        public string Nom_Usuario
        {
            get { return _NomUsr; }
            set { _NomUsr = value; }
        }
        string _CodEmpl = "";
        public string Cod_Empleado
        {
            get { return _CodEmpl; }
            set { _CodEmpl = value; }
        }
        string _CodPrf = "";
        public string Cod_Perfil
        {
            get { return _CodPrf; }
            set { _CodPrf = value; }
        }
        string _DesPrf = "";
        public string Des_Perfil
        {
            get { return _DesPrf; }
            set { _DesPrf = value; }
        }

        string _PasUsr = "";
        public string Password
        {
            get { return _PasUsr; }
            set { _PasUsr = value; }
        }

        string _EstUsr = "";
        public string Est_Usuario
        {
            get { return _EstUsr; }
            set { _EstUsr = value; }
        }

        string _CarUsr = "";
        public string Cargo_Usuario
        {
            get { return _CarUsr; }
            set { _CarUsr = value; }
        }
        string _SedeNom = "";
        public string SedeNom
        {
            get { return _SedeNom; }
            set { _SedeNom = value; }
        }
        

    }
}

