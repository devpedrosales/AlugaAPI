using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AlugaAPI.Data;
using AlugaAPI.Model;

namespace AlugaAPI.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class MotosController : ControllerBase
    {
        private readonly AppDbContext _context;

        public MotosController(AppDbContext context)
        {
            _context = context;
        }

        // POST /motos  -> Cadastrar uma nova moto
        [HttpPost]
        public async Task<IActionResult> CadastrarMoto([FromBody] Motos moto)
        {
            _context.Motos.Add(moto);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(ConsultarMotoPorId), new { id = moto.Identificador }, moto);
        }

        // GET /motos -> Consultar todas as motos
        [HttpGet]
        public async Task<IActionResult> ConsultarMotos()
        {
            var motos = await _context.Motos.ToListAsync();
            return Ok(motos);
        }

        // GET /motos/{id} -> Consultar moto por Id
        [HttpGet("{id}")]
        public async Task<IActionResult> ConsultarMotoPorId(int id)
        {
            var moto = await _context.Motos.FindAsync(id);
            if (moto == null) return NotFound();
            return Ok(moto);
        }

        // PUT /motos/{id}/placa -> Modificar a placa de uma moto
        [HttpPut("{id}/placa")]
        public async Task<IActionResult> AtualizarPlaca(int id, [FromBody] string novaPlaca)
        {
            var moto = await _context.Motos.FindAsync(id);
            if (moto == null) return NotFound();

            moto.Placa = novaPlaca;
            await _context.SaveChangesAsync();
            return Ok(new { mensagem = "Placa atualizada com sucesso!", moto });
        }

        // DELETE /motos/{id} -> Remover uma moto
        [HttpDelete("{id}")]
        public async Task<IActionResult> RemoverMoto(int id)
        {
            var moto = await _context.Motos.FindAsync(id);
            if (moto == null) return NotFound();

            _context.Motos.Remove(moto);
            await _context.SaveChangesAsync();
            return Ok(new { mensagem = "Moto removida com sucesso!" });
        }
    }
}



