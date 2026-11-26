using Application.Models;
using Dominio.Entities;
using Dominio.Repositories;
using MediatR;

namespace Application.Tarefas.Commands.CadastrarTarefaCommand;

public record CadastrarTarefaCommandHandler : IRequestHandler<CadastrarTarefaCommand, ResponseResult<Guid>>
{
    private readonly ITarefaRepository _tarefaRepository;
    private readonly IUnitOfWork _uow;

    public CadastrarTarefaCommandHandler(ITarefaRepository tarefaRepository, IUnitOfWork uow)
    {
        _tarefaRepository = tarefaRepository;
        _uow = uow;
    }

    public async Task<ResponseResult<Guid>> Handle(CadastrarTarefaCommand request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Titulo))
            return new ResponseResult<Guid>(Guid.Empty, "Título é obrigatório", false);

        if (string.IsNullOrWhiteSpace(request.Descricao))
            return new ResponseResult<Guid>(Guid.Empty, "Descrição é obrigatória", false);

        await _uow.BeginTransaction(cancellationToken);
        try
        {
            var tarefa = new Tarefa(request.Titulo, request.Descricao, request.Status, request.DataVencimento);

            await _tarefaRepository.Cadastrar(tarefa);
            await _uow.Commit(cancellationToken);
            return new ResponseResult<Guid>(tarefa.Id,"Incluido com sucesso");
        }
        catch (Exception e)
        {
            await _uow.Rollback(cancellationToken);                                                                                                                                                                        
            throw;            
        }
       
    }
}