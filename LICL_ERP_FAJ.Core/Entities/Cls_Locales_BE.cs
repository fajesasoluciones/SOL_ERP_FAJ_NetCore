using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace LICL_ERP_FAJ.Core.Entities
{
    public class Cls_Locales_BE
    {
        public string CodTipoFac { get; set; }
        public string NomTipoFac { get; set; }
        public string CodTipoEsc { get; set; }
        public string NomTipoEsc { get; set; }

        public string CodSedesBus { get; set; }
        public string NomSedesBus { get; set; }

        public string CodSedes { get; set; }
        public string NomSedes { get; set; }


        public string CodEmpresa { get; set; }
        private string _TipoCon;

        public string TipoCon
        {
            get { return _TipoCon; }
            set { _TipoCon = value; }
        }

        private string _TipoBus;

        public string TipoBus
        {
            get { return _TipoBus; }
            set { _TipoBus = value; }
        }

        private string _local;

        public string local
        {
            get { return _local; }
            set { _local = value; }
        }

        private string _NroFilas;

        public string NroFilas
        {
            get { return _NroFilas; }
            set { _NroFilas = value; }
        }

        private string _CodLocal;

        public string CodLocal
        {
            get { return _CodLocal; }
            set { _CodLocal = value; }
        }

        private string _NomLocal;

        public string NomLocal
        {
            get { return _NomLocal; }
            set { _NomLocal = value; }
        }

        private string _DirLocal;

        public string DirLocal
        {
            get { return _DirLocal; }
            set { _DirLocal = value; }
        }

        private string _CodDepa;

        public string CodDepa
        {
            get { return _CodDepa; }
            set { _CodDepa = value; }
        }

        private string _CodProv;

        public string CodProv
        {
            get { return _CodProv; }
            set { _CodProv = value; }
        }

        private string _CodDist;

        public string CodDist
        {
            get { return _CodDist; }
            set { _CodDist = value; }
        }

        private int _Estado;

        public int Estado
        {
            get { return _Estado; }
            set { _Estado = value; }
        }
        private string _EstadoS;

        public string EstadoS
        {
            get { return _EstadoS; }
            set { _EstadoS = value; }
        }

        private string _Opt;

        public string Opt
        {
            get { return _Opt; }
            set { _Opt = value; }
        }

        private string _Result;

        public string Result
        {
            get { return _Result; }
            set { _Result = value; }
        }

        private string _UsrRegistra;

        public string UsrRegistra
        {
            get { return _UsrRegistra; }
            set { _UsrRegistra = value; }
        }
        private string _UsrModifica;

        public string UsrModifica
        {
            get { return _UsrModifica; }
            set { _UsrModifica = value; }
        }

        private string _NomDep;

        public string NomDep
        {
            get { return _NomDep; }
            set { _NomDep = value; }
        }

        private string _NomProv;

        public string NomProv
        {
            get { return _NomProv; }
            set { _NomProv = value; }
        }

        private string _NomDist;

        public string NomDist
        {
            get { return _NomDist; }
            set { _NomDist = value; }
        }

        private string _CodLcl;

        public string CodLcl
        {
            get { return _CodLcl; }
            set { _CodLcl = value; }
        }

        public string CodEmpleado { get; set; }

        public string CodUniNegocio { get; set; }
        public string DesLargaUniNegocio { get; set; }
        public string DesCortaUniNegocio { get; set; }

        public string CodTipoAmbiente { get; set; }
        public string DesLargaTipoambiente { get; set; }
        public string DesCortaTipoAmbiente { get; set; }

        public string CodSede { get; set; }





    }
}

