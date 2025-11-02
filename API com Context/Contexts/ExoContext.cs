using Exo.WebApi.Models;
using Microsoft.EntityFrameworkCore;
using System.Data.SqlClient;
using Microsoft.Data.SqlClient;

namespace Exo.WebApi.Contexts
{
    public class ExoContext : DbContext
    {
        // Construtor padrão (pode ser usado para testes ou injeção simples)
        public ExoContext()
        {
        }

        // Construtor que recebe as opções de configuração do DbContext (recomendado para injeção de dependência)
        public ExoContext(DbContextOptions<ExoContext> options) : base(options)
        {
        }

        // Configura a conexão com o banco de dados se não foi configurada externamente (ex: no Startup.cs)
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                // A string de conexão usa a Autenticação do Windows e a instância SQLEXPRESS no localhost
                // O nome do banco de dados é 'ExoApi'
                optionsBuilder.UseSqlServer("Server=localhost\\WIN-8TNHS0EDBOL;Database=ExoApi;Trusted_Connection=True;Encrypt=False");

                /* // Exemplo 1: Usando Autenticação SQL (User ID e Password)
                // optionsBuilder.UseSqlServer("User ID=sa;Password=admin;Server=localhost;Database=ExoApi;Trusted_Connection=False");

                // Exemplo 2: Outra forma de escrever a conexão com Autenticação do Windows
                // optionsBuilder.UseSqlServer("Server=localhost\\SQLEXPRESS;Database=ExoApi;Trusted_Connection=True");
                */
            }
        }

        // Representa a tabela 'Projetos' no banco de dados
        public DbSet<Projeto> Projetos { get; set; }
    }
}