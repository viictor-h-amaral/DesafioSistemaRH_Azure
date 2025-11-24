using DesafioSistemaRh.Infrastructure.Contextos;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;

namespace DesafioSistemaRh.AFunctions.Funcoes;

public class BuscarFuncionarios
{
    private readonly ILogger<BuscarFuncionarios> _logger;
    private readonly RhContext _context;

    public BuscarFuncionarios(ILogger<BuscarFuncionarios> logger, RhContext context)
    {
        _logger = logger;
        _context = context;
    }

    [Function("BuscarFuncionarios")]
    public IActionResult Run([HttpTrigger(AuthorizationLevel.Function, "get")] HttpRequest req)
    {
        _logger.LogInformation("C# HTTP trigger function processed a request.");

        //limita a busca para os primeiros 20 funcionarios
        var funcionarios = _context.Funcionarios.Take(20).ToList();

        return new OkObjectResult(funcionarios);
    }
}