using GestaoChamados.Data;
using GestaoChamados.Domain;
using Microsoft.EntityFrameworkCore;

namespace GestaoChamados.Services
{
    public class FaturamentoService
    {
        private readonly AppDbContext _db;
        public FaturamentoService(AppDbContext db) => _db = db;

        public async Task<FaturamentoItemChamado> FaturarItemAsync(Chamado chamado, ItemChamado item, CancellationToken ct = default)
        {
            var preco = await _db.PrecosEquipamento.AsNoTracking().FirstOrDefaultAsync(p =>
                p.EquipamentoId == item.EquipamentoId &&
                p.FornecedorId == chamado.FornecedorId &&
                p.Ativo == true, ct);
            if (preco == null) throw new InvalidOperationException($"Não há preço ativo para Equipamento {item.EquipamentoId} com Fornecedor {chamado.FornecedorId}.");

            var cobertura = await _db.CoberturasContrato.AsNoTracking().FirstOrDefaultAsync(c =>
                c.SistemaId == chamado.SistemaId &&
                c.ServicoId == chamado.ServicoId &&
                c.FornecedorId == chamado.FornecedorId &&
                c.Ativo == true, ct);

            var bonus = await _db.BonusMultas.AsNoTracking().FirstOrDefaultAsync(b =>
                b.FornecedorId == chamado.FornecedorId &&
                b.DataInicioPeriodo <= chamado.DataAbertura &&
                b.DataFimPeriodo >= chamado.DataAbertura, ct);

            decimal precoUnit = preco.Valor;
            int qtd = item.Quantidade;
            decimal pc = cobertura?.PercentualCobertura ?? 0m; // 0..100
            decimal pb = bonus?.Percentual ?? 0m;               // -5..+5

            decimal subtotal = precoUnit * qtd;
            decimal aposCobertura = subtotal * (1 - (pc / 100m));
            decimal total = aposCobertura * (1 + (pb / 100m));

            var f = new FaturamentoItemChamado
            {
                ItemChamadoId = item.ItemChamadoId,
                PrecoUnitarioAplicado = precoUnit,
                PercentualCobertura = pc,
                PercentualBonusMulta = pb,
                ValorTotal = decimal.Round(total, 2),
                Moeda = "BRL"
            };

            _db.FaturamentosItemChamado.Add(f);
            await _db.SaveChangesAsync(ct);
            return f;
        }
    }
}
