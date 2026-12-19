using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Data;
using System.Security.Claims;
using VacunaSalud.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using VacunaSalud.Data;

namespace VacunaSalud.Controllers
{
    public class AccesoController : Controller
    {
        private readonly string _cadenaSql;
        private readonly AppDbContext _context;

        public AccesoController(IConfiguration config, AppDbContext context)
        {
            _cadenaSql = config.GetConnectionString("DefaultConnection")!;
            _context = context;
        }

        [HttpGet]
        public IActionResult Login()
        {
            if (User.Identity != null && User.Identity.IsAuthenticated)
            {
                return RedirectToAction("Index", "Home");
            }
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login([FromBody] UsuarioLoginDTO modelo)
        {
            if (string.IsNullOrWhiteSpace(modelo.NombreUsuario) || string.IsNullOrWhiteSpace(modelo.Clave))
            {
                return Json(new { exito = false, mensaje = "Complete todos los campos." });
            }

            try
            {
                using (SqlConnection conexion = new SqlConnection(_cadenaSql))
                {
                    SqlCommand cmd = new SqlCommand("sp_ValidarUsuario", conexion);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@NombreUsuario", modelo.NombreUsuario);
                    cmd.Parameters.AddWithValue("@Clave", modelo.Clave);

                    await conexion.OpenAsync();
                    using (SqlDataReader dr = await cmd.ExecuteReaderAsync())
                    {
                        if (await dr.ReadAsync())
                        {
                            string idUsuario = dr["Id"].ToString()!;
                            string nombreCompleto = dr["NombreCompleto"].ToString()!;
                            string nombreRol = dr["NombreRol"].ToString()!;

                            // Guardar datos y Rol en la Cookie de Sesión
                            var claims = new List<Claim>
                            {
                                new Claim(ClaimTypes.NameIdentifier, idUsuario),
                                new Claim(ClaimTypes.Name, nombreCompleto),
                                new Claim(ClaimTypes.Role, nombreRol)
                            };

                            var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(claimsIdentity));

                            return Json(new { exito = true, url = Url.Action("Index", "Home") });
                        }
                    }
                }

                return Json(new { exito = false, mensaje = "Usuario o contraseña incorrectos, o cuenta inactiva." });
            }
            catch (Exception ex)
            {
                return Json(new { exito = false, mensaje = "Error de conexión: " + ex.Message });
            }
        }
        [AllowAnonymous]
        [HttpPost]
        public async Task<IActionResult> EnviarSoporte([FromBody] MensajeSoporte modelo)
        {
            if (!ModelState.IsValid)
            {
                var primerError = ModelState.Values.SelectMany(v => v.Errors).First().ErrorMessage;
                return Json(new { exito = false, mensaje = primerError });
            }

            var correo = modelo.Correo.Trim().ToLower();

            // Límite simple: máximo 3 mensajes por correo en la última hora
            var recientes = await _context.MensajesSoporte
                .CountAsync(m => m.Correo == correo && m.FechaEnvio > DateTime.Now.AddHours(-1));
            if (recientes >= 3)
                return Json(new { exito = false, mensaje = "Ya enviaste varios mensajes. Espera un momento antes de enviar otro." });

            // Se crea un objeto nuevo para guardar solo los campos permitidos
            _context.MensajesSoporte.Add(new MensajeSoporte
            {
                Nombre = modelo.Nombre.Trim(),
                Correo = correo,
                Motivo = modelo.Motivo,
                Mensaje = modelo.Mensaje.Trim(),
                FechaEnvio = DateTime.Now,
                Atendido = false
            });
            await _context.SaveChangesAsync();

            return Json(new { exito = true, mensaje = "Tu mensaje fue enviado. El administrador te contactará pronto." });
        }

        public async Task<IActionResult> Salir()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Login", "Acceso");
        }

        public IActionResult Denegado()
        {
            return View();
        }
    }
}
