using System;

namespace LICL_ERP_FAJ.Core.Entities
{
    public class Cls_Sede_BE
    {
        public string CodigoSede { get; set; }

        public string Descripcion { get; set; }

        public Cls_Ubigeo_BE Departamento { get; set; }

        public Cls_Ubigeo_BE Provincia { get; set; }

        public Cls_Ubigeo_BE Distrito { get; set; }

        public int Activo { get; set; }

        public string Direccion { get; set; }

        public string Responsable { get; set; }

        public string Correo { get; set; }

        public string Telefono { get; set; }

        public string Identificador { get; set; }

        public string Defecto { get; set; }

        public string DescripcionCorta { get; set; }

        public string CodigoIdentificacion { get; set; }

        public string Abreviatura { get; set; }

        public string UsuarioCreacion { get; set; }

        public DateTime FechaCreacion { get; set; }

        public string UsuarioModifica { get; set; }

        public DateTime FechaModifica { get; set; }
    }
}

