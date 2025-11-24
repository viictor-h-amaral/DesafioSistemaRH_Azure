using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;
using Azure;
using Azure.Data.Tables;
using DesafioSistemaRh.Core;

namespace DesafioSistemaRh.Core.Logs
{
    public class FuncionarioLog : Funcionario, ITableEntity
    {
        public FuncionarioLog(Funcionario funcionario, TipoAcaoEnum tipoAcao, string partitionKey, string rowKey)
            : base(funcionario.Id, funcionario.Nome, funcionario.Endereco, funcionario.Email, funcionario.Cpf, funcionario.Departamento, funcionario.Salario, funcionario.DataAdmissao)
        {
            TipoAcao = tipoAcao;
            JSON = JsonSerializer.Serialize(funcionario);
            PartitionKey = partitionKey;
            RowKey = rowKey;
        }

        public TipoAcaoEnum TipoAcao { get; set; }
        public string JSON { get; set; }
        public string PartitionKey { get; set; }
        public string RowKey { get; set; }
        public DateTimeOffset? Timestamp { get; set; }
        public ETag ETag { get; set; }
    }
}
