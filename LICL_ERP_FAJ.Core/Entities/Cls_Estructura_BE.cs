using LICL_ERP_FAJ.Core.Common;
using System;

namespace LICL_ERP_FAJ.Core.Entities
{
    public class Cls_Estructura_BE : Cls_Common_BE
    {
        public string CodigoEstructura { get; set; }

        public string Descripcion { get; set; }

        public string Dependencia { get; set; }

        public Cls_TipoEstructura_BE TipoEstructura { get; set; }
        public Cls_Persona_BE Persona { get; set; }
        public Cls_Estructura_BE DependenciaModel { get; set; }

        public string TipoEstructuraCategoria { get; set; }

        public string Responsable { get; set; }

        public string TelefonoFijo { get; set; }

        public string TelefonoCelular { get; set; }

        public int Activo { get; set; }

        public string DescripcionCorta { get; set; }

        public string DescripcionSimple { get; set; }

        public string DescripcionAnr { get; set; }

        public string DescripcionMinuscula { get; set; }

        public string Abreviatura { get; set; }

        public string Email { get; set; }

        public string Direccion { get; set; }

        public DateTime FechaRegistro { get; set; }

        public string UsuarioRegistro { get; set; }

        public string AbreviaCodigo { get; set; }

        public string CodigoIG { get; set; }

        public string TipoEstructuraPresupuestal { get; set; }

        public int OrdenarPresupuesto { get; set; }

        public string SuperEstructura { get; set; }

        public string TituloAcademicoMasculino { get; set; }

        public string TituloAcademicoFemenino { get; set; }

        public string Locales { get; set; }

        public string CentroCosto { get; set; }

        public string Academico { get; set; }

        public string Resolucion { get; set; }

        public string ExcluuirBecas { get; set; }

        public string Vigente { get; set; }

        public string NombreGrado { get; set; }

        public string DocumentoResolucion { get; set; }
    }
}

