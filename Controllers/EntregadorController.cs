using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AlugaAPI.Model;
using AlugaAPI.Data;

namespace AlugaAPI.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class EntregadoresController : ControllerBase
    {
        private readonly AppDbContext _context;

        public EntregadoresController(AppDbContext context)
        {
            _context = context;
        }

        // POST /entregadores
        [HttpPost]
        public async Task<IActionResult> CadastrarEntregador([FromBody] Entregadores entregador)
        {
            _context.Entregadores.Add(entregador);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(ConsultarEntregadorPorId),
                new { id = entregador.Identificador }, entregador);
        }

        // GET /entregadores/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> ConsultarEntregadorPorId(string id)
        {
            var entregador = await _context.Entregadores
                .FirstOrDefaultAsync(e => e.Identificador == id);

            if (entregador == null) return NotFound();

            return Ok(entregador);
        }
    }
}


