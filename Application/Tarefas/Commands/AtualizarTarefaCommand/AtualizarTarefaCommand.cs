using Application.Models;
using Dominio.Enums;
using MediatR;

namespace Application.Tarefas.Commands.AtualizarTarefaCommand;

public record AtualizarTarefaCommand(Guid Id,
    string Titulo,
    string Descricao,
    enuStatus Status,
    DateTime DataVencimento)  :IRequest<ResponseResult>
{
  
    
}