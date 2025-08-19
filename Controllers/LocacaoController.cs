using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using AlugaAPI.Model;
using AlugaAPI.Data;

namespace AlugaAPI.Controllers
{
    [ApiController]
    [Route("locacao")]
    public class LocacaoController : ControllerBase
    {
        private readonly AppDbContext _context;

        public LocacaoController(AppDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Alugar uma moto
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> AlugarMoto([FromBody] LocacaoRequest request)
        {
            var locacao = new Locacao
            {
                EntregadorId = request.Entregador_Id,
                MotoId = request.Moto_Id,
                DataInicio = request.Data_Inicio,
                DataTermino = request.Data_Termino,
                DataPrevisaoTermino = request.Data_Previsao_Termino,
                Plano = request.Plano
            };

            _context.Locacoes.Add(locacao);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(ConsultarLocacaoPorId), new { id = locacao.EntregadorId }, locacao);
        }

        /// <summary>
        /// Consultar locação pelo ID do entregador
        /// </summary>
        [HttpGet("{id}")]
        public async Task<IActionResult> ConsultarLocacaoPorId(string id)
        {
            var locacao = await _context.Locacoes.FirstOrDefaultAsync(l => l.EntregadorId == id);
            if (locacao == null) return NotFound();
            return Ok(locacao);
        }

        /// <summary>
        /// Devolver a moto e calcular valor
        /// </summary>
        [HttpPut("{id}/devolucao")]
        public async Task<IActionResult> DevolverMoto(string id, [FromBody] DateTime dataDevolucao)
        {
            var locacao = await _context.Locacoes.FirstOrDefaultAsync(l => l.EntregadorId == id);
            if (locacao == null) return NotFound();

            locacao.DataTermino = dataDevolucao;

            var dias = (dataDevolucao - locacao.DataInicio).TotalDays;
            var valorTotal = dias * 50; // exemplo: R$50/dia

            await _context.SaveChangesAsync();
            return Ok(new { mensagem = "Moto devolvida com sucesso!", valorTotal });
        }
    }

    /// <summary>
    /// Modelo que aparece no Swagger
    /// </summary>
    public class LocacaoRequest
    {
        public string Entregador_Id { get; set; } = string.Empty;
        public string Moto_Id { get; set; } = string.Empty;
        public DateTime Data_Inicio { get; set; }
        public DateTime Data_Termino { get; set; }
        public DateTime Data_Previsao_Termino { get; set; }
        public int Plano { get; set; }
    }
}

