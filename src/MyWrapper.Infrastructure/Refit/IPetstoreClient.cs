using Refit;
using MyWrapper.Infrastructure.ExternalDtos;

namespace MyWrapper.Infrastructure.Refit;
public interface IPetstoreClient
{
    [Post("/pet")]
    Task AddPetAsync([Body] Pet pet);

    [Put("/pet")]
    Task UpdatePetAsync([Body] Pet pet);

    [Get("/pet/{petId}")]
    Task<Pet> GetPetByIdAsync(long petId, [Header("x-correlation-id")] string correlationId = null);

    [Delete("/pet/{petId}")]
    Task DeletePetAsync(long petId, [Header("x-correlation-id")] string correlationId = null);

    [Get("/pet/findByStatus")]
    Task<List<Pet>> FindPetsByStatusAsync([Query(CollectionFormat.Multi)] IEnumerable<string> status, [Header("x-correlation-id")] string correlationId = null);
}
