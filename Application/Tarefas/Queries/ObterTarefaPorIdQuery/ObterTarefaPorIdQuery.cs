using Application.Models;
using MediatR;

namespace Application.Tarefas.Queries.ObterTarefaPorIdQuery;

public record ObterTarefaPorIdQuery(Guid Id) : IRequest<ResponseResult<TarefaViewModel>>;

