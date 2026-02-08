using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Servicios.API.Conexion;
using Servicios.API.Modelo;
using System.Security.Claims;
using static Servicios.API.Controllers.TicketController;

namespace Servicios.API.Controllers
{
    [ApiController]
    [Route("api/tickets/{ticketId}/comentarios")]
    public class ComentariosController : Controller
    {
        private readonly AppDbContext _context;
        private readonly ILogger<ComentariosController> _logger;

        public ComentariosController(
            AppDbContext context,
            ILogger<ComentariosController> logger)
        {
            _context = context;
            _logger = logger;
        }

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> Crear(int ticketId, Comentario comentario)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var email = User.FindFirst(ClaimTypes.Email)?.Value;
            var rol = User.FindFirst(ClaimTypes.Role)?.Value;

            if (userId == null)
            {
                return Unauthorized();
            }
            try
            {
                _logger.LogInformation(
                "Creación de comentario solicitada. Ticket ={TicketId}",
                ticketId
                );

                var ticket = await _context.ticket.FindAsync(ticketId);
                if (ticket == null)
                {
                    _logger.LogWarning(
                        "Intento de crear comentario en ticket inexistente. Ticket ={TicketId}",
                        ticketId
                    );
                    return NotFound("Ticket no existe");
                }

                if (string.IsNullOrWhiteSpace(comentario.Descripcion))
                {
                    _logger.LogWarning(
                        "Comentario vacío rechazado. Ticket ={TicketId}",
                        ticketId
                    );
                    return BadRequest("El comentario es obligatorio");
                }

                comentario.TicketId = ticketId;
                comentario.CreadoEn = DateTime.UtcNow;

                _context.comentario.Add(comentario);
                await _context.SaveChangesAsync();

                _logger.LogInformation(
                    "Comentario creado. Comentario ={ComentarioId}, Ticket ={TicketId}",
                    comentario.Id,
                    ticketId
                );

                return Ok(comentario);
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Error al guardar comentario. Ticket ={TicketId}",
                    ticketId
                );
                return StatusCode(500, "Error interno");
            }
        }

        [Authorize]
        [HttpGet]
        public async Task<IActionResult> Listar(int ticketId)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var email = User.FindFirst(ClaimTypes.Email)?.Value;
            var rol = User.FindFirst(ClaimTypes.Role)?.Value;

            if (userId == null)
            {
                return Unauthorized();
            }
            try
            {
                _logger.LogInformation(
                "Solicitud de comentarios para Ticket ={TicketId}",
                ticketId
                );

                var existeTicket = await _context.ticket.AnyAsync(t => t.Id == ticketId);
                if (!existeTicket)
                {
                    _logger.LogWarning(
                        "Intento de listar comentarios de ticket inexistente. Ticket ={TicketId}",
                        ticketId
                    );
                    return NotFound("Ticket no existe");
                }

                var comentarios = await _context.comentario
                    .Where(c => c.TicketId == ticketId)
                    .OrderBy(c => c.CreadoEn)
                    .ToListAsync();

                _logger.LogInformation(
                    "Se encontraron {Total} comentarios para Ticket ={TicketId}",
                    comentarios.Count,
                    ticketId
                );

                return Ok(comentarios);
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Error al listar comentarios"
                );
                return StatusCode(500, "Error interno");
            }

        }

        [Authorize(Roles = "admin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Eliminar(int ticketId, int id)
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var email = User.FindFirst(ClaimTypes.Email)?.Value;
            var rol = User.FindFirst(ClaimTypes.Role)?.Value;

            if (userId == null)
            {
                return Unauthorized();
            }
            try
            {
                _logger.LogInformation(
                    "Solicitud de eliminación de comentario. ComentarioId={ComentarioId}, Ticket ={TicketId}",
                    id,
                    ticketId
                );

                var comentario = await _context.comentario
                    .FirstOrDefaultAsync(c => c.Id == id && c.TicketId == ticketId);

                if (comentario == null)
                {
                    _logger.LogWarning(
                        "Intento de eliminar comentario inexistente. Comentario ={ComentarioId}",
                        id
                    );
                    return NotFound("Comentario no existe");
                }

                _context.comentario.Remove(comentario);
                await _context.SaveChangesAsync();

                _logger.LogInformation(
                    "Comentario eliminado. Comentario ={ComentarioId}",
                    id
                );

                return Ok();
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Error al eliminar comentario ={ComentarioId}",
                    ticketId
                );
                return StatusCode(500, "Error interno");
            }

        }

    }

}
