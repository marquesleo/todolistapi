using Application.Tarefas.Queries.ObterTodasTarefasQuery;
using Dominio.Entities;
using Dominio.Enums;
using Moq;

namespace TestProjectApplication;

public class ObterTodasTarefasQueryHandlerTests
{
    public ObterTodasTarefasQueryHandler GetCommandMock(Mock<Dominio.Repositories.ITarefaRepository> repo)
    {
        var commandHandler = new ObterTodasTarefasQueryHandler(repo.Object);
        return commandHandler;
    }

    [Fact]
    public async Task QuandoBuscoTodasTarefasValida_RetornaTodasTarefasSucesso()
    {
        
        var tarefaRepository = new Mock<Dominio.Repositories.ITarefaRepository>();
        var commandMock = GetCommandMock(tarefaRepository);

        var tarefa1 = new Tarefa("Titulo1","Descricao2", enuStatus.Concluido, DateTime.Today);
        var tarefa2 = new Tarefa("Titulo2","Descricao2", enuStatus.Pendente, DateTime.Today);
        var tarefa3 = new Tarefa("Titulo3","Descricao3", enuStatus.EmAndamento, DateTime.Today);

        var lstTarefas = new List<Tarefa>();
        lstTarefas.Add(tarefa1);
        lstTarefas.Add(tarefa2);
        lstTarefas.Add(tarefa3);
        
        
        tarefaRepository.Setup(x => x.ObterTodos())
            .Returns(Task.FromResult(lstTarefas));
        
        
        var query = new ObterTodasTarefasQuery();
        var resp = await commandMock.Handle(query,  new CancellationToken());
      
        Assert.NotNull(resp);
        Assert.True(resp.Sucesso);
        Assert.Equal(resp.Dados.Count,lstTarefas.Count );
    }
}