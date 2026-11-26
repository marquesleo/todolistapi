using Application.Models;
using Application.Tarefas.Commands.AtualizarTarefaCommand;
using Dominio.Entities;
using Moq;

namespace TestProjectApplication;

public class AtualizarCadastrarTarefaCommandHandlerTests
{
    public AtualizarTarefaCommandHandler GetCommandMock(Mock<Dominio.Repositories.ITarefaRepository> repo)
    {
        var _uwow = new Mock<Dominio.Repositories.IUnitOfWork>();
       
        var commandHandler = new AtualizarTarefaCommandHandler(repo.Object, _uwow.Object);
        return commandHandler;
    }
    
     [Theory]
    [InlineData("Ler Livros", "Ler livro harry potter",Dominio.Enums.enuStatus.Pendente,"2026-11-20")]
    public async Task QuandoAlteraUmaTarefaValida_RetornaSucesso(string titulo, string descricao, Dominio.Enums.enuStatus status, DateTime dtVencimento)
    {
        var tarefaCommand = new AtualizarTarefaCommand(Guid.NewGuid(), titulo, descricao, status, dtVencimento);
         var tarefaRepository = new Mock<Dominio.Repositories.ITarefaRepository>();
      
        tarefaRepository.Setup(x => x.ObterPorId(It.IsAny<Guid>()))
            .Returns(Task.FromResult<Tarefa>(new Tarefa(titulo, descricao, status, dtVencimento)));
        
        tarefaRepository.Setup(x => x.Atualizar(It.IsAny<Dominio.Entities.Tarefa>()))
            .Returns(Task.FromResult(new ResponseResult("Alterado com sucesso", true)));

       
        
        var handler = GetCommandMock(tarefaRepository);
        var resp = await handler.Handle(tarefaCommand, CancellationToken.None);

        Assert.NotNull(resp);
        Assert.True(resp.Sucesso);
        Assert.Equal(resp.Mensagem, "Alterado com sucesso");
    }


    [Theory]
    [InlineData("", "Descrição válida")]
    [InlineData(" ", "Descrição válida")]
    [InlineData(null, "Descrição válida")]
    public async Task QuandoTituloVazio_RetornaErro(string titulo, string descricao)
    {
        var command = new AtualizarTarefaCommand(Guid.NewGuid(), titulo, descricao, Dominio.Enums.enuStatus.Pendente, DateTime.Now.AddDays(1));
        var repo = new Mock<Dominio.Repositories.ITarefaRepository>();
        var handler = GetCommandMock(repo);
        var resp = await handler.Handle(command, CancellationToken.None);

        Assert.NotNull(resp);
        Assert.False(resp.Sucesso);
        Assert.Equal("Título é obrigatório", resp.Mensagem);
    }

    [Theory]
    [InlineData("Título válido", "")]
    [InlineData("Título válido", " ")]
    [InlineData("Título válido", null)]
    public async Task QuandoDescricaoVazia_RetornaErro(string titulo, string descricao)
    {
        var command = new AtualizarTarefaCommand(Guid.NewGuid(), titulo, descricao, Dominio.Enums.enuStatus.Pendente, DateTime.Now.AddDays(1));
        var repo = new Mock<Dominio.Repositories.ITarefaRepository>();
        var handler = GetCommandMock(repo);
        var resp = await handler.Handle(command, CancellationToken.None);

        Assert.NotNull(resp);
        Assert.False(resp.Sucesso);
        Assert.Equal("Descrição é obrigatória", resp.Mensagem);
    }
}