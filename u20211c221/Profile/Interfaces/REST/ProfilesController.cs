using System.Net.Mime;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using u20211c221.Profile.Domain.Model.Commands;
using u20211c221.Profile.Domain.Model.Queries;
using u20211c221.Profile.Domain.Services;
using u20211c221.Profile.Interfaces.REST.Resources;
using u20211c221.Profile.Interfaces.REST.Transform;

namespace u20211c221.Profile.Interfaces.REST;

[ApiController]
[Route("api/v1/[controller]")]
[Produces(MediaTypeNames.Application.Json)]
[SwaggerTag("Profiles endpoints")]
public class ProfilesController (
    IProfileCommandService profileCommandService,
    IProfileQueryService profileQueryService) : ControllerBase
{
    [HttpGet("{id:int}")]
    [SwaggerOperation("Get profile by Id", OperationId = "GetProfileById")]
    [SwaggerResponse(200, "Profile found successfully")]
    [SwaggerResponse(404, "Profile not found")]
    public async Task<IActionResult> GetProfileById(int id)
    {
        var profile = await profileQueryService.Handle(new GetProfileByIdQuery(id));
        if (profile == null)
        {
            return NotFound();
        }
        var resource = ProfileResourceFromEntityAssembler.ToResourceFromEntity(profile);
        return Ok(resource);
    }
    
    [HttpPost]
    [SwaggerOperation("Create a new profile", OperationId = "CreateProfile")]
    [SwaggerResponse(201, "Profile created successfully")]
    public async Task<IActionResult> CreateProfile([FromBody] CreateProfileCommand command)
    {
        var profile = await profileCommandService.Handle(command);
        var resource = ProfileResourceFromEntityAssembler.ToResourceFromEntity(profile!); 
        return CreatedAtAction(nameof(GetProfileById), new { id = profile!.Id }, resource);
    }
    
    [HttpGet]
    [SwaggerOperation("Get all profile", OperationId = "GetAllProfile")]
    [SwaggerResponse(200, "Profile found", typeof(IEnumerable<ProfileResource>))]
    public async Task<IActionResult> GetAllProfiles()
    {
        var cars = await profileQueryService.Handle(new GetAllProfilesQuery());
        var resources = cars.Select(ProfileResourceFromEntityAssembler.ToResourceFromEntity);
        return Ok(resources);
    }
    
    [HttpPut("{id:int}")]
    [SwaggerOperation("Update a profile", OperationId = "UpdateProfile")]
    [SwaggerResponse(204, "Profile updated")]
    [SwaggerResponse(404, "Profile not found")]
    public async Task<IActionResult> UpdateProfile(int id, [FromBody] UpdateProfileCommand command)
    {
        if (id != command.Id) return BadRequest();
        var updated = await profileCommandService.Handle(command);
        if (updated is null) return NotFound();
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    [SwaggerOperation("Delete a profile", OperationId = "DeleteProfile")]
    [SwaggerResponse(204, "Profile deleted")]
    [SwaggerResponse(404, "Profile not found")]
    public async Task<IActionResult> DeleteProfile(int id)
    {
        var deleted = await profileCommandService.Handle(new DeleteProfileCommand(id));
        if (!deleted) return NotFound();
        return NoContent();
    }
}