using LlacajachoCEVI.Data;
using LlacajachoCEVI.Models;
using LlacajachoCEVI.ViewModels;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace LOGIN_ROLES.Controllers
{
    [ResponseCache(Location = ResponseCacheLocation.None, NoStore = true)]
    public class LoginController : Controller
    {
        private readonly AppDbContext _dbcontext;

        public LoginController(AppDbContext dbcontext)
        {
            _dbcontext = dbcontext;
        }

        [HttpGet]
        public IActionResult Registro()
        {
            ViewBag.Roles = _dbcontext.Roles.ToList();
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Registro(RegistroVM model)
        {
            if (!ModelState.IsValid)
            {
                var errors = string.Join(" | ", ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage));
                ViewData["Mensaje"] = $"Datos inválidos: {errors}";
                ViewBag.Roles = _dbcontext.Roles.ToList();
                return View(model);
            }

            if (model.Pass != model.RepPass)
            {
                ViewData["Mensaje"] = "Las contraseñas no coinciden.";
                ViewBag.Roles = _dbcontext.Roles.ToList();
                return View(model);
            }

            var rolSelected = await _dbcontext.Roles.FindAsync(model.RolId);
            string cargoFinal = model.Cargo ?? rolSelected?.Nombre ?? "Empleado";

            var usuario = new Usuario
            {
                Nombre = model.Nombre,
                Correo = model.Correo,
                PasswordHash = model.Pass,   
                RolId = model.RolId,
                Activo = true,  
                Cargo = cargoFinal,
                DNI = model.DNI,
                Telefono = model.Telefono
            };

            await _dbcontext.Usuarios.AddAsync(usuario);
            await _dbcontext.SaveChangesAsync();

            if (usuario.UsuarioId != 0)
                return RedirectToAction("Login", "Login");

            ViewData["Mensaje"] = "El usuario no pudo crearse. Intenta de nuevo.";
            ViewBag.Roles = _dbcontext.Roles.ToList();
            return View(model);
        }

        [HttpGet]
        public IActionResult Login()
        {
            if (User.Identity?.IsAuthenticated == true)
                return RedirectSegunRol(User.FindFirstValue(ClaimTypes.Role));

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginVM model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var usuarioEncontrado = await _dbcontext.Usuarios
                .Include(u => u.Rol)
                .Where(u => u.Correo == model.Correo &&
                            u.PasswordHash == model.Password &&
                            u.Activo == true)
                .FirstOrDefaultAsync();

            if (usuarioEncontrado == null)
            {
                ViewData["Mensaje"] = "Credenciales incorrectas o usuario inactivo.";
                return View(model);
            }


            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name,  usuarioEncontrado.Nombre),
                new Claim(ClaimTypes.Email, usuarioEncontrado.Correo),
                new Claim(ClaimTypes.Role,  usuarioEncontrado.Rol.Nombre),
                new Claim("IdUsuario",      usuarioEncontrado.UsuarioId.ToString())
            };

            var claimsIdentity = new ClaimsIdentity(
                claims, CookieAuthenticationDefaults.AuthenticationScheme);

            var propiedades = new AuthenticationProperties
            {
                AllowRefresh = true,
                IsPersistent = model.Recordarme
            };

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(claimsIdentity),
                propiedades);

            HttpContext.Session.SetString("Usuario", usuarioEncontrado.Nombre);
            HttpContext.Session.SetString("Rol", usuarioEncontrado.Rol.Nombre);
            HttpContext.Session.SetInt32("IdUsuario", usuarioEncontrado.UsuarioId);

            return RedirectSegunRol(usuarioEncontrado.Rol.Nombre);
        }



        public async Task<IActionResult> Logout()
        {
            HttpContext.Session.Clear();
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Login", "Login");
        }


        public IActionResult AccesoDenegado()
        {
            return View();
        }

        [Authorize(Roles = "Administrador")]
        [HttpGet]
        public IActionResult Admin()
        {
            var vm = new DashboardVM
            {
                NombreUsuario = HttpContext.Session.GetString("Usuario") ?? User.Identity!.Name!,
                Rol = "Administrador"
            };
            return View(vm);
        }

        
        [Authorize(Roles = "Mozo")]
        [HttpGet]
        public IActionResult Mozo()
        {
            var vm = new DashboardVM
            {
                NombreUsuario = HttpContext.Session.GetString("Usuario") ?? User.Identity!.Name!,
                Rol = "Mozo"
            };
            return View(vm);
        }

        
        [Authorize(Roles = "Cajero")]
        [HttpGet]
        public IActionResult Cajero()
        {
            var vm = new DashboardVM
            {
                NombreUsuario = HttpContext.Session.GetString("Usuario") ?? User.Identity!.Name!,
                Rol = "Cajero"
            };
            return View(vm);
        }

        
        [Authorize(Roles = "Cocinero")]
        [HttpGet]
        public IActionResult Cocinero()
        {
            var vm = new DashboardVM
            {
                NombreUsuario = HttpContext.Session.GetString("Usuario") ?? User.Identity!.Name!,
                Rol = "Cocinero"
            };
            return View(vm);
        }

        private IActionResult RedirectSegunRol(string? rol) => rol switch
        {
            "Administrador" => RedirectToAction("Admin", "Login"),
            "Mozo" => RedirectToAction("Mozo", "Login"),
            "Cajero" => RedirectToAction("Cajero", "Login"),
            "Cocinero" => RedirectToAction("Cocinero", "Login"),
            _ => RedirectToAction("Login", "Login")
        };
    }
}