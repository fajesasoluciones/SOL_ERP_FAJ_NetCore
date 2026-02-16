using LICL_ERP_FAJ.Core.Common;
using LICL_ERP_FAJ.Core.Entities;
using LICL_ERP_FAJ.Data.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace LICL_ERP_FAJ.Web.Controllers
{
    [Authorize]
    public class SeguridadController : Controller
    {
        private readonly ContratoSeguridadRepository _contratoRepo;
        private readonly LocalSeguridadRepository _localRepo;
        private readonly IWebHostEnvironment _hostingEnvironment;

        public SeguridadController(ContratoSeguridadRepository contratoRepo, LocalSeguridadRepository localRepo, IWebHostEnvironment hostingEnvironment)
        {
            _contratoRepo = contratoRepo;
            _localRepo = localRepo;
            _hostingEnvironment = hostingEnvironment;
        }

        public IActionResult Contratos()
        {
            return View();
        }

        #region Contract Methods

        [HttpPost]
        public async Task<IActionResult> ListarContratoSeguridad([FromBody] FilterModel model)
        {
            // Note: DataTables sends parameters in specific structure, but our JS customizes "data" function to send specific JSON.
            // JS sends: { draw, start, length, NombreCliente }
            
            var result = await _contratoRepo.ListarContratoSeguridadAsync("1", model.NombreCliente, model.start / model.length);
            
            return Json(new
            {
                draw = model.draw,
                recordsTotal = result.Exito && result.LResults.Count > 0 ? result.TotalFilas : 0,
                recordsFiltered = result.Exito && result.LResults.Count > 0 ? result.TotalFilas : 0,
                data = result.Exito ? result.LResults : new List<Cls_ContratoSeguridad_BE>(),
                errorMessage = result.Exito ? null : result.Mensaje
            });
        }

        [HttpPost]
        public async Task<IActionResult> GuadarContrato([FromBody] Cls_ContratoSeguridad_BE objBE)
        {
             // Get User from Claims
             var userId = User.FindFirst(ClaimTypes.Name)?.Value;
             objBE.usuariocrea = userId;
             objBE.AutorizadoPor = userId; 

             var result = await _contratoRepo.GestionarContratoSeguridadAsync(objBE);
             return Json(result.Mensaje); // JS expects just the string message if OK, or object? JS says: let result = res.d; if (result === "OK")
        }

        [HttpPost]
        public async Task<IActionResult> EliminarContrato([FromBody] Cls_ContratoSeguridad_BE objBE)
        {
             var userId = User.FindFirst(ClaimTypes.Name)?.Value;
             objBE.usuariocrea = userId;
             objBE.flag = "3"; // Delete flag

             var result = await _contratoRepo.GestionarContratoSeguridadAsync(objBE);
             return Json(result.Mensaje);
        }

        #endregion

        #region Local Methods

        [HttpPost]
        public async Task<IActionResult> ListarLocalSeguridad([FromBody] FilterLocalModel model)
        {
            var result = await _localRepo.ListarLocalSeguridadAsync("1", model.IdContrato, model.start / model.length);
             return Json(new
            {
                draw = model.draw,
                recordsTotal = result.Exito && result.LResults.Count > 0 ? result.TotalFilas : 0,
                recordsFiltered = result.Exito && result.LResults.Count > 0 ? result.TotalFilas : 0,
                data = result.Exito ? result.LResults : new List<Cls_LocalSeguridad_BE>(),
                errorMessage = result.Exito ? null : result.Mensaje
            });
        }

        [HttpPost]
        public async Task<IActionResult> GuadarLocal([FromBody] Cls_LocalSeguridad_BE objBE)
        {
             var userId = User.FindFirst(ClaimTypes.Name)?.Value;
             objBE.usuariocrea = userId;
             
             var result = await _localRepo.GestionarLocalSeguridadAsync(objBE);
             return Json(result.Mensaje);
        }

        [HttpPost]
        public async Task<IActionResult> EliminarLocalContrato([FromBody] Cls_LocalSeguridad_BE objBE)
        {
             var userId = User.FindFirst(ClaimTypes.Name)?.Value;
             objBE.usuariocrea = userId;
             objBE.flag = "3";
             
             var result = await _localRepo.GestionarLocalSeguridadAsync(objBE);
             return Json(result.Mensaje);
        }

        #endregion

        #region PDF Methods

        [HttpPost]
        public async Task<IActionResult> GuardarContratoPDF([FromBody] PDFUploadModel model)
        {
            try
            {
                 if (string.IsNullOrWhiteSpace(model.archivoBase64) || !model.archivoBase64.Contains(","))
                    return Json("El archivo PDF enviado no es válido.");

                var bits64 = model.archivoBase64.Split(',');
                var base64Data = bits64[1];
                byte[] pdfBytes = Convert.FromBase64String(base64Data);

                string carpeta = Path.Combine(_hostingEnvironment.WebRootPath, "Contratos");
                if (!Directory.Exists(carpeta))
                {
                    Directory.CreateDirectory(carpeta);
                }
                
                // Cleanup old files logic (simplified)
                 string[] archivosExistentes = Directory.GetFiles(carpeta, "CONTRATO_" + model.IdContrato + ".*.pdf");
                 foreach (var f in archivosExistentes) System.IO.File.Delete(f);

                string rutaNuevoPDF = Path.Combine(carpeta, model.nombreArchivo);
                System.IO.File.WriteAllBytes(rutaNuevoPDF, pdfBytes);

                 var userId = User.FindFirst(ClaimTypes.Name)?.Value;
                 
                 var objBE = new Cls_ContratoSeguridad_BE
                 {
                     IdContrato = model.IdContrato,
                     Archivo = model.nombreArchivo,
                     usuariocrea = userId,
                     flag = "4"
                 };
                 
                 var result = await _contratoRepo.GestionarContratoSeguridadAsync(objBE);
                 return Json(result.Mensaje);
            }
            catch(Exception ex)
            {
                return Json("Error al guardar PDF: " + ex.Message);
            }
        }
        
        [HttpPost]
        public IActionResult UrlContrato([FromBody] Cls_ContratoSeguridad_BE model)
        {
             var result = new TypeValue<Cls_ContratoSeguridad_BE>();
             try
             {
                string carpeta = Path.Combine(_hostingEnvironment.WebRootPath, "Contratos");
                if(Directory.Exists(carpeta))
                {
                    var files = Directory.GetFiles(carpeta, model.IdContrato + ".*");
                     string[] extensionesValidas = { ".pdf", ".PDF" };
                     var archivoEncontrado = files.FirstOrDefault(file => extensionesValidas.Contains(Path.GetExtension(file).ToLower()));
                     
                     if (archivoEncontrado != null)
                     {
                        result.Mensaje = "../../Contratos/" + Path.GetFileName(archivoEncontrado);
                        result.Exito = true;
                     }
                     else
                     {
                        result.Mensaje = "No se encontró Contrato.";
                        result.Exito = false;
                     }
                }
             }
             catch(Exception ex)
             {
                 result.Mensaje = ex.Message;
                 result.Exito = false;
             }
             return Json(result);
        }

        #endregion

        #region Mock Dropdowns (Pending Repositories)
        
        [HttpPost]
        public IActionResult cboPlanContable([FromBody] dynamic data) { return Json(new List<object>()); }

        [HttpPost]
        public IActionResult cboUsuarioSolicitante([FromBody] dynamic data) { return Json(new TypeValue<object>()); }

        [HttpPost]
        public IActionResult Cbo_CargarCentroCostoRequerimientos([FromBody] dynamic data) { return Json(new TypeValue<object>()); }
        
        #endregion
        
        public class FilterModel
        {
            public int draw { get; set; }
            public int start { get; set; }
            public int length { get; set; }
            public string NombreCliente { get; set; }
        }
         public class FilterLocalModel
        {
            public int draw { get; set; }
            public int start { get; set; }
            public int length { get; set; }
            public string IdContrato { get; set; }
        }
        public class PDFUploadModel
        {
            public string IdContrato { get; set; }
            public string nombreArchivo { get; set; }
            public string archivoBase64 { get; set; }
        }

    }
}
