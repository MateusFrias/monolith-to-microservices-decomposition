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
        private readonly HttpClient _client;

        public FaturamentoService(IServiceScopeFactory scopeFactory, ILogger<FaturamentoService> logger, IConnection connection, HttpClient client)
        {
            _scopeFactory = scopeFactory;
            _logger = logger;
            _channel = connection.CreateModel();
            _client = client;

            _channel.QueueDeclare(
                queue: "faturamento-itens-ddd",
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
                    var result = _channel.BasicGet("faturamento-itens-ddd", autoAck: false);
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
                                await File.AppendAllTextAsync("faturamento_metrics_ddd.csv", logLine + Environment.NewLine);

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

            var valorUnitario = await BuscarPreco(msg.EquipamentoId, msg.FornecedorId);
            var cobertura = await BuscarCobertura(msg.ServicoId, msg.SistemaId, msg.FornecedorId, DateTime.Now.Date);
            var bonus = await BuscarBonus(msg.FornecedorId);

            if (valorUnitario is null || cobertura is null)
            {
                _logger.LogWarning("⚠️ Dados incompletos para processar faturamento. Item ignorado.");
                return;
            }

            var percentualCobertura = cobertura / 100m;
            var percentualBonus = bonus ?? 0m;

            var valorTotal = msg.Quantidade * valorUnitario;
            var valorCoberto = valorTotal * percentualCobertura;
            var valorComBonus = valorCoberto * (1 + percentualBonus / 100m);

            var fatura = new FaturamentoItemChamado
            {
                ItemChamadoId = msg.ItemChamadoId,
                ValorTotal = Math.Round((decimal)valorTotal, 2),
                PercentualCobertura = (decimal)percentualCobertura,
                PercentualBonusMulta = percentualBonus
            };

            db.FaturamentoItensChamado.Add(fatura);
            await db.SaveChangesAsync();

            _logger.LogInformation($"✅ Faturamento processado: ItemChamadoId={msg.ItemChamadoId}, Valor={fatura.ValorTotal}");
        }
        public async Task<decimal?> BuscarCobertura(int servicoId, int sistemaId, int fornecedorId, DateTime dataAbertura)
        {
            var url = $"https://localhost:44357/api/Contrato/cobertura" +
              $"?servicoId={servicoId}&sistemaId={sistemaId}&fornecedorId={fornecedorId}&dataAbertura={dataAbertura:O}";

            var response = await _client.GetAsync(url);

            if (!response.IsSuccessStatusCode)
                return null;

            return await response.Content.ReadFromJsonAsync<decimal>();
        }
        public async Task<decimal?> BuscarBonus(int fornecedorId)
        {
            var url = $"https://localhost:44357/api/Contrato/bonus?fornecedorId={fornecedorId}";

            var response = await _client.GetAsync(url);

            if (!response.IsSuccessStatusCode)
                return null;

            return await response.Content.ReadFromJsonAsync<decimal>();
        }
        public async Task<decimal?> BuscarPreco(int equipamentoId, int fornecedorId)
        {
            var url = $"https://localhost:44357/api/Contrato/preco?equipamentoId={equipamentoId}&fornecedorId={fornecedorId}";

            var response = await _client.GetAsync(url);

            if (!response.IsSuccessStatusCode)
                return null;

            return await response.Content.ReadFromJsonAsync<decimal>();
        }


    }
}
