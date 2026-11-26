using Application.Models;
using MediatR;

namespace Application.Tarefas.Queries.ObterTodasTarefasQuery;

public record ObterTodasTarefasQuery() : IRequest<ResponseResult<List<TarefaViewModel>>>;