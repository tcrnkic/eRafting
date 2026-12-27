using Rafting.Application.Modules.Fleet.Boats.Commands.Create;
using Rafting.Application.Modules.Fleet.Boats.Commands.Delete;
using Rafting.Application.Modules.Fleet.Boats.Commands.Update;
using Rafting.Application.Modules.Fleet.Boats.Queries.Get;
using Rafting.Application.Modules.Fleet.Boats.Queries.List;
using Rafting.Shared.Constants;

namespace Rafting.API.Controllers;

/// <summary>
/// Čamci agencije (B4). Samo vlasnik agencije; svaki vlasnik vidi i mijenja samo čamce svoje agencije.
/// </summary>
[ApiController]
[Route("[controller]")]
[Authorize(Policy = PolicyNames.Manager)]
public class BoatsController(ISender sender) : ControllerBase
{
    /// <summary>
    /// Lista čamaca uz stranicenje. Filteri su opcionalni i kombinuju se
    /// (<c>search</c> u nazivu, <c>type</c>, <c>condition</c>); ako se zadaju svi, moraju vrijediti svi.
    /// </summary>
    [HttpGet]
    public async Task<PageResult<ListBoatsQueryDto>> List([FromQuery] ListBoatsQuery query, CancellationToken ct)
    {
        return await sender.Send(query, ct);
    }

    /// <summary>Jedan čamac (za formu za izmjenu).</summary>
    [HttpGet("{id:int}")]
    public async Task<GetBoatQueryDto> Get(int id, CancellationToken ct)
    {
        return await sender.Send(new GetBoatQuery { Id = id }, ct);
    }

    /// <summary>Dodaje čamac u agenciju prijavljenog vlasnika.</summary>
    [HttpPost]
    public async Task<ActionResult<int>> Create(CreateBoatCommand command, CancellationToken ct)
    {
        int id = await sender.Send(command, ct);

        // 201 Created + zaglavlje Location koje pokazuje na GET /Boats/{id}.
        return CreatedAtAction(nameof(Get), new { id }, new { id });
    }

    /// <summary>Mijenja čamac. Id dolazi iz adrese, ne iz tijela.</summary>
    [HttpPut("{id:int}")]
    public async Task Update(int id, UpdateBoatCommand command, CancellationToken ct)
    {
        command.Id = id;
        await sender.Send(command, ct);
        // bez povratne vrijednosti -> 204 No Content
    }

    /// <summary>Briše čamac (soft delete).</summary>
    [HttpDelete("{id:int}")]
    public async Task Delete(int id, CancellationToken ct)
    {
        await sender.Send(new DeleteBoatCommand { Id = id }, ct);
    }
}