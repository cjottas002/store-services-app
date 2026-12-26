using MediatR;
using Microsoft.AspNetCore.Mvc;
using StoreServices.Api.Author.Application.Features.Authors.Commands.CreateAuthor;
using StoreServices.Api.Author.Application.Features.Authors.Dtos;
using StoreServices.Api.Author.Application.Features.Authors.Queries.GetAuthor;
using StoreServices.Api.Author.Application.Features.Authors.Queries.GetAuthors;
using StoreServices.Shared.Dtos;

namespace StoreServices.Api.Author.Controllers;

[Route("api/[controller]")]
[ApiController]
public class AuthorController(IMediator mediator) : ControllerBase
{
    [HttpPost]
    public async Task<ActionResult<CreatedDto<string>>> Create(
        CreateAuthorCommand command, CancellationToken cancellationToken)
    {
        var authorGuid = await mediator.Send(command, cancellationToken);

        // Sin cabecera Location: apuntaría a la dirección interna al llegar a través del gateway.
        return Created((string?)null, new CreatedDto<string>(authorGuid));
    }

    [HttpGet]
    public async Task<ActionResult<List<AuthorDto>>> GetAuthors(CancellationToken cancellationToken)
    {
        return await mediator.Send(new GetAuthorsQuery(), cancellationToken);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<AuthorDto>> GetAuthor(string id, CancellationToken cancellationToken)
    {
        var author = await mediator.Send(new GetAuthorQuery(id), cancellationToken);
        if (author is null) return NotFound();

        return author;
    }
}
