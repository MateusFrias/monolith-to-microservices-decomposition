using ChamadosService.Api.Contracts;
using ChamadosService.Api.Data;
using ChamadosService.Api.Domain;
using ChamadosService.Api.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ChamadosService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ChamadosController : ControllerBase
    {
        private readonly ChamadosDbContext _db;
        private readonly PublisherService _publisher;

        public ChamadosController(ChamadosDbContext db, PublisherService publisher)
        {
            _db = db;
            _publisher = publisher;
        }

        [HttpPost]
        public async Task<ActionResult<CreateChamadoResponse>> AbrirChamado([FromBody] CreateChamadoRequest req, CancellationToken ct)
        {
            // Buscar IDs com base nos nomes recebidos
            var sistemaId = await _db.Sistemas
                .Where(s => s.Nome == req.SistemaNome)
                .Select(s => s.SistemaId)
                .FirstOrDefaultAsync(ct);

            var servicoId = await _db.Servicos
                .Where(s => s.Nome == req.ServicoNome)
                .Select(s => s.ServicoId)
                .FirstOrDefaultAsync(ct);

            var fornecedorId = await _db.Fornecedores
                .Where(f => f.RazaoSocial == req.FornecedorRazaoSocial)
                .Select(f => f.FornecedorId)
                .FirstOrDefaultAsync(ct);

            if (sistemaId == 0 || servicoId == 0 || fornecedorId == 0)
                return BadRequest("Sistema, serviço ou fornecedor inválido.");

            var chamado = new Chamado
            {
                SistemaId = sistemaId,
                ServicoId = servicoId,
                FornecedorId = fornecedorId,
                Descricao = req.Descricao
            };

            _db.Chamados.Add(chamado);
            await _db.SaveChangesAsync(ct); // para obter o ID

            int itensCriados = 0;

            if (req.Itens is { Count: > 0 })
            {
                using var tx = await _db.Database.BeginTransactionAsync(ct);

                foreach (var it in req.Itens)
                {
                    var equipamentoId = await _db.Equipamentos
                        .Where(e => e.Nome == it.EquipamentoNome)
                        .Select(e => e.EquipamentoId)
                        .FirstOrDefaultAsync(ct);

                    if (equipamentoId == 0)
                        return BadRequest($"Equipamento '{it.EquipamentoNome}' não encontrado.");

                    var item = new ItemChamado
                    {
                        ChamadoId = chamado.ChamadoId,
                        EquipamentoId = equipamentoId,
                        Quantidade = it.Quantidade
                    };

                    _db.ItensChamado.Add(item);
                    await _db.SaveChangesAsync(ct); // pega o ItemChamadoId

                    await _publisher.PublicarItemAsync(chamado, item, ct);
                    itensCriados++;
                }

                await tx.CommitAsync(ct);
            }

            return CreatedAtAction(nameof(ObterChamado), new { id = chamado.ChamadoId },
                new CreateChamadoResponse(chamado.ChamadoId, chamado.DataAbertura, chamado.DataFinalizacao, itensCriados, itensCriados, 0m));
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<CreateChamadoResponse>> ObterChamado([FromRoute] int id)
        {
            var c = await _db.Chamados.AsNoTracking().FirstOrDefaultAsync(x => x.ChamadoId == id);
            if (c == null) return NotFound();
            return new CreateChamadoResponse(c.ChamadoId, c.DataAbertura, c.DataFinalizacao, 0, 0, 0m);
        }
    }
}
