using Microsoft.AspNetCore.Mvc;
using PersonenVerwaltung.Application.DTOs;
using PersonenVerwaltung.Application.Interfaces;

namespace PersonenVerwaltung.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class PersonenController : ControllerBase
{
    private readonly IPersonService _personService;

    public PersonenController(IPersonService personService)
    {
        _personService = personService;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<PersonSummaryDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<PersonSummaryDto>>> GetPersonen(
        [FromQuery] string? name,
        CancellationToken cancellationToken)
    {
        var personen = await _personService.GetPersonenAsync(name, cancellationToken);
        return Ok(personen);
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(PersonDetailDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PersonDetailDto>> GetPersonDetails(
        int id,
        CancellationToken cancellationToken)
    {
        var person = await _personService.GetPersonDetailsAsync(id, cancellationToken);
        return Ok(person);
    }

    [HttpPut("{id:int}/name")]
    [ProducesResponseType(typeof(PersonDetailDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PersonDetailDto>> UpdatePersonName(
        int id,
        [FromBody] UpdatePersonNameRequest request,
        CancellationToken cancellationToken)
    {
        var updated = await _personService.UpdatePersonNameAsync(id, request, cancellationToken);
        return Ok(updated);
    }

    [HttpPost("{id:int}/anschriften")]
    [ProducesResponseType(typeof(AnschriftDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<AnschriftDto>> AddAnschrift(
        int id,
        [FromBody] CreateAnschriftRequest request,
        CancellationToken cancellationToken)
    {
        var created = await _personService.AddAnschriftAsync(id, request, cancellationToken);
        return CreatedAtAction(nameof(GetPersonDetails), new { id }, created);
    }

    [HttpDelete("{id:int}/anschriften/{anschriftId:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> RemoveAnschrift(
        int id,
        int anschriftId,
        CancellationToken cancellationToken)
    {
        await _personService.RemoveAnschriftAsync(id, anschriftId, cancellationToken);
        return NoContent();
    }

    [HttpPost("{id:int}/telefonverbindungen")]
    [ProducesResponseType(typeof(TelefonverbindungDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TelefonverbindungDto>> AddTelefonverbindung(
        int id,
        [FromBody] CreateTelefonverbindungRequest request,
        CancellationToken cancellationToken)
    {
        var created = await _personService.AddTelefonverbindungAsync(id, request, cancellationToken);
        return CreatedAtAction(nameof(GetPersonDetails), new { id }, created);
    }

    [HttpDelete("{id:int}/telefonverbindungen/{telefonverbindungId:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> RemoveTelefonverbindung(
        int id,
        int telefonverbindungId,
        CancellationToken cancellationToken)
    {
        await _personService.RemoveTelefonverbindungAsync(id, telefonverbindungId, cancellationToken);
        return NoContent();
    }
}
