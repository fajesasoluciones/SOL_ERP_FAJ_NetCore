using LICL_ERP_FAJ.Core.Common;
using LICL_ERP_FAJ.Core.Entities;
using LICL_ERP_FAJ.Data.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace LICL_ERP_FAJ.Web.Controllers
{
    [Authorize]
    public class CajaChicaController : Controller
    {
        private readonly CajaChicaRepository _cajaRepo;
        private readonly MaestrosRepository _maestrosRepo;
        private readonly LogisticaSharedRepository _logisticaSharedRepo; // Resuse PlanContable

        public CajaChicaController(CajaChicaRepository cajaRepo, MaestrosRepository maestrosRepo, LogisticaSharedRepository logisticaSharedRepo)
        {
            _cajaRepo = cajaRepo;
            _maestrosRepo = maestrosRepo;
            _logisticaSharedRepo = logisticaSharedRepo;
        }

        public IActionResult Operacion()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> ListarOperaciones([FromBody] FilterModel model)
        {
            // flag "4" used in original code for Operaciones
            var result = await _cajaRepo.ObtenerCajaChicaAsync(model.searchValue, "4", model.start / model.length);
             return Json(new
            {
                draw = model.draw,
                recordsTotal = result.Exito && result.LResults.Count > 0 ? result.TotalFilas : 0,
                recordsFiltered = result.Exito && result.LResults.Count > 0 ? result.TotalFilas : 0,
                data = result.Exito ? result.LResults : new List<Cls_CajaChica_BE>(),
                errorMessage = result.Exito ? null : result.Mensaje
            });
        }

        [HttpPost]
        public async Task<IActionResult> GuardarOperacion([FromBody] Cls_CajaChica_BE objBE)
        {
             var userId = User.FindFirst(ClaimTypes.Name)?.Value ?? "sistema";
             objBE.usuariocrea = userId;
             objBE.flag = string.IsNullOrEmpty(objBE.idCajachica) ? "1" : "2";

             var result = await _cajaRepo.GrabarCajaChicaAsync(objBE);
             return Json(result.Mensaje);
        }

        [HttpPost]
        public async Task<IActionResult> EliminarOperacion([FromBody] Cls_CajaChica_BE objBE)
        {
             var userId = User.FindFirst(ClaimTypes.Name)?.Value ?? "sistema";
             objBE.usuariocrea = userId;
             objBE.flag = "3";

             var result = await _cajaRepo.GrabarCajaChicaAsync(objBE);
             return Json(result.Mensaje);
        }
        
        #region Dropdowns
        
        [HttpPost]
        public async Task<IActionResult> ListarBanco()
        {
             var result = await _maestrosRepo.ListarBancoAsync("1");
             return Json(result.LResults);
        }

        [HttpPost]
        public async Task<IActionResult> cboUsuarioSolicitante(string flag)
        {
             var result = await _maestrosRepo.CboUsuarioSolicitanteAsync(flag);
             return Json(result.LResults);
        }

        [HttpPost]
        public async Task<IActionResult> cargarSede()
        {
             var result = await _maestrosRepo.Obt_ListaSedesAsync();
             return Json(result.LResults);
        }

        [HttpPost]
        public async Task<IActionResult> cargaUnidadOperativa()
        {
             var result = await _maestrosRepo.Obt_ListaUnidadOperativaAsync();
             return Json(result.LResults);
        }
        
        [HttpPost]
         public async Task<IActionResult> cargarDatosCondicion()
        {
             var result = await _maestrosRepo.Obt_ListaCondicionesTrabajadorAsync();
             return Json(result.LResults);
        }

        [HttpPost]
        public async Task<IActionResult> cboPlanContable([FromBody] dynamic data)
        {
            string ops = "5"; 
            try { ops = data.GetProperty("OPS").ToString(); } catch {}
            var result = await _logisticaSharedRepo.CboPlanContableAsync(ops);
            return Json(result);
        }

        #endregion

        public class FilterModel
        {
            public int draw { get; set; }
            public int start { get; set; }
            public int length { get; set; }
            public string searchValue { get; set; }
        }
    }
}
