using LICL_ERP_FAJ.Core.Entities;
using LICL_ERP_FAJ.Data.Repositories;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;

namespace LICL_ERP_FAJ.Web.Controllers
{
    public class AccountController : Controller
    {
        private readonly LoginRepository _loginRepository;

        public AccountController(LoginRepository loginRepository)
        {
            _loginRepository = loginRepository;
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(string usuario, string password, string? codUnidadNegocio, string? codLocal)
        {
            // Paso 1: Validar Usuario General (devuelve lista de locales)
            var objLogin = new Cls_Login_BE
            {
                CodEmpleado = usuario,
                TipoCon = "OLPE" // Valor fijo usado en original
            };

            var localesResult = await _loginRepository.Obt_LocalesDeSeguridadAsync(objLogin);

            if (!localesResult.Exito)
            {
                ViewBag.Error = localesResult.Mensaje;
                return View();
            }

            if (localesResult.LResults == null || !localesResult.LResults.Any())
            {
                ViewBag.Error = "El Usuario no Existe y/o Usted no tiene locales asignados.";
                return View();
            }

            // Si se envió unidad de negocio, validar credenciales
            if (!string.IsNullOrEmpty(codUnidadNegocio) && !string.IsNullOrEmpty(codLocal))
            {
                 // AQUI IRIA LA LOGICA DE VALIDACION DE CONTRASEÑA
                 // Actualmente LoginRepository solo tiene Obt_LocalesDeSeguridadAsync
                 // Necesitamos implementar Con_Opciones033 (el SP de login real)
                 
                 // MOCK POR AHORA para permitir avance
                 if(password == "admin") // TODO: Implementar validación real
                 {
                     var claims = new List<Claim>
                    {
                        new Claim(ClaimTypes.Name, usuario),
                        new Claim("CodUnidadNegocio", codUnidadNegocio),
                        new Claim("CodLocal", codLocal)
                    };

                    var claimsIdentity = new ClaimsIdentity(
                        claims, CookieAuthenticationDefaults.AuthenticationScheme);

                    await HttpContext.SignInAsync(
                        CookieAuthenticationDefaults.AuthenticationScheme,
                        new ClaimsPrincipal(claimsIdentity));

                    return RedirectToAction("Index", "Home");
                 }
                 else
                 {
                      ViewBag.Error = "Contraseña incorrecta (Mock: use 'admin')";
                 }
            }

            // Cargar datos para la vista (locales)
            ViewBag.Locales = localesResult.LResults;
            ViewBag.Usuario = usuario;

            return View();
        }
    }
}
