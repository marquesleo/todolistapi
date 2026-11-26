using Application.Models;
using Dominio.Enums;
using MediatR;

namespace Application.Tarefas.Commands.CadastrarTarefaCommand;

public record CadastrarTarefaCommand(string Titulo, 
    string Descricao, 
    enuStatus Status, 
    DateTime DataVencimento): IRequest<ResponseResult<Guid>>
{
   
}