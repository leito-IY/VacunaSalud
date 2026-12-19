using System.Data;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using VacunaSalud.Data;
using VacunaSalud.Models;

namespace VacunaSalud.Controllers
{
    // Solo el Administrador gestiona usuarios
    [Authorize(Roles = "Administrador")]
    public class UsuariosController : Controller
    {
        private readonly AppDbContext _context;

        public UsuariosController(AppDbContext context)
        {
            _context = context;
        }

        private int MiId()
        {
            int.TryParse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value, out var id);
            return id;
        }

        private async Task CargarRoles()
        {
            var roles = await _context.Set<Rol>().AsNoTracking().OrderBy(r => r.Nombre).ToListAsync();
            ViewBag.Roles = roles.Select(r => new SelectListItem(r.Nombre, r.Id.ToString())).ToList();
        }

        public async Task<IActionResult> Index()
        {
            var usuarios = await _context.Set<Usuario>().AsNoTracking()
                .Include(u => u.Rol)
                .OrderByDescending(u => u.Activo)
                .ThenBy(u => u.NombreCompleto)
                .ToListAsync();

            ViewBag.MiId = MiId();
            return View(usuarios);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            await CargarRoles();
            return View(new UsuarioCrearViewModel());
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(UsuarioCrearViewModel modelo)
        {
            modelo.NombreUsuario = (modelo.NombreUsuario ?? "").Trim().ToLower();
            modelo.NombreCompleto = (modelo.NombreCompleto ?? "").Trim();

            if (ModelState.IsValid)
            {
                if (await _context.Set<Usuario>().AnyAsync(u => u.NombreUsuario == modelo.NombreUsuario))
                    ModelState.AddModelError(nameof(modelo.NombreUsuario), "Ese nombre de usuario ya existe.");

                if (!await _context.Set<Rol>().AnyAsync(r => r.Id == modelo.RolId))
                    ModelState.AddModelError(nameof(modelo.RolId), "El rol seleccionado no es válido.");
            }

            if (!ModelState.IsValid)
            {
                await CargarRoles();
                return View(modelo);
            }

            // El hash lo calcula SQL Server con la MISMA fórmula que sp_ValidarUsuario:
            // la clave viaja como VARCHAR para que el hash coincida al iniciar sesión.
            var sql = @"INSERT INTO Usuarios (NombreCompleto, NombreUsuario, ClaveHash, RolId, Activo)
                        VALUES (@nombre, @usuario, CONVERT(VARCHAR(64), HASHBYTES('SHA2_256', @clave), 2), @rol, 1)";

            await _context.Database.ExecuteSqlRawAsync(sql,
                new SqlParameter("@nombre", SqlDbType.NVarChar, 100) { Value = modelo.NombreCompleto },
                new SqlParameter("@usuario", SqlDbType.NVarChar, 60) { Value = modelo.NombreUsuario },
                new SqlParameter("@clave", SqlDbType.VarChar, 100) { Value = modelo.Clave },
                new SqlParameter("@rol", SqlDbType.Int) { Value = modelo.RolId!.Value });

            TempData["Exito"] = $"Usuario \"{modelo.NombreUsuario}\" creado correctamente.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> ResetClave(int id)
        {
            var usuario = await _context.Set<Usuario>().AsNoTracking().FirstOrDefaultAsync(u => u.Id == id);
            if (usuario == null) return NotFound();

            return View(new UsuarioResetViewModel { Id = usuario.Id, NombreUsuario = usuario.NombreUsuario });
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> ResetClave(UsuarioResetViewModel modelo)
        {
            var usuario = await _context.Set<Usuario>().AsNoTracking().FirstOrDefaultAsync(u => u.Id == modelo.Id);
            if (usuario == null) return NotFound();

            modelo.NombreUsuario = usuario.NombreUsuario;
            if (!ModelState.IsValid) return View(modelo);

            // Mismo hash que sp_ValidarUsuario: la clave viaja como VARCHAR
            var sql = @"UPDATE Usuarios
                        SET ClaveHash = CONVERT(VARCHAR(64), HASHBYTES('SHA2_256', @clave), 2)
                        WHERE Id = @id";

            await _context.Database.ExecuteSqlRawAsync(sql,
                new SqlParameter("@clave", SqlDbType.VarChar, 100) { Value = modelo.Clave },
                new SqlParameter("@id", SqlDbType.Int) { Value = modelo.Id });

            TempData["Exito"] = $"Contraseña de \"{usuario.NombreUsuario}\" restablecida correctamente.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> CambiarEstado(int id)
        {
            // Protección: el administrador no puede desactivarse a sí mismo
            if (id == MiId())
            {
                TempData["Error"] = "No puedes desactivar tu propia cuenta.";
                return RedirectToAction(nameof(Index));
            }

            var usuario = await _context.Set<Usuario>().FindAsync(id);
            if (usuario != null)
            {
                usuario.Activo = !usuario.Activo;
                await _context.SaveChangesAsync();
                TempData["Exito"] = usuario.Activo
                    ? $"Usuario \"{usuario.NombreUsuario}\" activado."
                    : $"Usuario \"{usuario.NombreUsuario}\" desactivado. Ya no podrá iniciar sesión.";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}