using MyWrapper.Infrastructure.ExternalDtos;

namespace MyWrapper.Application.Services;
public interface IPetService
{
    Task<Pet?> GetPetByIdAsync(long id, string? correlationId = null);
    Task<IEnumerable<Pet>> FindByStatusAsync(IEnumerable<string> status, string? correlationId = null);
}
