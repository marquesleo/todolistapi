using Application.Models;
using Application.Tarefas.Commands.CadastrarTarefaCommand;
using Moq;

namespace TestProjectApplication;

public class CadastrarTarefaCommandHandlerTests
{
    public CadastrarTarefaCommandHandler GetCommandMock()
    {
        var _repo = new Mock<Dominio.Repositories.ITarefaRepository>();
        var _uwow = new Mock<Dominio.Repositories.IUnitOfWork>();

        var commandHandler = new CadastrarTarefaCommandHandler(_repo.Object, _uwow.Object);
        return commandHandler;
    }

    [Theory]
    [InlineData("Ler Livros", "Ler livro harry potter",Dominio.Enums.enuStatus.Pendente,"2026-11-20")]
    public async Task QuandoCriaUmaTarefaValida_RetornaSucesso(string titulo, string descricao, Dominio.Enums.enuStatus status, DateTime dtVencimento)
    {
        var tarefaCommand = new CadastrarTarefaCommand(titulo, descricao,status, dtVencimento);
    
        var tarefaRepository = new Mock<Dominio.Repositories.ITarefaRepository>();
        tarefaRepository.Setup(x => x.Cadastrar(It.IsAny<Dominio.Entities.Tarefa>()))
            .Returns(Task.FromResult(new ResponseResult<Guid>(new Guid(),"Incluido com sucesso", true)));

        var handler = GetCommandMock();
        var resp = await handler.Handle(tarefaCommand, CancellationToken.None);

        Assert.NotNull(resp);
        Assert.True(resp.Sucesso);
        Assert.Equal(resp.Mensagem, "Incluido com sucesso");
    }


    [Theory]
    [InlineData("", "Descrição válida")]
    [InlineData(" ", "Descrição válida")]
    [InlineData(null, "Descrição válida")]
    public async Task QuandoTituloVazio_RetornaErro(string titulo, string descricao)
    {
        var command = new CadastrarTarefaCommand(titulo, descricao, Dominio.Enums.enuStatus.Pendente, DateTime.Now.AddDays(1));

        var handler = GetCommandMock();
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
        var command = new CadastrarTarefaCommand(titulo, descricao, Dominio.Enums.enuStatus.Pendente, DateTime.Now.AddDays(1));

        var handler = GetCommandMock();
        var resp = await handler.Handle(command, CancellationToken.None);

        Assert.NotNull(resp);
        Assert.False(resp.Sucesso);
        Assert.Equal("Descrição é obrigatória", resp.Mensagem);
    }

}