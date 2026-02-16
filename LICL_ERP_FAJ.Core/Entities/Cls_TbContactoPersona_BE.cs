using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace LICL_ERP_FAJ.Core.Entities
{
    public class Cls_TbContactoPersona_BE
    {
        public string CodigoEmpresa { get; set; }
        public string CodigoUnidadNegocio { get; set; }
        public string CodigoPersona { get; set; }
        public int Item { get; set; }
        public string ApePaterno { get; set; }
        public string ApeMaterno { get; set; }
        public string Nombres { get; set; }
        public string NomEntidad { get; set; }
        public DateTime FechAceptacion { get; set; }
        public DateTime FechUltimaEvaluacion { get; set; }
        public string TipCodAnalitico { get; set; }
        public bool EsCritico { get; set; }
        public string DescripProvision { get; set; }
        public string UsuarioRegistro { get; set; }
        public DateTime FechaRegistro { get; set; }
        public string UsuarioModificacion { get; set; }
        public DateTime FechaModificacion { get; set; }


        public string EsCriticoDes { get; set; }
    }
}

