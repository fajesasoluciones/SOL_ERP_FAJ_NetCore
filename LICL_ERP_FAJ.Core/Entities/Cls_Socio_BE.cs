using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace LICL_ERP_FAJ.Core.Entities
{
    public class Cls_Socio_BE
    {
        public string CodEmpresa { get; set; }
        public string CodSocio { get; set; }
        public string ApePat { get; set; }
        public string ApeMat { get; set; }
        public string Nombre { get; set; }
        public DateTime FechaNacimiento { get; set; }
        public string CodigoUbigeo { get; set; }
        public string Direccion { get; set; }
        public string Telefono { get; set; }
        public string Celular { get; set; }
        public string TipoDoc { get; set; }
        public string NroDoc { get; set; }
        public string Correo { get; set; }
        public string CodUsuario { get; set; }
        public string Clave { get; set; }
        public string Sexo { get; set; }
        public bool Estado { get; set; }
        public string UsrRegistra { get; set; }


        public int Fila { get; set; }

        public string Socio { get; set; }

        public string DesEstado { get; set; }
    }
}

