using Agenda.Domain.Commands;
using Agenda.Domain.Queries;
using Agenda.Handlers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Agenda.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class ContatosController : ControllerBase
{
    private readonly ContatoCommandHandler _commandHandler;
    private readonly ContatoQueryHandler _queryHandler;

    public ContatosController(ContatoCommandHandler cmd, ContatoQueryHandler qry)
    {
        _commandHandler = cmd;
        _queryHandler = qry;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll() =>
        Ok(await _queryHandler.Handle(new GetAllContatosQuery()));

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var result = await _queryHandler.Handle(new GetContatoByIdQuery(id));
        return result is null ? NotFound() : Ok(result);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateContatoCommand cmd)
    {
        var result = await _commandHandler.Handle(cmd);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateContatoCommand cmd)
    {
        if (id != cmd.Id) return BadRequest();
        var result = await _commandHandler.Handle(cmd);
        return result is null ? NotFound() : Ok(result);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var ok = await _commandHandler.Handle(new DeleteContatoCommand(id));
        return ok ? NoContent() : NotFound();
    }
}
