using Dominio.Enums;

namespace Application.Tarefas.Queries;

public record TarefaViewModel(Guid Id, string Titulo, string Descricao, enuStatus Status, DateTime DataVencimento);