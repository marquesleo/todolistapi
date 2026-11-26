using Dominio.Enums;

namespace Dominio.Entities;

public class Tarefa
{
    public Tarefa(string titulo, string descricao, enuStatus status, DateTime dataVencimento)
    {
        Id = Guid.NewGuid();
        Titulo = titulo;
        Descricao = descricao;
        Status = status;
        DataVencimento = dataVencimento;
    }

    public Guid Id { get; set; }
    public string Titulo { get; set; }
    public string Descricao { get; set; }
    public enuStatus Status { get; set; }
    public DateTime DataVencimento { get; set; }

    public void AtualizarTarefa(string titulo, string descricao, enuStatus status, DateTime dataVencimento)
    {
        Titulo = titulo;
        Descricao = descricao;
        Status = status;
        DataVencimento = dataVencimento;
    }
}