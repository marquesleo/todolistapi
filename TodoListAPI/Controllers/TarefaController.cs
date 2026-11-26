using Application.Tarefas.Commands.AtualizarTarefaCommand;
using Application.Tarefas.Commands.CadastrarTarefaCommand;
using Application.Tarefas.Commands.ExcluirTarefaCommand;
using Application.Tarefas.Queries.ObterTarefaPorIdQuery;
using Application.Tarefas.Queries.ObterTarefasPorStatusEVencimento;
using Application.Tarefas.Queries.ObterTodasTarefasQuery;
using Dominio.Enums;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace TodoListAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TarefaController(IMediator mediator) : ControllerBase
    {
        /// <summary>
        /// Criar tarefa
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> Criar(
            [FromBody] CadastrarTarefaRequest request,
            CancellationToken cancellationToken)
        {
            var command = request.ToCommand();

            var result = await mediator.Send(command, cancellationToken);

            if (!result.Sucesso)
                return BadRequest(new { error = result.Mensagem });

            return Ok();
        }
        
        /// <summary>
        /// Retorna tarefa por  id
        /// </summary>
        [HttpGet("{id:guid}")]
        public async Task<IActionResult> ObterPorId(
            Guid id,
            CancellationToken cancellationToken)
        {
            var tarefa = await mediator.Send(
                new ObterTarefaPorIdQuery(id),
                cancellationToken
            );

            if (tarefa is null)
                return NotFound();

            return Ok(tarefa.Dados);
        }
        
        /// <summary>
        /// Retorna todas tarefa
        /// </summary>
        [HttpGet()]
        public async Task<IActionResult> ObterTodasTarefas(
            CancellationToken cancellationToken)
        {
            var tarefas = await mediator.Send(
                new ObterTodasTarefasQuery(),
                cancellationToken
            );

            if (tarefas is null)
                return NotFound();

            return Ok(tarefas.Dados);
        }
        
        /// <summary>
        /// Retorna todas tarefa por status e vencimento
        /// </summary>
        [HttpGet()]
        public async Task<IActionResult> ObterPorStatusEVencimento(enuStatus  status,DateTime dtVencimento,
            CancellationToken cancellationToken)
        {
            var tarefas = await mediator.Send(
                new ObterTarefasPorStatusEVencimentoQuery(status, dtVencimento),
                cancellationToken
            );

            if (tarefas is null)
                return NotFound();

            return Ok(tarefas.Dados);
        }
        
        
        /// <summary>
        /// Alterar  Tarefa
        /// </summary>
        [HttpPut("{id:guid}")]
       
        public async Task<IActionResult> Update(
            Guid id,
            [FromBody] AtualizarTarefaRequest request,
            CancellationToken cancellationToken)
        {
            var result = await mediator.Send(
                request.ToCommand(id),
                cancellationToken
            );

            if (!result.Sucesso)
                return NotFound();

            return Ok();
        }
        
        /// <summary>
        /// Deletes an branch
        /// </summary>
        [HttpDelete("{id:guid}")]
            public async Task<IActionResult> Excluir(
            Guid id,
            CancellationToken cancellationToken)
            {
                var result = await mediator.Send(
                    new ExcluirTarefaCommand(id),
                cancellationToken
            );

            if (!result.Sucesso)
                return NotFound(result.Mensagem);

            return NoContent();
        }
        
        
    }
}
