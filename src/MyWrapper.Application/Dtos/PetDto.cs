namespace MyWrapper.Application.Dtos;
public record PetDto(long Id, string Name, IEnumerable<string> PhotoUrls, string? Status);
