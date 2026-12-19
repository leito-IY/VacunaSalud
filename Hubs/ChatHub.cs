using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace VacunaSalud.Hubs
{
    // Solo usuarios con sesión iniciada pueden conectarse al chat
    [Authorize]
    public class ChatHub : Hub
    {
        public async Task EnviarMensaje(string mensaje)
        {
            mensaje = (mensaje ?? "").Trim();
            if (mensaje.Length == 0 || mensaje.Length > 300) return;

            // El nombre y el rol salen de la sesión, no de lo que envía el navegador
            var nombre = Context.User?.Identity?.Name ?? "Usuario";
            var rol = Context.User?.FindFirst(ClaimTypes.Role)?.Value ?? "";

            await Clients.All.SendAsync("RecibirMensaje", Context.UserIdentifier, nombre, rol, mensaje, DateTime.Now.ToString("HH:mm"));
        }
    }
}