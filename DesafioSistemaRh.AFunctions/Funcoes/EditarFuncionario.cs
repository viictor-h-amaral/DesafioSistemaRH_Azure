using System.Text.Json;
using DesafioSistemaRh.Core;
using DesafioSistemaRh.Core.Logs;
using DesafioSistemaRh.Infrastructure.Contextos;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;

namespace DesafioSistemaRh.AFunctions.Funcoes;

public class EditarFuncionario
{
    private readonly ILogger<EditarFuncionario> _logger;
    private readonly RhContext _context;
    private readonly ATableContext _aTableContext;

    public EditarFuncionario(ILogger<EditarFuncionario> logger, RhContext context, ATableContext aTableContext)
    {
        _logger = logger;
        _context = context;
        _aTableContext = aTableContext;
    }

    [Function("EditarFuncionario")]
    public async Task<IActionResult> Run([HttpTrigger(AuthorizationLevel.Function, "put")] HttpRequest req)
    {
        _logger.LogInformation("Função HTTP trigger acionada! Editando funcionário ...");

        // Ler o corpo da requisição
        var requestBody = await new StreamReader(req.Body).ReadToEndAsync();
        var funcionarioAlteracao = JsonSerializer.Deserialize<Funcionario>(requestBody);

        if (funcionarioAlteracao == null)
            return new BadRequestObjectResult("Dados do funcionário inválidos.");

        //Buscar o funcionário atual no banco de dados
        var funcionarioAtual = _context.Funcionarios.Find(funcionarioAlteracao.Id);

        if (funcionarioAtual is null)
            return new BadRequestObjectResult($"Não há funcionário com id = {funcionarioAlteracao.Id}");

        // Atualizar os dados do funcionário
        funcionarioAtual.Nome = funcionarioAlteracao.Nome;
        funcionarioAtual.Cpf = funcionarioAlteracao.Cpf;
        funcionarioAtual.Endereco = funcionarioAlteracao.Endereco;
        funcionarioAtual.Email = funcionarioAlteracao.Email;
        funcionarioAtual.Departamento = funcionarioAlteracao.Departamento;
        funcionarioAtual.Salario = funcionarioAlteracao.Salario;
        funcionarioAtual.DataAdmissao = funcionarioAlteracao.DataAdmissao;

        // Salvar as alterações no banco de dados
        _context.Funcionarios.Update(funcionarioAtual);
        await _context.SaveChangesAsync();

        var guid = Guid.NewGuid().ToString();
        var funcionarioLog = new FuncionarioLog(funcionarioAlteracao, TipoAcaoEnum.Modificação, guid, guid);

        var tabelaLog = _aTableContext.BuscarTabelaFuncionariosLog();
        tabelaLog.UpsertEntity(funcionarioLog);

        // Retornar o funcionário incluído
        return new OkObjectResult(funcionarioAtual);
    }
}