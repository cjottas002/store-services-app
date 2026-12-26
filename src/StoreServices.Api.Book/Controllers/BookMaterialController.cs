using MediatR;
using Microsoft.AspNetCore.Mvc;
using StoreServices.Api.Book.Application.Features.Books.Commands.CreateBook;
using StoreServices.Api.Book.Application.Features.Books.Dtos;
using StoreServices.Api.Book.Application.Features.Books.Queries.GetBook;
using StoreServices.Api.Book.Application.Features.Books.Queries.GetBooks;
using StoreServices.Shared.Dtos;

namespace StoreServices.Api.Book.Controllers;

[Route("api/[controller]")]
[ApiController]
public class BookMaterialController(IMediator mediator) : ControllerBase
{
    [HttpPost]
    public async Task<ActionResult<CreatedDto<Guid>>> Create(
        CreateBookCommand command, CancellationToken cancellationToken)
    {
        var bookId = await mediator.Send(command, cancellationToken);

        // Sin cabecera Location: apuntaría a la dirección interna al llegar a través del gateway.
        return Created((string?)null, new CreatedDto<Guid>(bookId));
    }

    [HttpGet]
    public async Task<ActionResult<List<BookMaterialDto>>> GetBooks(CancellationToken cancellationToken)
    {
        return await mediator.Send(new GetBooksQuery(), cancellationToken);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<BookMaterialDto>> GetBook(Guid id, CancellationToken cancellationToken)
    {
        var book = await mediator.Send(new GetBookQuery(id), cancellationToken);
        if (book is null) return NotFound();

        return book;
    }
}
