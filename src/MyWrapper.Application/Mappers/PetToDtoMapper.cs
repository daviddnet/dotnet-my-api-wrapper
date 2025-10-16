using MyWrapper.Shared;
using MyWrapper.Application.Dtos;
using MyWrapper.Infrastructure.ExternalDtos;

namespace MyWrapper.Application.Mappers;
public class PetToDtoMapper : IMapper<Pet, PetDto>
{
    public PetDto Map(Pet from)
    {
        if (from == null) return null!;
        return new PetDto(from.Id ?? 0, from.Name ?? string.Empty, from.PhotoUrls ?? Enumerable.Empty<string>(), from.Status);
    }

    public Pet? MapBack(PetDto to)
    {
        if (to == null) return null;
        return new Pet
        {
            Id = to.Id,
            Name = to.Name,
            PhotoUrls = to.PhotoUrls?.ToList() ?? new List<string>(),
            Status = to.Status
        };
    }
}
