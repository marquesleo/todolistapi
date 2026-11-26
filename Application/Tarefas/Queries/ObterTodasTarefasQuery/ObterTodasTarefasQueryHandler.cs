using Application.Models;
using Dominio.Repositories;
using MediatR;

namespace Application.Tarefas.Queries.ObterTodasTarefasQuery;

public record ObterTodasTarefasQueryHandler(ITarefaRepository TarefaRepository) : IRequestHandler<ObterTodasTarefasQuery, ResponseResult<List<TarefaViewModel>>>
{
    public async Task<ResponseResult<List<TarefaViewModel>>> Handle(ObterTodasTarefasQuery request, CancellationToken cancellationToken)
    {
        var tarefas = await TarefaRepository.ObterTodos();
        if (tarefas is null)
            return null;

        var tarefaViewModel =  tarefas
            .Select(t => new TarefaViewModel(t.Id, t.Titulo, t.Descricao, t.Status, t.DataVencimento))
            .ToList();
        return new ResponseResult<List<TarefaViewModel>>(tarefaViewModel);
        
    }
}