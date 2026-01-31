using ChamadosService.Api.Data;
using ChamadosService.Api.Services;
using Microsoft.EntityFrameworkCore;
using RabbitMQ.Client;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<ChamadosDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddSingleton<IConnection>(sp =>
{
    var factory = new RabbitMQ.Client.ConnectionFactory
    {
        HostName = "localhost", // ou onde estiver rodando o RabbitMQ
        Port = 5672
    };
    return factory.CreateConnection();
});

builder.Services.AddSingleton<PublisherService>();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();
app.UseAuthorization();
app.MapControllers();
app.Run();
