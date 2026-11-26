using Dominio.Entities;
using Dominio.Enums;
using Dominio.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories;

public class TarefaRepository : ITarefaRepository
{
    private readonly TarefaDbContext _context;

    public TarefaRepository(TarefaDbContext context)
    {
        _context = context;
    }

    public async Task<List<Tarefa>> ObterTodos()
        => await _context.Tarefas.ToListAsync();

    public async Task<List<Tarefa>> ObterPorStatusEVencimento(enuStatus status, 
                                                        DateTime dtVencimento)
    {
        return await _context.Tarefas.Where(p => p.Status == status &&
                                                 p.DataVencimento.Date == dtVencimento.Date).ToListAsync();

    }

    public async Task<Tarefa?> ObterPorId(Guid id)
        => await _context.Tarefas.FindAsync(id);

    public async Task Cadastrar(Tarefa tarefa)
        => await _context.Tarefas.AddAsync(tarefa);

    public Task Atualizar(Tarefa tarefa)
    {
        _context.Tarefas.Update(tarefa);
        return Task.CompletedTask;
    }

    public async Task Remover(Guid id)
    {
        var tarefa = await ObterPorId(id);
        if (tarefa is not null)
            _context.Tarefas.Remove(tarefa);
    }
}