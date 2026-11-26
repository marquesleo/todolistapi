using Application.Tarefas.Commands.ExcluirTarefaCommand;
using Dominio.Entities;
using Dominio.Enums;
using Moq;

namespace TestProjectApplication;

public class ExcluirTarefaCommandHandlerTests
{
    public ExcluirTarefaCommandHandler GetCommandMock(Mock<Dominio.Repositories.ITarefaRepository> repo)
    {
        var _uwow = new Mock<Dominio.Repositories.IUnitOfWork>();
       
        var commandHandler = new ExcluirTarefaCommandHandler(repo.Object, _uwow.Object);
        return commandHandler;
    }
    
    [Fact]
    public async Task QuandoExcluiUmaTarefaValida_RetornaSucesso()
    {
        var tarefaCommand = new ExcluirTarefaCommand(Guid.NewGuid());
    
        var tarefaRepository = new Mock<Dominio.Repositories.ITarefaRepository>();
        tarefaRepository.Setup(x => x.Remover(It.IsAny<Guid>()))
            .Returns(Task.CompletedTask);
        
        tarefaRepository.Setup(x => x.ObterPorId(It.IsAny<Guid>()))
            .Returns(Task.FromResult(new Tarefa("","", enuStatus.Concluido, DateTime.Today)));

        var handler = GetCommandMock(tarefaRepository);
        var resp = await handler.Handle(tarefaCommand, CancellationToken.None);

        Assert.NotNull(resp);
        Assert.True(resp.Sucesso);
        Assert.Equal(resp.Mensagem, "Tarefa excluido com sucesso");
    }
}