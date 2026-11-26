using Application.Models;
using Dominio.Enums;
using MediatR;

namespace Application.Tarefas.Queries.ObterTarefasPorStatusEVencimento;

public record ObterTarefasPorStatusEVencimentoQuery(enuStatus status,
                                                    DateTime dataVencimento) : IRequest<ResponseResult<List<TarefaViewModel>>>;