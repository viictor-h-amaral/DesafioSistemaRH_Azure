using System.Text.Json;
using DesafioSistemaRh.Core;
using DesafioSistemaRh.Core.Logs;
using DesafioSistemaRh.Infrastructure.Contextos;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;

namespace DesafioSistemaRh.AFunctions.Funcoes;

public class RemoverFuncionario
{
    private readonly ILogger<RemoverFuncionario> _logger;
    private readonly RhContext _context;
    private readonly ATableContext _aTableContext;
    public RemoverFuncionario(ILogger<RemoverFuncionario> logger, RhContext context, ATableContext aTableContext)
    {
        _logger = logger;
        _context = context;
        _aTableContext = aTableContext;
    }

    [Function("RemoverFuncionario")]
    public async Task<IActionResult> Run([HttpTrigger(AuthorizationLevel.Function, "delete")] HttpRequest req, int id)
    {
        _logger.LogInformation("Função HTTP trigger acionada! Removendo funcionário ...");

        var funcionarioExclusao = _context.Funcionarios.Find(id);

        if (funcionarioExclusao == null)
            return new BadRequestObjectResult($"Não há funcionário com Id = {id}");

        // Remover o funcionário do banco de dados
        _context.Funcionarios.Remove(funcionarioExclusao);
        await _context.SaveChangesAsync();

        var guid = Guid.NewGuid().ToString();
        var funcionarioLog = new FuncionarioLog(funcionarioExclusao, TipoAcaoEnum.Exclusão, guid, guid);

        var tabelaLog = _aTableContext.BuscarTabelaFuncionariosLog();
        tabelaLog.UpsertEntity(funcionarioLog);

        // Retornar o funcionário excluído
        return new OkObjectResult(funcionarioExclusao);
    }
}