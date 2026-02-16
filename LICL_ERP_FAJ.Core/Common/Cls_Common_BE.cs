// using Microsoft.Practices.EnterpriseLibrary.Data;
using System;

namespace LICL_ERP_FAJ.Core.Common
{
    public class Cls_Common_BE
    {
        public string activo { get; set; }
        public string activoID { get; set; }
        public string usuariocrea { get; set; }
        public DateTime fechacrea { get; set; }
        public string usuariomodifica { get; set; }
        public DateTime fechamodifica { get; set; }
        public string flag { get; set; }
        public string Correlativo { get; set; }
        // public static Database database { get; set; }
        public string CodUnidadNegocio { get; set; }
        public string CodEmpresa { get; set; }
        public int TotalFilas { get; set; } // Added for Pagination

        //====================== BOTONES ==================================
        public string btnAdicionar { get; set; }
        public string btnEliminar  { get; set; }
        public string btnEditar{ get; set; }
        public string btnAutorizar { get; set; }
        public string btnLocalidad { get; set; }
        public string btnCentroCosto { get; set; }
        public string btnSubirImagen { get; set; }
        public string btnVerImagen { get; set; }
        public string btnVerDetalle { get; set; }
        public string btnUnidadOperativa { get; set; }
        public string btnProcesarCentroCosto { get; set; }
        public string checkbox { get; set; }
        public string text { get; set; }

        public string btnVerContratos { get; set; }
        
        // Mtodo privado para construir el HTML del botn
        private string GenerarBoton(string icono, string color, string titulo, string claseCss)
        {
            return $"<a href='#'>" +
                   $"<strong style='font-size:24px;color: {color};' " +
                   $"title='{titulo}' data-toggle='modal' data-backdrop='static' " +
                   $"class='fa {icono} {claseCss}'></strong></a>";
        }
        public string GenerarEstados(string activoID, string activo)
        {
            var btn = activoID == "1" ? "success" : "danger";
            return $"<span class='badge bg-{btn}'>{activo}</span>";
        }
        public string ValidarValorCheck(string check)
        {
            var btn = check == "1" ? "success" : "danger";
            var ValorVisual = check == "1" ? "SI" : "NO";
            return $"<span class='badge bg-{btn}'>{ValorVisual}</span>";
        }
        // Botn Editar
        public string GenerarBotonEditar(string claseCss)
        {
            return GenerarBoton("fa-pencil-alt", "#20512b", "EDITAR REGISTRO", claseCss);
        }
        // Botn Adicionar
        public string BotonAdicionar(string claseCss)
        {
            return GenerarBoton("fa fa-plus", "#20512b", "AGREGAR REGISTRO", claseCss);
        }

        // Botn Editar
        public string GenerarBotonVerDetalle(string claseCss)
        {
            return GenerarBoton("fa-list-ol", "#20512b", "DETALLE REGISTRO", claseCss);
        }

        // Botn Eliminar
        public string GenerarBotonEliminar(string claseCss)
        {
            return GenerarBoton("fa-times-circle", "red", "ELIMINAR REGISTRO", claseCss);
        }

        public string GenerarBotonUbigeo(string claseCss)
        {
            return GenerarBoton("fa fa-map-marker", "#20512b", "REGISTRAR LOCALIDAD", claseCss);
        }

        public string GenerarBotonAutorizar(string claseCss)
        {
            return GenerarBoton("fa fa-check-square", "#20512b", "AUTORIZAR REGISTRO", claseCss);
        }

        // Botn Centro de Costo
        public string GenerarBotonCentroCosto(string claseCss)
        {
            return GenerarBoton("fa-university", "#b86969", "CENTRO COSTO", claseCss);
        }
        // Botn Subir Iamgen
        public string GenerarBotonSubirImagen(string claseCss)
        {
            return GenerarBoton("fa fa-upload", "#2E8B57", "ADJUNTAR", claseCss);
        }
        // Botn Ver Iamgen
        public string GenerarBotonVerImagen(string claseCss)
        {
            return GenerarBoton("fa fa-file-image", "#1E90FF", "VER IMAGEN", claseCss);
        }
        // Botn Unidad Operativa
        public string GenerarBotonUnidadOperativa(string claseCss)
        {
            return GenerarBoton("fa-search", "#4f769d", "CARGOS POR UNIDAD ADMINISTRATIVA", claseCss);
        }

        // Botn Procesar Centro de Costo
        public string GenerarBotonProcesarCentroCosto(string claseCss, string color, string titulo)
        {
            return GenerarBoton("fa-cog", color, titulo, claseCss);
        }

        public string GenerarBotonVerContratos(string claseCss)
        {
            return GenerarBoton("fa-file-invoice", "#4f769d", "Ver Contratos", claseCss);
        }
    }
}
