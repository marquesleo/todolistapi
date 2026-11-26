using Application.Models;
using Dominio.Repositories;
using MediatR;

namespace Application.Tarefas.Queries.ObterTarefaPorIdQuery;

public record ObterTarefaPorIdQueryHandler(ITarefaRepository TarefaRepository) : IRequestHandler<ObterTarefaPorIdQuery, ResponseResult<TarefaViewModel>>
{
    public async Task<ResponseResult<TarefaViewModel>> Handle(ObterTarefaPorIdQuery request, CancellationToken cancellationToken)
    {
        var tarefa = await TarefaRepository.ObterPorId(request.Id);

        if (tarefa is null)
            return new ResponseResult<TarefaViewModel>(null);
      
        var tarefaViewModel = new TarefaViewModel(tarefa.Id,tarefa.Titulo,tarefa.Descricao,tarefa.Status,tarefa.DataVencimento);
        return new ResponseResult<TarefaViewModel>(tarefaViewModel);
    }
}