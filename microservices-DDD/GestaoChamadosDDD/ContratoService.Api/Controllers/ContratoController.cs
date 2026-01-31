using ContratoService.Api.Data;
using ContratoService.Api.Domain;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ContratoService.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ContratoController : ControllerBase
{
    private readonly ContratoDbContext _context;

    public ContratoController(ContratoDbContext context)
    {
        _context = context;
    }

    [HttpGet("cobertura")]
    public async Task<ActionResult<decimal?>> GetCobertura(
        [FromQuery] int servicoId,
        [FromQuery] int sistemaId,
        [FromQuery] int fornecedorId,
        [FromQuery] DateTime dataAbertura)
    {
        var cobertura = await _context.CoberturasContrato
            .FirstOrDefaultAsync(c =>
                c.ServicoId == servicoId &&
                c.SistemaId == sistemaId &&
                c.FornecedorId == fornecedorId);

        if (cobertura is null)
            return NotFound();

        return Ok(cobertura.PercentualCobertura);
    }

    [HttpGet("bonus")]
    public async Task<ActionResult<decimal?>> GetBonus([FromQuery] int fornecedorId)
    {
        var periodoHoje = DateTime.UtcNow.Date;
        var bonus = await _context.BonusMultas
            .FirstOrDefaultAsync(b => b.FornecedorId == fornecedorId
                            && b.DataInicioPeriodo <= periodoHoje
                            && b.DataFimPeriodo >= periodoHoje);

        if (bonus is null)
            return NotFound();

        return Ok(bonus.Percentual);
    }

    [HttpGet("preco")]
    public async Task<ActionResult<decimal?>> GetPreco(
        [FromQuery] int equipamentoId,
        [FromQuery] int fornecedorId)
    {
        var preco = await _context.PrecosEquipamento
            .FirstOrDefaultAsync(p =>
                p.EquipamentoId == equipamentoId &&
                p.FornecedorId == fornecedorId &&
                p.Ativo);

        if (preco is null)
            return NotFound();

        return Ok(preco.Valor);
    }
}
