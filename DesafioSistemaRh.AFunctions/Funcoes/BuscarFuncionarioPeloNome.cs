using System.Linq;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;
using DesafioSistemaRh.Infrastructure.Contextos;

namespace DesafioSistemaRh.AFunctions.Funcoes;

public class BuscarFuncionarioPeloNome
{
    private readonly ILogger<BuscarFuncionarioPeloNome> _logger;
    private readonly RhContext _context;

    public BuscarFuncionarioPeloNome(ILogger<BuscarFuncionarioPeloNome> logger, RhContext context)
    {
        _logger = logger;
        _context = context;
    }

    [Function("BuscarFuncionarioPeloNome")]
    public IActionResult Run([HttpTrigger(AuthorizationLevel.Function, "get")] HttpRequest req)
    {
        _logger.LogInformation("C# HTTP trigger function processed a request.");

        string nome = req.Query["nome"];
        if (string.IsNullOrWhiteSpace(nome))
            return new BadRequestObjectResult("Parâmetro 'nome' é obrigatório.");

        var funcionarios = _context.Funcionarios
            .Where(f => f.Nome.Contains(nome))
            .ToList();

        return new OkObjectResult(funcionarios);
    }
}