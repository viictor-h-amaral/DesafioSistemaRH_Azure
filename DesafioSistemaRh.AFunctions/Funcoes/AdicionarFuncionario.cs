using System.IO;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;
using DesafioSistemaRh.Core;
using DesafioSistemaRh.Infrastructure.Contextos;
using DesafioSistemaRh.Core.Logs;

namespace DesafioSistemaRh.AFunctions.Funcoes
{
    public class AdicionarFuncionario
    {
        private readonly ILogger<AdicionarFuncionario> _logger;
        private readonly RhContext _context;
        private readonly ATableContext _aTableContext;

        public AdicionarFuncionario(ILogger<AdicionarFuncionario> logger, RhContext context, ATableContext aTableContext)
        {
            _logger = logger;
            _context = context;
            _aTableContext = aTableContext;
        }

        [Function("AdicionarFuncionario")]
        public async Task<IActionResult> Run(
            [HttpTrigger(AuthorizationLevel.Function, "post")] HttpRequest req)
        {
            _logger.LogInformation("Função HTTP trigger acionada! Adicionando funcionário ...");

            // Ler o corpo da requisição
            var requestBody = await new StreamReader(req.Body).ReadToEndAsync();
            var funcionario = JsonSerializer.Deserialize<Funcionario>(requestBody);

            if (funcionario == null)
                return new BadRequestObjectResult("Dados do funcionário inválidos.");

            // Adicionar ao banco de dados
            _context.Funcionarios.Add(funcionario);
            await _context.SaveChangesAsync();

            var guid = Guid.NewGuid().ToString();
            var funcionarioLog = new FuncionarioLog(funcionario, TipoAcaoEnum.Cadastro, guid, guid);

            var tabelaLog = _aTableContext.BuscarTabelaFuncionariosLog();
            tabelaLog.UpsertEntity(funcionarioLog);

            // Retornar o funcionário incluído
            return new OkObjectResult(funcionario);
        }
    }
}