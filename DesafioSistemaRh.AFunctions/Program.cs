using Azure.Data.Tables;
using DesafioSistemaRh.Infrastructure.Contextos;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

var builder = FunctionsApplication.CreateBuilder(args);

builder.ConfigureFunctionsWebApplication();

builder.Services
    .AddApplicationInsightsTelemetryWorkerService()
    .ConfigureFunctionsApplicationInsights();

// Definição/configuração do contexto e ligação com o banco de dados SQL Server via EF
builder.Services.AddDbContext<RhContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("SqlConnection")));

// Singleton: haverá apenas uma instância de TableServiceClient durante todo o tempo de vida da aplicação
builder.Services.AddSingleton<TableServiceClient>(sp =>
{
    var connectionString = builder.Configuration.GetConnectionString("TableStorageConnection");
    return new TableServiceClient(connectionString);
});

builder.Build().Run();
