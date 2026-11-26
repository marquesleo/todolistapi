using Application.Models;
using Dominio.Repositories;
using MediatR;

namespace Application.Tarefas.Queries.ObterTarefasPorStatusEVencimento;

public record ObterTarefasPorStatusEVencimentoQueryHandler(ITarefaRepository TarefaRepository)
    : IRequestHandler<ObterTarefasPorStatusEVencimentoQuery, ResponseResult<List<TarefaViewModel>>>
{
    public async Task<ResponseResult<List<TarefaViewModel>>> Handle(ObterTarefasPorStatusEVencimentoQuery request, CancellationToken cancellationToken)
    {
        var tarefas = await TarefaRepository.ObterPorStatusEVencimento(request.status,request.dataVencimento);
        if (tarefas is null)
            return null;

        var tarefaViewModel =  tarefas
            .Select(t => new TarefaViewModel(t.Id, t.Titulo, t.Descricao, t.Status, t.DataVencimento))
            .ToList();
        return new ResponseResult<List<TarefaViewModel>>(tarefaViewModel);
    }
}