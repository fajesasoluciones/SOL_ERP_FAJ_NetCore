using LICL_ERP_FAJ.Core.Entities;
using LICL_ERP_FAJ.Data.Repositories;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace LICL_ERP_FAJ.Web.Controllers
{
    public class LogisticaController : Controller
    {
        private readonly ILogisticaRepository _repo;

        public LogisticaController(ILogisticaRepository repo)
        {
            _repo = repo;
        }

        // Producto
        public IActionResult Producto()
        {
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> ListarProducto(string nombre)
        {
            var list = await _repo.ListarProducto(nombre);
            return Json(new { data = list });
        }

        [HttpPost]
        public async Task<IActionResult> GuardarProducto([FromBody] Cls_Producto_BE obj)
        {
            var result = await _repo.GuardarProducto(obj);
            return Json(new { message = result, success = result == "OK" });
        }

        // Proveedor
        public IActionResult Proveedor()
        {
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> ListarProveedor(string nombre, string ruc)
        {
            var list = await _repo.ListarProveedor(nombre, ruc);
            return Json(new { data = list });
        }

        [HttpPost]
        public async Task<IActionResult> GuardarProveedor([FromBody] Cls_Persona_BE obj)
        {
            var result = await _repo.GuardarProveedor(obj);
            return Json(new { message = result, success = result == "OK" });
        }
        
        // Requerimiento
        public IActionResult Requerimiento()
        {
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> ListarRequerimiento(string fechaIni, string fechaFin)
        {
            var list = await _repo.ListarRequerimiento(fechaIni, fechaFin);
            return Json(new { data = list });
        }

        [HttpPost]
        public async Task<IActionResult> GuardarRequerimiento([FromBody] Cls_Requerimiento_BE obj)
        {
            // Detalle handling omitted for basic migration
            var result = await _repo.GuardarRequerimiento(obj, new List<Cls_Requerimiento_BE.Detalle>());
            return Json(new { message = result, success = result == "OK" });
        }

        // Orden Compra
        public IActionResult OrdenCompra()
        {
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> ListarOrdenCompra(string fechaIni, string fechaFin)
        {
            var list = await _repo.ListarOrdenCompra(fechaIni, fechaFin);
            return Json(new { data = list });
        }

        [HttpPost]
        public async Task<IActionResult> GuardarOrdenCompra([FromBody] Cls_OrdenCompra_BE obj)
        {
            var result = await _repo.GuardarOrdenCompra(obj, new List<Cls_OrdenCompra_BE.Detalle>());
            return Json(new { message = result, success = result == "OK" });
        }

        // Registro Compras
        public IActionResult RegistroCompras()
        {
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> ListarRegistroCompras(string periodo, string mes)
        {
            var list = await _repo.ListarRegistroCompras(periodo, mes);
            return Json(new { data = list });
        }

        [HttpPost]
        public async Task<IActionResult> GuardarRegistroCompras([FromBody] Cls_RegCompras_BE obj)
        {
            var result = await _repo.GuardarRegistroCompras(obj, new List<Cls_RegCompras_BE.Deta_RegCompras>());
            return Json(new { message = result, success = result == "OK" });
        }
    }
}
