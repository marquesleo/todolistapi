using Dominio.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence;

public class TarefaDbContext : DbContext
{
    public TarefaDbContext(
        DbContextOptions<TarefaDbContext> options)
        : base(options)
    {
    }

    public DbSet<Tarefa> Tarefas { get; set; }


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Tarefa>(e => { e.HasKey(f => f.Id); });

        base.OnModelCreating(modelBuilder);
    }
}