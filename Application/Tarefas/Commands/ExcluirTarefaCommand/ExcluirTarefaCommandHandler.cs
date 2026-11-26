using Application.Models;
using Dominio.Repositories;
using MediatR;

namespace Application.Tarefas.Commands.ExcluirTarefaCommand;

public record ExcluirTarefaCommandHandler(ITarefaRepository tarefaRepository, IUnitOfWork uow) : IRequestHandler<ExcluirTarefaCommand, ResponseResult>
{
    public async Task<ResponseResult> Handle(ExcluirTarefaCommand request, CancellationToken cancellationToken)
    {
        await uow.BeginTransaction(cancellationToken); 
        try
        {
            var tarefa = await tarefaRepository.ObterPorId(request.Id);
            if (tarefa is null)
                return ResponseResult.Failed("Tarefa não encontrada");

            await tarefaRepository.Remover(tarefa.Id);
            await uow.Commit(cancellationToken);
            return new ResponseResult("Tarefa excluido com sucesso",true);
        }
        catch (Exception e)
        {
            await uow.Rollback(cancellationToken);                                                                                                                                                                        
            throw;    
        }
      
    }
}