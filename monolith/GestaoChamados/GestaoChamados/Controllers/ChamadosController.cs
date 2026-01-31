using GestaoChamados.Contracts;
using GestaoChamados.Data;
using GestaoChamados.Domain;
using GestaoChamados.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GestaoChamados.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ChamadosController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly FaturamentoService _fat;

    public ChamadosController(AppDbContext db, FaturamentoService fat)
    {
        _db = db;
        _fat = fat;
    }

    [HttpPost]
    public async Task<ActionResult<CreateChamadoResponse>> AbrirChamado([FromBody] CreateChamadoRequest req, CancellationToken ct)
    {
        // 🔎 Busca IDs a partir dos nomes recebidos
        var sistemaId = await _db.Sistemas
            .Where(s => s.Nome == req.Sistema)
            .Select(s => s.SistemaId)
            .FirstOrDefaultAsync(ct);

        var servicoId = await _db.Servicos
            .Where(s => s.Nome == req.Servico)
            .Select(s => s.ServicoId)
            .FirstOrDefaultAsync(ct);

        var fornecedorId = await _db.Fornecedores
            .Where(f => f.RazaoSocial == req.Fornecedor)
            .Select(f => f.FornecedorId)
            .FirstOrDefaultAsync(ct);

        if (sistemaId == 0 || servicoId == 0 || fornecedorId == 0)
            return BadRequest("Sistema, serviço ou fornecedor inválido.");

        // 1) cria o chamado
        var chamado = new Chamado
        {
            SistemaId = sistemaId,
            ServicoId = servicoId,
            FornecedorId = fornecedorId,
            Descricao = req.Descricao
        };
        _db.Chamados.Add(chamado);
        await _db.SaveChangesAsync(ct);

        int itensCriados = 0, faturasCriadas = 0;
        decimal totalFaturado = 0m;

        // 2) Cria e fatura itens, se houver
        if (req.Itens is { Count: > 0 })
        {
            using var tx = await _db.Database.BeginTransactionAsync(ct);

            foreach (var it in req.Itens)
            {
                var equipamentoId = await _db.Equipamentos
                    .Where(e => e.Nome == it.Equipamento)
                    .Select(e => e.EquipamentoId)
                    .FirstOrDefaultAsync(ct);

                if (equipamentoId == 0)
                    return BadRequest($"Equipamento inválido: {it.Equipamento}");

                var item = new ItemChamado
                {
                    ChamadoId = chamado.ChamadoId,
                    EquipamentoId = equipamentoId,
                    Quantidade = it.Quantidade
                };
                _db.ItensChamado.Add(item);
                await _db.SaveChangesAsync(ct);

                var f = await _fat.FaturarItemAsync(chamado, item, ct);
                itensCriados++;
                faturasCriadas++;
                totalFaturado += f.ValorTotal;
            }

            await tx.CommitAsync(ct);
        }

        return CreatedAtAction(nameof(ObterChamado), new { id = chamado.ChamadoId },
            new CreateChamadoResponse(chamado.ChamadoId, chamado.DataAbertura, chamado.DataFinalizacao,
                itensCriados, faturasCriadas, totalFaturado));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<CreateChamadoResponse>> ObterChamado([FromRoute] int id)
    {
        var c = await _db.Chamados.AsNoTracking().FirstOrDefaultAsync(x => x.ChamadoId == id);
        if (c == null) return NotFound();
        return new CreateChamadoResponse(c.ChamadoId, c.DataAbertura, c.DataFinalizacao, 0, 0, 0m);
    }
}
