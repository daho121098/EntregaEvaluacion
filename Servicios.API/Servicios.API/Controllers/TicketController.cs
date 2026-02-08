using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Servicios.API.Conexion;
using Servicios.API.Modelo;
using System.Security.Claims;

namespace Servicios.API.Controllers
{
        [ApiController]
        [Route("api/tickets")]
        public class TicketController : Controller
        {
            private readonly AppDbContext _context;
            private readonly ILogger<TicketController> _logger;

            public TicketController(
                AppDbContext context,
                ILogger<TicketController> logger)
            {
                _context = context;
                _logger = logger;
            }

            [Authorize]
            [HttpPost]
            public async Task<IActionResult> Crear(Ticket ticket)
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
                    if (string.IsNullOrWhiteSpace(ticket.Titulo))
                        return BadRequest("El título es obligatorio");

                    if (ticket.TipoId <= 0 || ticket.AplicacionId <= 0 || ticket.PrioridadId <= 0)
                        return BadRequest("Catálogos inválidos");

                    ticket.CreadoEn = DateTime.UtcNow;
                    ticket.EstadoId = 1;

                    foreach (var item in ticket.comentarios)
                    {
                    item.CreadoEn = DateTime.UtcNow;
                    }

                    _context.ticket.Add(ticket);
                    await _context.SaveChangesAsync();

                    _logger.LogInformation(
                    "Creando ticket. Titulo={Titulo}, Prioridad={PrioridadId}",
                    ticket.Titulo,
                    ticket.PrioridadId
                    );

                    return Ok(ticket);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error al registrar ticket");
                    return StatusCode(500, "Error interno");
                }
            }

            [Authorize]
            [HttpGet]
            public async Task<IActionResult> Listar(
                int? estadoId,
                int? aplicacionId,
                int? prioridadId,
                DateTime? desde,
                DateTime? hasta,
                int page = 1,
                int pageSize = 10)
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
                    var query = _context.ticket.AsQueryable();

                    if (estadoId.HasValue)
                        query = query.Where(t => t.EstadoId == estadoId);

                    if (aplicacionId.HasValue)
                        query = query.Where(t => t.AplicacionId == aplicacionId);

                    if (prioridadId.HasValue)
                        query = query.Where(t => t.PrioridadId == prioridadId);

                    if (desde.HasValue)
                        query = query.Where(t => t.CreadoEn >= desde);

                    if (hasta.HasValue)
                        query = query.Where(t => t.CreadoEn <= hasta);

                    var result = await query
                    .Include(t => t.comentarios)
                    .OrderByDescending(t => t.CreadoEn)
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .ToListAsync();

                _logger.LogInformation("Listado de tickets solicitado");
                    return Ok(result);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error al listar tickets");
                    return StatusCode(500, "Error interno");
                }
            }

            [Authorize]
            [HttpGet("{id}")]
            public async Task<IActionResult> ObtenerPorId(int id)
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
                    var ticket = await _context.ticket
                    .Include(t => t.comentarios)
                    .FirstOrDefaultAsync(t => t.Id == id);

                    if (ticket == null)
                        return NotFound();

                    return Ok(ticket);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error al obtener ticket={Id}", id);
                    return StatusCode(500, "Error interno");
                }
            }

            [Authorize]
            [HttpPut("{id}/estado")]
            public async Task<IActionResult> CambiarEstado(int id, int nuevoEstadoId)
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
                    var ticket = await _context.ticket.FindAsync(id);
                    if (ticket == null)
                        return NotFound("Ticket no encontrado");

                    if (nuevoEstadoId == 4 && ticket.EstadoId != 3)
                    {
                        _logger.LogWarning(
                            "Intento de cerrar ticket sin resolver. TicketId={Id}",
                            id
                        );
                        return BadRequest("No se puede cerrar un ticket sin estar resuelto");
                    }

                    ticket.EstadoId = nuevoEstadoId;
                    ticket.ActualizadoEn = DateTime.UtcNow;

                    await _context.SaveChangesAsync();
                    return Ok(ticket);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error al guardar cambios en TicketId={Id}", id);
                    return StatusCode(500, "Error interno");
                }
            }

            [Authorize(Roles = "admin")]
            [HttpDelete("{id}")]
            public async Task<IActionResult> Eliminar(int id)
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
                    var ticket = await _context.ticket.FindAsync(id);
                    if (ticket == null)
                        return NotFound();

                    _context.ticket.Remove(ticket);
                    await _context.SaveChangesAsync();

                    return NoContent();
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error al eliminar Ticket ={Id}", id);
                    return StatusCode(500, "Error interno");
                }
            }
        }
    }
