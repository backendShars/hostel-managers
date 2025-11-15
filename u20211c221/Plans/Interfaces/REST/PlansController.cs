using System.Net.Mime;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using u20211c221.Plans.Domain.Model.Commands;
using u20211c221.Plans.Domain.Model.Queries;
using u20211c221.Plans.Domain.Services;
using u20211c221.Plans.Interfaces.REST.Transform;

namespace u20211c221.Plans.Interfaces.REST;

[ApiController]
[Route("api/v1/[controller]")]
[Produces(MediaTypeNames.Application.Json)]
[SwaggerTag("Plans endpoints")]
public class PlansController (
    IPlanCommandService planCommandService,
    IPlanQueryService planQueryService) : ControllerBase
{
    
    [HttpGet("{id:int}")]
    [SwaggerOperation("Get suscription by Id", OperationId = "GetSuscriptionById")]
    [SwaggerResponse(200, "Suscription found successfully")]
    [SwaggerResponse(404, "Suscription not found")]
    public async Task<IActionResult> GetPlanById(int id)
    {
        var plan = await planQueryService.Handle(new GetPlanByIdQuery(id));
        if (plan == null)
        {
            return NotFound();
        }
        var resource = PlanResourceFromEntityAssembler.ToResourceFromEnntity(plan);
        return Ok(resource);
    }
    
    [HttpPost]
    [SwaggerOperation("Create a new suscription", OperationId = "CreateSuscription")]
    [SwaggerResponse(201, "Suscription created successfully")]
    public async Task<IActionResult> CreateSuscription([FromBody] CreatePlanCommand command)
    {
        var plan = await planCommandService.Handle(command);
        var resource = PlanResourceFromEntityAssembler.ToResourceFromEnntity(plan!);  
        return CreatedAtAction(nameof(GetPlanById), new { id = plan!.Id }, resource);
    }
}