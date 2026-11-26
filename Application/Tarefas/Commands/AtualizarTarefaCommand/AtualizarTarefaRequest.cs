using System.ComponentModel.DataAnnotations;
using Dominio.Enums;

namespace Application.Tarefas.Commands.AtualizarTarefaCommand;

public record AtualizarTarefaRequest(
    [Required(ErrorMessage = "Título é obrigatório")]
    [MinLength(1, ErrorMessage = "Título não pode ser vazio")]
    string Titulo,

    [Required(ErrorMessage = "Descrição é obrigatória")]
    [MinLength(1, ErrorMessage = "Descrição não pode ser vazia")]
    string Descricao,
    enuStatus Status,
    DateTime DataVencimento)
{
    public AtualizarTarefaCommand ToCommand(Guid id)
    {
        return new AtualizarTarefaCommand(id, Titulo, Descricao, Status, DataVencimento);   
    }
}