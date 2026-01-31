using System.Text;
using System.Text.Json;
using ChamadosService.Api.Contracts;
using ChamadosService.Api.Domain;
using Microsoft.EntityFrameworkCore.Metadata;
using RabbitMQ.Client;

namespace ChamadosService.Api.Services
{
    public class PublisherService
    {
        private readonly ILogger<PublisherService> _logger;
        private readonly RabbitMQ.Client.IModel _channel;

        private const string QueueName = "faturamento-itens-ddd";

        public PublisherService(ILogger<PublisherService> logger, IConnection rabbitConnection)
        {
            _logger = logger;
            _channel = rabbitConnection.CreateModel();
            _channel.QueueDeclare(queue: QueueName, durable: true, exclusive: false, autoDelete: false, arguments: null);
        }

        public Task PublicarItemAsync(Chamado chamado, ItemChamado item, CancellationToken ct)
        {
            var message = new ItemChamadoMessage
            {
                ItemChamadoId = item.ItemChamadoId,
                ChamadoId = chamado.ChamadoId,
                SistemaId = chamado.SistemaId,
                ServicoId = chamado.ServicoId,
                FornecedorId = chamado.FornecedorId,
                EquipamentoId = item.EquipamentoId,
                Quantidade = item.Quantidade
            };

            var json = JsonSerializer.Serialize(message);
            var body = Encoding.UTF8.GetBytes(json);

            _channel.BasicPublish(
                exchange: "",
                routingKey: QueueName,
                basicProperties: null,
                body: body
            );

            _logger.LogInformation("📤 Item publicado no RabbitMQ: {ItemChamadoId}", item.ItemChamadoId);

            return Task.CompletedTask;
        }
    }
}
