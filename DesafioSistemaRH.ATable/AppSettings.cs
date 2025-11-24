using System;
using System.Collections.Generic;
using System.Text;

namespace DesafioSistemaRH.ATable
{
    public static class AppSettings
    {
        public static string SaConnectionString { get; }
        public static string AzureTableName { get; }

        static AppSettings()
        {
            AzureTableName = //preciso buscar essa informação do arquivo appsettings.json, como posso fazer isso?


            AppContext.BaseDirectory)
                .AddJsonFile("appsettings.json")
        }
    }
}
