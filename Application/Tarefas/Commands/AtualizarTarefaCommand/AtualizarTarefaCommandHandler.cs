using Application.Models;
using Dominio.Repositories;
using MediatR;

namespace Application.Tarefas.Commands.AtualizarTarefaCommand;

public record AtualizarTarefaCommandHandler : IRequestHandler<AtualizarTarefaCommand, ResponseResult>
{
    private readonly ITarefaRepository _tarefaRepository;
    private readonly IUnitOfWork _uow;

    public AtualizarTarefaCommandHandler(ITarefaRepository tarefaRepository, IUnitOfWork uow)
    {
        _tarefaRepository = tarefaRepository;
        _uow = uow;
    }

    public async Task<ResponseResult> Handle(AtualizarTarefaCommand request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Titulo))
            return new ResponseResult( "Título é obrigatório", false);

        if (string.IsNullOrWhiteSpace(request.Descricao))
            return new ResponseResult("Descrição é obrigatória", false);
        
        
        await _uow.BeginTransaction(cancellationToken);
        try
        {
            var tarefa = await _tarefaRepository.ObterPorId(request.Id);

            if (tarefa is null)
                return ResponseResult.Failed("Object not found");

            tarefa.AtualizarTarefa(request.Titulo, request.Descricao, request.Status, request.DataVencimento);
            await _tarefaRepository.Atualizar(tarefa);
            await _uow.Commit(cancellationToken);
            return new  ResponseResult("Alterado com sucesso",true);
        }
        catch (Exception e)
        {
            await _uow.Rollback(cancellationToken);                                                                                                                                                                        
            throw;         

        }
      
    }
}