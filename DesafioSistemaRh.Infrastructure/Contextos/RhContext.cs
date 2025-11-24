using DesafioSistemaRh.Core;
using Microsoft.EntityFrameworkCore;

namespace DesafioSistemaRh.Infrastructure.Contextos
{
    public class RhContext : DbContext
    {
        public RhContext(DbContextOptions<RhContext> options) : base(options)
        {

        }

        public DbSet<Funcionario> Funcionarios { get; set; }
    }
}
