using LICL_ERP_FAJ.Core.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LICL_ERP_FAJ.Core.Entities
{
    public class Cls_Persona_BE : Cls_Common_BE

    {
        public string Ubigeo { get; set; }
        public string Rubro { get; set; }
        public string persona { get; set; }
        public string apellidopaterno { get; set; }
        public string apellidomaterno { get; set; }
        public string primernombre { get; set; }
        public string segundonombre { get; set; }
        public string nombrecompleto { get; set; }
        public string apellidopaternoacademico { get; set; }
        public string apellidomaternoacademico { get; set; }
        public string primernombreacademico { get; set; }
        public string segundonombreacademico { get; set; }
        public string nombrecompletoacademico { get; set; }
        public int varon { get; set; }
        public int isUsuario { get; set; }
        public string actualizadatos { get; set; }
        public DateTime fechaactualizadatos { get; set; }
        public string usuarioclave { get; set; }
        public DateTime fechanacimiento { get; set; }
        public string direccion { get; set; }
        public string email { get; set; }
        public string telefono { get; set; }
        public string celular { get; set; }
        public Cls_TipoDocumento_BE Tipodocumento { get; set; }
        public string estadocivil { get; set; }
        public string niveleducativo { get; set; }
        public Cls_TipoVia_BE Tipovia { get; set; }
        public string via { get; set; }
        public Cls_TipoZona_BE Tipozona { get; set; }
        public string zona { get; set; }
        public Cls_Pais_BE Pais { get; set; }
        public string departamentonacimiento { get; set; }
        public string provincianacimiento { get; set; }
        public string distritonacimiento { get; set; }
        public Cls_Ubigeo_BE Departamento { get; set; }
        public Cls_Ubigeo_BE Provincia { get; set; }
        public Cls_Ubigeo_BE Distrito { get; set; }
        public string numerodocumento { get; set; }
        public string usuario { get; set; }
        public string password { get; set; }
        public string fecharegistro { get; set; }
        public string usuarioregistro { get; set; }
        public string cambiosuclave { get; set; }
        public string googlemail { get; set; }
        public string idgoogle { get; set; }
        public string aspirante { get; set; }
        public string paisnacimiento { get; set; }
        public string tiposangre { get; set; }
        public string bonodesarrollo { get; set; }
        public string tipodiscapacidad { get; set; }
        public string porcentaje { get; set; }
        public string numerocarnet { get; set; }
        public string identificacionetnica { get; set; }
        public string referenciadireccion { get; set; }
        public int nrocasa { get; set; }
        public string numerovia { get; set; }
        public int id_niveleducativopadre { get; set; }
        public int id_ocupacionpadre { get; set; }
        public int id_personaconvive { get; set; }
        public int id_financiamiento { get; set; }
        public string fallecio { get; set; }
        public string foto { get; set; }
        public string fechaultimologeo { get; set; }
        public Cls_Representante_BE RepresentanteLegal { get; set; }
        public string COTPOOPE { get; set; }
        public string Fila { get; set; }
        public string CodigoEmpresa { get; set; }
        public string CodigoUnidadNegocio { get; set; }
        public string CodigoPersona { get; set; }
        public string CodigoTipoDocumento { get; set; }
        public string CodigoTipoReferente { get; set; }
        public string CodigoTipoPersona { get; set; }
        public string CodigoTipoNacionalidad { get; set; }
        public string PrimerNombre { get; set; }
        public string SegundoNombre { get; set; }
        public string PrimerApellido { get; set; }
        public string SegundoApellido { get; set; }
        public string NombreEntidad { get; set; }

    
        public string ApePaternoContacto { get; set; }
        public string ApeMaternoContaco { get; set; }
        public string NombresContacto { get; set; }
        public string NomEntidadContacto { get; set; }
        public DateTime FechAceptacion { get; set; }
        public DateTime FechUltimaEvaluacion { get; set; }
        public string TipCodAnalitico { get; set; }
        public string DescripProvision { get; set; }
        public string EsCritico { get; set; }
        public string Observacion { get; set; }

        public string NumeroDocumento { get; set; }
        public string CodigoUbigeo { get; set; }
        public string DireccionFacturacion { get; set; }
        public string DireccionEntrega { get; set; }
        public string CodigoRubro { get; set; }
        public string CodigoGrupoPersona { get; set; }
        public string Referencia { get; set; }
        public string Telefono { get; set; }
        public string Fax { get; set; }
        public string Email { get; set; }
        public string FlagAfectoRetencion { get; set; }
        public string FlagAfectoDetraccion { get; set; }
        public string FlagAfectoPercepcion { get; set; }
        public string CodigoFormaPago { get; set; }
        public string CodigoPais { get; set; }
        public string TipoRegistro { get; set; }
        public string UsuarioRegistro { get; set; }
        public string FechaRegistro { get; set; }
        public string CodigoEstado { get; set; }
        public string DescripEstado { get; set; }
        public string FlagExtorno { get; set; }
        public string CodigoListaPrecio { get; set; }
        public string NombreORazonSocial { get; set; }
        public int Sexo { get; set; }

    }
    public class Cls_Representante_BE : Cls_Common_BE
    {
        public string DireccionesPersona { get; set; }
        public string ListaContactos { get; set; }
        public string ListaTelefonos { get; set; }


        public string proveedor { get; set; }
        public string persona { get; set; }
        public string representantelegal { get; set; }
        public string mailrepresentante { get; set; }
        public string telefonorepresentante { get; set; }
        public string tipodocumento { get; set; }
        public string numerodocumento { get; set; }
        public string usuariobaja { get; set; }
        public string fechabaja { get; set; }
        public string comentario { get; set; }
        public string cargorepresentante { get; set; }
        public string clave { get; set; }
        public string NOMBRECOMPLETO
        { get; set; }

    }
    public class Cls_CuentaBancaria_BE : Cls_Common_BE
    {
        public string proveedor { get; set; }
        public string persona { get; set; }
        public string item { get; set; }
        public string banco { get; set; }
        public string tipocuenta { get; set; }
        public string moneda { get; set; }
        public string nrocuenta { get; set; }
        public string nrocuentacci { get; set; }
        public string predeterminado { get; set; }
        public Cls_Banco_BE Banco { get; set; }
        public Cls_TipoCuenta_BE TipoCuenta { get; set; }
        public Cls_Moneda_BE Moneda { get; set; }


    }
    public class Cls_Contacto_BE : Cls_Common_BE
    {
        public string proveedor { get; set; }
        public string persona { get; set; }
        public string item { get; set; }
        public string tipocontacto { get; set; }
        public string tipocontactoDescrip { get; set; }
        public string nombrecontacto { get; set; }
        public string mailcontacto { get; set; }
        public string celularcontacto { get; set; }
        public string celular02 { get; set; }
        public string celular03 { get; set; }
        public string predeterminado { get; set; }

    }
    public class Cls_SituacionProveedor_BE : Cls_Common_BE
    {
        public string proveedor { get; set; }
        public string persona { get; set; }
        public string item { get; set; }
        public string motivosancion { get; set; }
        public string fechainicio { get; set; }
        public string fechatermino { get; set; }
        public string observacion { get; set; }
        public string usuario { get; set; }
        public string fecharegistro { get; set; }
        public Clss_MotivoSancionProveedor_BE MotivoSancion { get; set; }
        public string Condicion { get; set; }

        public string CodAlterno { get; set; }
        public string ApellidoPaterno { get; set; }
        public string ApellidoMaterno { get; set; }
        public Cls_TipoDocumento_BE TipoDocumento { get; set; }
       
    }
    public class Cls_RubroProveedor_BE : Cls_Common_BE
    {
        public string proveedor { get; set; }
        public string persona { get; set; }
        public string especifica { get; set; }
        public Cls_Especifica_BE Especifica { get; set; }


    }
}
