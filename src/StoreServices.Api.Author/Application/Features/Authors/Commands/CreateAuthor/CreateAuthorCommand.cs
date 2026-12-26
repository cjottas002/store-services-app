using MediatR;

namespace StoreServices.Api.Author.Application.Features.Authors.Commands.CreateAuthor;

public record CreateAuthorCommand(string? Name, string? LastName, DateTime? BirthDate) : IRequest<string>;
