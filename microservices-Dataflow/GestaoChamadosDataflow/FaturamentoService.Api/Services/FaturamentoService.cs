using FaturamentoService.Api.Contracts;
using FaturamentoService.Api.Data;
using FaturamentoService.Api.Domain;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using RabbitMQ.Client;
using System.Diagnostics;
using System.Text;

namespace FaturamentoService.Api.Services
{
    public class FaturamentoService : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ILogger<FaturamentoService> _logger;
        private readonly IModel _channel;

        public FaturamentoService(IServiceScopeFactory scopeFactory, ILogger<FaturamentoService> logger, IConnection connection)
        {
            _scopeFactory = scopeFactory;
            _logger = logger;
            _channel = connection.CreateModel();

            _channel.QueueDeclare(
                queue: "faturamento-itens",
                durable: true,
                exclusive: false,
                autoDelete: false,
                arguments: null);
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("🚀 FaturamentoService iniciado");

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    var result = _channel.BasicGet("faturamento-itens", autoAck: false);
                    if (result is not null)
                    {
                        var message = Encoding.UTF8.GetString(result.Body.ToArray());

                        try
                        {
                            var payload = JsonConvert.DeserializeObject<FaturamentoMessage>(message);
                            if (payload is not null)
                            {
                                var stopwatch = Stopwatch.StartNew();

                                await ProcessarMensagem(payload);

                                stopwatch.Stop();

                                _channel.BasicAck(result.DeliveryTag, multiple: false);

                                // Escreve log em CSV no formato: timestamp,itemId,duracaoMs
                                var logLine = $"{DateTime.UtcNow:O},{payload.ItemChamadoId},{stopwatch.ElapsedMilliseconds}";
                                await File.AppendAllTextAsync("faturamento_metrics.csv", logLine + Environment.NewLine);

                                _logger.LogInformation($"✅ Processado ItemChamadoId={payload.ItemChamadoId} em {stopwatch.ElapsedMilliseconds}ms");
                            }
                            else
                            {
                                _logger.LogWarning("⚠️ Mensagem deserializada como nula.");
                            }
                        }
                        catch (Exception ex)
                        {
                            _logger.LogError(ex, "❌ Erro ao processar mensagem");
                        }
                    }

                    await Task.Delay(10, stoppingToken); // Pequena pausa para não travar CPU
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Erro no loop de leitura da fila");
                    await Task.Delay(1000, stoppingToken);
                }
            }
        }

        private async Task ProcessarMensagem(FaturamentoMessage msg)
        {
            using var scope = _scopeFactory.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<FaturamentoDbContext>();

            var preco = await db.PrecosEquipamento
                .Where(p => p.EquipamentoId == msg.EquipamentoId && p.FornecedorId == msg.FornecedorId && p.Ativo)
                .FirstOrDefaultAsync();

            var cobertura = await db.CoberturasContrato
                .Where(c => c.SistemaId == msg.SistemaId && c.ServicoId == msg.ServicoId && c.FornecedorId == msg.FornecedorId && c.Ativo)
                .FirstOrDefaultAsync();

            var periodoHoje = DateTime.UtcNow.Date;
            var bonus = await db.BonusMultas
                .Where(b => b.FornecedorId == msg.FornecedorId
                         && b.DataInicioPeriodo <= periodoHoje
                         && b.DataFimPeriodo >= periodoHoje)
                .FirstOrDefaultAsync();

            if (preco is null || cobertura is null)
            {
                _logger.LogWarning("⚠️ Dados incompletos para processar faturamento. Item ignorado.");
                return;
            }

            var valorUnitario = preco.Valor;
            var percentualCobertura = cobertura.PercentualCobertura / 100m;
            var percentualBonus = bonus?.Percentual ?? 0m;

            var valorTotal = msg.Quantidade * valorUnitario;
            var valorCoberto = valorTotal * percentualCobertura;
            var valorComBonus = valorCoberto * (1 + percentualBonus / 100m);

            var fatura = new FaturamentoItemChamado
            {
                ItemChamadoId = msg.ItemChamadoId,
                ValorTotal = Math.Round(valorComBonus, 2),
                PercentualCobertura = cobertura.PercentualCobertura,
                PercentualBonusMulta = percentualBonus
            };

            db.FaturamentoItensChamado.Add(fatura);
            await db.SaveChangesAsync();

            _logger.LogInformation($"✅ Faturamento processado: ItemChamadoId={msg.ItemChamadoId}, Valor={fatura.ValorTotal}");
        }
    }
}
