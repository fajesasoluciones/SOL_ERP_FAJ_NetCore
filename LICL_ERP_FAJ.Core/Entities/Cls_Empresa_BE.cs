
namespace LICL_ERP_FAJ.Core.Entities
{
    public class Cls_Empresa_BE : Cls_Base_BE
    {
        
        public string COTPOOPE { get; set; }
        public string Fila { get; set; }
        public string CodEmpresa { get; set; }
        public string CodUnidadNegocio { get; set; }
        public string NombreCorto { get; set; }
        public string NombreLargo { get; set; }
        public string NumeroRuc { get; set; }
        public string Direccion { get; set; }
        /// <summary>
        /// Incluye Ubigeo al Final (para reportes)
        /// </summary>
        public string DireccionCompleta
        {
            get { return this.Direccion + " - " + Distrito + " - " + Provincia + " - " + Departamento; }
           
        }
        
        public string Telefono { get; set; }
        public string PaginaWeb { get; set; }
        public string Email { get; set; }
        public string CodUbigeo { get; set; }
        public string CodPais { get; set; }
        public string Logo { get; set; }
        //public byte[] Logo { get; set; }
        public string CodigoTipoNacionalidad { get; set; }
        public string FlagAgentePercep { get; set; }
        public string TasaPercepcionAgente { get; set; }
        public string FlagExtorno { get; set; }
        public string UsuarioIngreso { get; set; }
        public string FechaIngreso { get; set; }
        public string UsuarioModificacion { get; set; }
        public string FechaModificacion { get; set; }

        public string Urbanizacion { get; set; }
        public string Departamento { get; set; }
        public string Provincia { get; set; }
        public string Distrito { get; set; }



        public string Giro { get; set; }
    }

}

