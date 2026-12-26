namespace StoreServices.Api.Author.Application.Features.Authors.Dtos;

public record AuthorDto(string? Name, string? LastName, DateTime? BirthDate, string? AuthorBookGuid);
