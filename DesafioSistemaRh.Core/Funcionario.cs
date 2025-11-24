using System;
using System.Collections.Generic;
using System.Text;

namespace DesafioSistemaRh.Core
{
    public class Funcionario
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public string Cpf { get; set; }
        public string Endereco { get; set; }
        public string? Email { get; set; }
        public string Departamento { get; set; }
        public decimal Salario { get; set; }
        public DateTime DataAdmissao { get; set; }

        public Funcionario(int id, string nome, string endereco, string? email, string cpf, string departamento, decimal salario, DateTime dataAdmissao)
        {
            Id = id;
            Nome = nome;
            Endereco = endereco;
            Email = email;
            Cpf = cpf;
            Departamento = departamento;
            Salario = salario;
            DataAdmissao = dataAdmissao;
        }
    }
}
