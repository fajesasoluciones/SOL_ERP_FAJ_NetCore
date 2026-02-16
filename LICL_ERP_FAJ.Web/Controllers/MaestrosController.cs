using LICL_ERP_FAJ.Core.Entities;
using LICL_ERP_FAJ.Data.Repositories;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace LICL_ERP_FAJ.Web.Controllers
{
    public class MaestrosController : Controller
    {
        private readonly IMaestrosGeneralRepository _repo;

        public MaestrosController(IMaestrosGeneralRepository repo)
        {
            _repo = repo;
        }

        // Estructura (Unidad Organizativa)
        public IActionResult Estructura()
        {
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> ListarEstructura(string nombre)
        {
            var list = await _repo.ListarEstructura(nombre);
            return Json(new { data = list });
        }

        [HttpPost]
        public async Task<IActionResult> GuardarEstructura([FromBody] Cls_Estructura_BE obj)
        {
            var result = await _repo.GuardarEstructura(obj);
            return Json(new { message = result, success = result == "OK" });
        }

        // Cargos (Ocupacion)
        public IActionResult Cargos()
        {
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> ListarCargos(string nombre)
        {
            var list = await _repo.ListarCargos(nombre);
            return Json(new { data = list });
        }

        [HttpPost]
        public async Task<IActionResult> GuardarCargo([FromBody] Cls_Cargo_BE obj)
        {
            var result = await _repo.GuardarCargo(obj);
            return Json(new { message = result, success = result == "OK" });
        }
        
        // Locales
        public IActionResult Locales()
        {
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> ListarLocales(string nombre)
        {
            var list = await _repo.ListarLocales(nombre);
            return Json(new { data = list });
        }

        [HttpPost]
        public async Task<IActionResult> GuardarLocal([FromBody] Cls_Locales_BE obj)
        {
            var result = await _repo.GuardarLocal(obj);
            return Json(new { message = result, success = result == "OK" });
        }
    }
}
