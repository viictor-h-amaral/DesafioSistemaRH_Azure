using System;
using System.Collections.Generic;
using System.Text;
using Azure.Data.Tables;

namespace DesafioSistemaRh.Infrastructure.Contextos
{
    public class ATableContext
    {
        private readonly TableServiceClient _tableServiceClient;
        private const string _tableName = "FuncionariosLogs";

        public ATableContext(TableServiceClient tableServiceCliente)
        {
            _tableServiceClient = tableServiceCliente;
        }

        public TableClient BuscarTabelaFuncionariosLog()
        {
            var tableClient = _tableServiceClient.GetTableClient(_tableName);

            tableClient.CreateIfNotExists();
            return tableClient;
        }
    }
}
