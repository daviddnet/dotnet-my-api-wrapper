using MyWrapper.Infrastructure.Refit;
using MyWrapper.Infrastructure.ExternalDtos;

namespace MyWrapper.Application.Services;
public class PetService : IPetService
{
    private readonly IPetstoreClient _client;
    public PetService(IPetstoreClient client)
    {
        _client = client;
    }

    public Task<Pet?> GetPetByIdAsync(long id, string? correlationId = null)
    {
        return _client.GetPetByIdAsync(id, correlationId);
    }

    public Task<IEnumerable<Pet>> FindByStatusAsync(IEnumerable<string> status, string? correlationId = null)
    {
        return _client.FindPetsByStatusAsync(status, correlationId).ContinueWith(t => (IEnumerable<Pet>)t.Result);
    }
}
