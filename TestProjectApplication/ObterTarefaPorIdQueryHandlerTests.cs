using Application.Tarefas.Queries.ObterTarefaPorIdQuery;
using Dominio.Entities;
using Dominio.Enums;
using Moq;

namespace TestProjectApplication;

public class ObterTarefaPorIdQueryHandlerTests
{
    public ObterTarefaPorIdQueryHandler GetCommandMock(Mock<Dominio.Repositories.ITarefaRepository> repo)
    {
        var commandHandler = new ObterTarefaPorIdQueryHandler(repo.Object);
        return commandHandler;
    }

    [Fact]
    public async Task QuandoBuscoUmaTarefaValida_RetornaATarefaSucesso()
    {
        
        var tarefaRepository = new Mock<Dominio.Repositories.ITarefaRepository>();
        var commandMock = GetCommandMock(tarefaRepository);

        var tarefa = new Tarefa("Titulo","Descricao", enuStatus.Concluido, DateTime.Today);
      
        tarefaRepository.Setup(x => x.ObterPorId(It.IsAny<Guid>()))
            .Returns(Task.FromResult(tarefa));
        
        
        var query = new ObterTarefaPorIdQuery(Guid.NewGuid());
        var resp = await commandMock.Handle(query,  new CancellationToken());
      
        Assert.NotNull(resp);
        Assert.True(resp.Sucesso);
        Assert.Equal(resp.Dados.Id, tarefa.Id);
    }
}