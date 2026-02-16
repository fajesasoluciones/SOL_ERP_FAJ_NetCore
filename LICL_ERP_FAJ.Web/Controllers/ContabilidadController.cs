using LICL_ERP_FAJ.Core.Entities;
using LICL_ERP_FAJ.Core.Common;
using LICL_ERP_FAJ.Data.Repositories;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace LICL_ERP_FAJ.Web.Controllers
{
    public class ContabilidadController : Controller
    {
        private readonly IContabilidadRepository _repo;

        public ContabilidadController(IContabilidadRepository repo)
        {
            _repo = repo;
        }

        // Plan Contable
        public IActionResult PlanContable()
        {
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> ListarPlanContable(string cuenta, string nombreCuenta, string orden)
        {
            var list = await _repo.ListarPlanContable(cuenta, nombreCuenta, orden);
            return Json(new { data = list });
        }

        [HttpPost]
        public async Task<IActionResult> GuardarPlanContable([FromBody] Cls_PlanContable_BE obj)
        {
             // List details not implemented in FE yet, passing empty list
             var result = await _repo.GuardarPlanContable(obj, new List<Cls_PlanContableDetalle_BE>());
             return Json(new { message = result, success = result == "OK" });
        }

        [HttpPost]
        public async Task<IActionResult> DeletePlanContable(string cuenta)
        {
            // Assuming current user is fetched from session or context
            string usuario = User.Identity.Name ?? "SISTEMA";
            var result = await _repo.DeletePlanContable(cuenta, usuario);
            return Json(new { message = result, success = result == "OK" });
        }

        // Tipo Cambio
        public IActionResult TipoCambio()
        {
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> ListarTipoCambio(string anio, string mes, string tipo)
        {
            var list = await _repo.ListarTipoCambio(anio, mes, tipo);
            return Json(new { data = list });
        }

        [HttpPost]
        public async Task<IActionResult> GuardarTipoCambio([FromBody] Cls_TipoCambio_BE obj)
        {
            obj.UsuarioCrea = User.Identity.Name ?? "SISTEMA";
            var result = await _repo.GuardarTipoCambio(obj);
            return Json(new { message = result, success = result == "OK" });
        }

        // Tipo Comprobante
        public IActionResult TipoComprobante()
        {
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> ListarTipoComprobante()
        {
            var list = await _repo.ListarTipoComprobante();
            return Json(new { data = list });
        }

        // Periodo
        public IActionResult Periodo()
        {
            return View();
        }
        
        [HttpGet]
        public async Task<IActionResult> ListarPeriodo(string flag)
        {
            var list = await _repo.ListarPeriodo(flag);
            return Json(new { data = list });
        }
    }
}
