using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VacunaSalud.Data;

namespace VacunaSalud.Controllers
{
    // Solo el Administrador puede ver los mensajes de soporte
    [Authorize(Roles = "Administrador")]
    public class SoporteController : Controller
    {
        private readonly AppDbContext _context;

        public SoporteController(AppDbContext context)
        {
            _context = context;
        }

        // Pendientes primero, luego los más recientes
        public async Task<IActionResult> Index()
        {
            var mensajes = await _context.MensajesSoporte
                .OrderBy(m => m.Atendido)
                .ThenByDescending(m => m.FechaEnvio)
                .Take(100)
                .ToListAsync();

            return View(mensajes);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> MarcarAtendido(int id)
        {
            var mensaje = await _context.MensajesSoporte.FindAsync(id);
            if (mensaje != null && !mensaje.Atendido)
            {
                mensaje.Atendido = true;
                mensaje.FechaAtencion = DateTime.Now;
                await _context.SaveChangesAsync();
                TempData["Exito"] = "Mensaje marcado como atendido.";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}