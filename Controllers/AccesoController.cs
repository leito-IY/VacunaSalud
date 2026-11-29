using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Data;
using System.Security.Claims;
using VacunaSalud.Models;

namespace VacunaSalud.Controllers
{
    public class AccesoController : Controller
    {
        private readonly string _cadenaSql;

        public AccesoController(IConfiguration config)
        {
            _cadenaSql = config.GetConnectionString("DefaultConnection")!;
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
