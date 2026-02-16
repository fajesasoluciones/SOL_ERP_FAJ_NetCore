using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace LICL_ERP_FAJ.Core.Entities
{
    public class Cls_Empleado_BE
    {
        public string COTPOOPE { get; set; }
        public string Fila { get; set; }
        public string CodEmpresa { get; set; }
        public string CodUnidadNegocio { get; set; }

        public string CodEmpleado { get; set; }
        public string ApePat { get; set; }
        public string Apemat { get; set; }
        public string Nombre { get; set; }
        public DateTime FechaNacimiento { get; set; }
        public string Direccion { get; set; }

        public string Telefono1 { get; set; }
        public string Telefono2 { get; set; }
        public string Nextel { get; set; }
        public string Celular { get; set; }
        public string Glosa { get; set; }

        public string TipoDoc { get; set; }
        public string NroDoc { get; set; }
        public string MIL { get; set; }
        public string CorreoIns { get; set; }
        public string CorreoPer { get; set; }
        public string CodUsuario { get; set; }
        public string Clave { get; set; }
        public string IPPSNU { get; set; }
        public string Sexo { get; set; }
        public string Profesion { get; set; }
        public string Cargo { get; set; }
        public string DescCargo { get; set; }
        public DateTime FechaIngreso { get; set; }
        public string CodCCosto { get; set; }
        public string Estado { get; set; }
        public string FACUL1 { get; set; }
        public string FACUL2 { get; set; }
        public string UsrRegistra { get; set; }
        public string TipoEmp { get; set; }
        public string DescripEstado { get; set; }

        public string NOMBRECOMPLETO
        {
            get
            {
                return String.Format("{0}  {1} , {2}", this.ApePat, this.Apemat, this.Nombre);
            }
        }

        public Cls_Empleado_BE()
        {

        }

        /*********************************************************************************************************************
        *  *******************************  DATOS DE TRABAJADOR DE PLANILLA **************************************************
        * *******************************************************************************************************************/

        public class Ent_Empleado_Planilla
        {
            public Cls_Empleado_BE ent_Empleado { get; set; }
            public Ent_Empleado_Planilla()
            {
                ent_Empleado = new Cls_Empleado_BE();
            }

            public string codEmp { get; set; }
            public string codTrabajador { get; set; }
            public string apellidoPaterno { get; set; }
            public string apellidoMaterno { get; set; }
            public string nombres { get; set; }
            public string nombreCompleto { get; set; }
            public string codTipoDoc { get; set; }
            public string desTipoDoc { get; set; }
            public string nroDocumento { get; set; }
            public string sexo { get; set; }
            public string direccion { get; set; }
            public string codUbigeo { get; set; }
            public string departamento { get; set; }
            public string provincia { get; set; }
            public string distrito { get; set; }
            public string telDomicilio { get; set; }
            public string telCelular { get; set; }
            public string codSisPen { get; set; }
            public string desSisPen { get; set; }
            public string nroDocPen { get; set; }
            public string codSisSalud { get; set; }
            public string desSisSalud { get; set; }
            public string nroDocSalud { get; set; }
            public string codOcupacion { get; set; }
            public string desOcupacion { get; set; }
            public string codEstadoCivil { get; set; }
            public string desEstadoCivil { get; set; }
            public string codNivel { get; set; }
            public string desNivel { get; set; }
            public DateTime fechaNac { get; set; }
            public string anulado { get; set; }
            public DateTime fecUltIngreso { get; set; }
            public string codTipoTra { get; set; }
            public string codNacionalidad { get; set; }
            public string essaludVida { get; set; }
            public string domiciliado { get; set; }
            public string codTipoVia { get; set; }
            public string nombreVia { get; set; }
            public string numeroVia { get; set; }
            public string interior { get; set; }
            public string codTipoZona { get; set; }
            public string nombreZona { get; set; }
            public string referencia { get; set; }
            public string email { get; set; }
            public string nroLicenciaConducir { get; set; }
            public string vigenciaLicenciaCon { get; set; }
            public string rutaFoto { get; set; }



        }
        /// <summary>
        /// Autorizacion de Descuento
        /// </summary>
        public bool AutDsto { get; set; }
    }
}

