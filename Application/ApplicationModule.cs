using Application.Tarefas.Commands.AtualizarTarefaCommand;
using Application.Tarefas.Commands.CadastrarTarefaCommand;
using Application.Tarefas.Commands.ExcluirTarefaCommand;
using Application.Tarefas.Queries.ObterTarefaPorIdQuery;
using Application.Tarefas.Queries.ObterTarefasPorStatusEVencimento;
using Application.Tarefas.Queries.ObterTodasTarefasQuery;
using Microsoft.Extensions.DependencyInjection;

namespace Application;

public static class ApplicationModule
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddMediator();

        return services;
    }

    private static IServiceCollection AddMediator(this IServiceCollection services)
    {
        services.AddMediatR(o => o.RegisterServicesFromAssemblyContaining<CadastrarTarefaCommand>());
        services.AddMediatR(o => o.RegisterServicesFromAssemblyContaining<AtualizarTarefaCommand>());
        services.AddMediatR(o => o.RegisterServicesFromAssemblyContaining<ExcluirTarefaCommand>());
        services.AddMediatR(o => o.RegisterServicesFromAssemblyContaining<ObterTarefaPorIdQuery>());
        services.AddMediatR(o => o.RegisterServicesFromAssemblyContaining<ObterTodasTarefasQuery>());
        services.AddMediatR(o => o.RegisterServicesFromAssemblyContaining<ObterTarefasPorStatusEVencimentoQuery>());
        return services;
    }
}