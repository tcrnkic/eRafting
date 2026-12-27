using Rafting.Application.Modules.Fleet.Equipment.Commands.Create;
using Rafting.Application.Modules.Fleet.Equipment.Commands.Delete;
using Rafting.Application.Modules.Fleet.Equipment.Commands.Update;
using Rafting.Application.Modules.Fleet.Equipment.Queries.Get;
using Rafting.Application.Modules.Fleet.Equipment.Queries.List;
using Rafting.Shared.Constants;

namespace Rafting.API.Controllers;

/// <summary>
/// Oprema agencije (B4). Samo vlasnik agencije; vidi i mijenja samo opremu svoje agencije.
/// </summary>
[ApiController]
[Route("[controller]")]
[Authorize(Policy = PolicyNames.Manager)]
public class EquipmentController(ISender sender) : ControllerBase
{
    /// <summary>
    /// Lista opreme uz stranicenje. Filteri su opcionalni i kombinuju se
    /// (<c>category</c>, <c>condition</c>, <c>size</c>); ako se zadaju svi, moraju vrijediti svi.
    /// </summary>
    [HttpGet]
    public async Task<PageResult<ListEquipmentQueryDto>> List([FromQuery] ListEquipmentQuery query, CancellationToken ct)
    {
        return await sender.Send(query, ct);
    }

    [HttpGet("{id:int}")]
    public async Task<GetEquipmentQueryDto> Get(int id, CancellationToken ct)
    {
        return await sender.Send(new GetEquipmentQuery { Id = id }, ct);
    }

    [HttpPost]
    public async Task<ActionResult<int>> Create(CreateEquipmentCommand command, CancellationToken ct)
    {
        int id = await sender.Send(command, ct);
        return CreatedAtAction(nameof(Get), new { id }, new { id });
    }

    [HttpPut("{id:int}")]
    public async Task Update(int id, UpdateEquipmentCommand command, CancellationToken ct)
    {
        command.Id = id;
        await sender.Send(command, ct);
    }

    [HttpDelete("{id:int}")]
    public async Task Delete(int id, CancellationToken ct)
    {
        await sender.Send(new DeleteEquipmentCommand { Id = id }, ct);
    }
}