using Application.Models;
using MediatR;

namespace Application.Tarefas.Commands.ExcluirTarefaCommand;

public record ExcluirTarefaCommand(Guid Id) : IRequest<ResponseResult>;