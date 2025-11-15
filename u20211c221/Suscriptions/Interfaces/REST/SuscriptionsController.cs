using System.Net.Mime;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using u20211c221.Suscriptions.Application.Internal.QueryServices;
using u20211c221.Suscriptions.Domain.Model.Commands;
using u20211c221.Suscriptions.Domain.Model.Queries;
using u20211c221.Suscriptions.Domain.Services;
using u20211c221.Suscriptions.Interfaces.REST.Resources;
using u20211c221.Suscriptions.Interfaces.REST.Transform;

namespace u20211c221.Suscriptions.Interfaces.REST;

[ApiController]
[Route("api/v1/[controller]")]
[Produces(MediaTypeNames.Application.Json)]
[SwaggerTag("Suscriptions endpoints")]
public class SuscriptionsController(
    ISuscriptionCommandService suscriptionCommandService,
    ISuscriptionQueryService suscriptionQueryService) : ControllerBase
{
    [HttpGet("{id:int}")]
    [SwaggerOperation("Get suscription by Id", OperationId = "GetSuscriptionById")]
    [SwaggerResponse(200, "Suscription found successfully")]
    [SwaggerResponse(404, "Suscription not found")]
    public async Task<IActionResult> GetSuscriptionById(int id)
    {
        var suscription = await suscriptionQueryService.Handle(new GetSuscriptionByIdQuery(id));
        if (suscription == null)
        {
            return NotFound();
        }
        var resource = SuscriptionResourceFromEntityAssembler.ToResourceFromEntity(suscription);
        return Ok(resource);
    }
    
    [HttpPost]
    [SwaggerOperation("Create a new suscription", OperationId = "CreateSuscription")]
    [SwaggerResponse(201, "Suscription created successfully")]
    public async Task<IActionResult> CreateSuscription([FromBody] CreateSuscriptionCommand command)
    {
        var suscription = await suscriptionCommandService.Handle(command);
        var resource = SuscriptionResourceFromEntityAssembler.ToResourceFromEntity(suscription!); 
        return CreatedAtAction(nameof(GetSuscriptionById), new { id = suscription!.Id }, resource);
    }
    
    [HttpGet]
    [SwaggerOperation("Get all suscription", OperationId = "GetAllSuscription")]
    [SwaggerResponse(200, "Suscription found", typeof(IEnumerable<SuscriptionResource>))]
    public async Task<IActionResult> GetAllSuscriptions()
    {
        var cars = await suscriptionQueryService.Handle(new GetAllSuscriptionsQuery());
        var resources = cars.Select(SuscriptionResourceFromEntityAssembler.ToResourceFromEntity);
        return Ok(resources);
    }
    
    [HttpPut("{id:int}")]
    [SwaggerOperation("Update a suscription", OperationId = "UpdateSuscription")]
    [SwaggerResponse(204, "Suscription updated")]
    [SwaggerResponse(404, "Suscription not found")]
    public async Task<IActionResult> UpdateSuscription(int id, [FromBody] UpdateSuscriptionCommand command)
    {
        if (id != command.Id) return BadRequest();
        var updated = await suscriptionCommandService.Handle(command);
        if (updated is null) return NotFound();
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    [SwaggerOperation("Delete a suscription", OperationId = "DeleteSuscription")]
    [SwaggerResponse(204, "Suscription deleted")]
    [SwaggerResponse(404, "Suscription not found")]
    public async Task<IActionResult> DeleteSuscription(int id)
    {
        var deleted = await suscriptionCommandService.Handle(new DeleteSuscriptionCommand(id));
        if (!deleted) return NotFound();
        return NoContent();
    }
}