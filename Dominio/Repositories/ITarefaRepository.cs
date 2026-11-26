using Dominio.Entities;
using Dominio.Enums;

namespace Dominio.Repositories;

public interface ITarefaRepository
{
    Task<List<Tarefa>> ObterTodos();
    
    Task<List<Tarefa>> ObterPorStatusEVencimento(enuStatus status, DateTime dtVencimento);
    Task<Tarefa?> ObterPorId(Guid id);
    Task Cadastrar(Tarefa credor);
    Task Atualizar(Tarefa credor);
    Task Remover(Guid id);
}