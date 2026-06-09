using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.Google;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Web.Data;
using Web.Data.Tables;

namespace Web.Controllers
{
    public class AccountController : Controller
    {
        private readonly AppDbContext _context;

        public AccountController(AppDbContext context)
        {
            _context = context;
        }

        // VISTAS TRADICIONALES
        [HttpGet]
        public IActionResult Login() => View();

        [HttpGet]
        public IActionResult Register() => View();

        // REGISTRO Y LOGIN TRADICIONAL

        [HttpPost]
        public IActionResult Register(string Nombre, string Email, string Password, string ConfirmPassword)
        {
            if (Password != ConfirmPassword)
            {
                ViewBag.Error = "Las contraseñas no coinciden.";
                return View();
            }

            var usuarioExiste = _context.Usuarios.Any(u => u.Email == Email);
            if (usuarioExiste)
            {
                ViewBag.Error = "Este correo electrónico ya se encuentra registrado.";
                return View();
            }

            var nuevoUsuario = new Usuario
            {
                Nombre = Nombre,
                Email = Email,
                Password = Password,
                Activo = true
            };

            _context.Usuarios.Add(nuevoUsuario);
            _context.SaveChanges();

            // Se guarda en sesión el ID real generado por SQL Server
            HttpContext.Session.SetInt32("UserId", nuevoUsuario.IdUsuario);
            HttpContext.Session.SetString("UserEmail", nuevoUsuario.Email);
            HttpContext.Session.SetString("UserName", nuevoUsuario.Nombre);

            return RedirectToAction("Index", "Home");
        }

        [HttpPost]
        public IActionResult Login(string Email, string Password)
        {
            // Buscamos si existe el usuario con ese mail y esa contraseña en la BD
            var usuario = _context.Usuarios.FirstOrDefault(u => u.Email == Email && u.Password == Password);

            if (usuario == null)
            {
                ViewBag.Error = "Credenciales incorrectas o el usuario no existe.";
                return View();
            }

            // 💾 GUARDAMOS EN SESIÓN EL ID REAL
            HttpContext.Session.SetInt32("UserId", usuario.IdUsuario);
            HttpContext.Session.SetString("UserEmail", usuario.Email);
            HttpContext.Session.SetString("UserName", usuario.Nombre);

            return RedirectToAction("Index", "Home");
        }
        //LOGUEO CON GOOGLE
        [HttpGet]
        public async Task LoginConGoogle()
        {
            // Instancia del objeto vacío
            AuthenticationProperties propiedades = new AuthenticationProperties();

            // Asignación de la propiedad
            propiedades.RedirectUri = Url.Action("GoogleResponse", "Account");

            // Ejecuta desafío
            await HttpContext.ChallengeAsync(GoogleDefaults.AuthenticationScheme, propiedades);
        }

        // 🛬 RESPUESTA DE GOOGLE
        public async Task<IActionResult> GoogleResponse()
        {
            var resultado = await HttpContext.AuthenticateAsync(CookieAuthenticationDefaults.AuthenticationScheme);

            if (!resultado.Succeeded || resultado.Principal == null)
            {
                TempData["ErrorMessage"] = "Error al intentar autenticar con Google.";
                return RedirectToAction("Login");
            }

            var email = resultado.Principal.FindFirstValue(ClaimTypes.Email) ?? string.Empty;
            var nombre = resultado.Principal.FindFirstValue(ClaimTypes.Name) ?? string.Empty;

            var usuarioExistente = _context.Usuarios.FirstOrDefault(u => u.Email == email);

            if (usuarioExistente == null)
            {
                usuarioExistente = new Usuario
                {
                    Nombre = nombre,
                    Email = email,
                    Password = "OAuthUser_NoPasswordRequired",
                    Activo = true
                };

                _context.Usuarios.Add(usuarioExistente);
                _context.SaveChanges();
            }

            // Guardamos sesión en SQL
            HttpContext.Session.SetInt32("UserId", usuarioExistente.IdUsuario);
            HttpContext.Session.SetString("UserEmail", usuarioExistente.Email);
            HttpContext.Session.SetString("UserName", usuarioExistente.Nombre);

            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);

            return RedirectToAction("Index", "Home");
        }
        //CIERRE DE SESIÓN
        [HttpGet]
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Index", "Home");
        }
    }
}