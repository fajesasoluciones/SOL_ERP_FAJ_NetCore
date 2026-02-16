using LICL_ERP_FAJ.Core.Entities;
using LICL_ERP_FAJ.Data.Repositories;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace LICL_ERP_FAJ.Web.Controllers
{
    public class RRHHController : Controller
    {
        private readonly IRRHHRepository _repo;

        public RRHHController(IRRHHRepository repo)
        {
            _repo = repo;
        }

        // Trabajador
        public IActionResult Trabajador()
        {
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> ListarTrabajador(string nombre, string dni)
        {
            var list = await _repo.ListarTrabajador(nombre, dni);
            return Json(new { data = list });
        }

        [HttpPost]
        public async Task<IActionResult> GuardarTrabajador([FromBody] Cls_Trabajador_BE obj)
        {
            var result = await _repo.GuardarTrabajador(obj);
            return Json(new { message = result, success = result == "OK" });
        }
    }
}
