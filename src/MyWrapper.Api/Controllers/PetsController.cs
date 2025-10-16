using Microsoft.AspNetCore.Mvc;
using MyWrapper.Application.Services;
using MyWrapper.Application.Dtos;
using MyWrapper.Shared;
using MyWrapper.Application.Mappers;

namespace MyWrapper.Api.Controllers;
[ApiController]
[Route("api/[controller]")]
public class PetsController : ControllerBase
{
    private readonly IPetService _petService;
    private readonly IMapper<MyWrapper.Infrastructure.ExternalDtos.Pet, PetDto> _mapper;
    private readonly MyWrapper.Infrastructure.AppInsights.IAuditService _audit;

    public PetsController(IPetService petService, IMapper<MyWrapper.Infrastructure.ExternalDtos.Pet, PetDto> mapper, MyWrapper.Infrastructure.AppInsights.IAuditService audit)
    {
        _petService = petService;
        _mapper = mapper;
        _audit = audit;
    }

    [HttpGet("{id:long}")]
    public async Task<IActionResult> Get(long id)
    {
        var correlationId = HttpContext.Items["CorrelationId"]?.ToString();
        var pet = await _petService.GetPetByIdAsync(id, correlationId);
        if (pet == null)
            return NotFound(new ApiProblemDetails { Title = "Not found", Status = 404, Code = ErrorCodes.NotFound, CorrelationId = correlationId });

        var dto = _mapper.Map(pet);
        await _audit.LogActivityAsync("GetPetById", User?.Identity?.IsAuthenticated == true ? "User" : "App", User?.Identity?.Name, new { id }, correlationId);
        return Ok(dto);
    }
}
