using BookStore.API.Contracts;
using BookStore.Core.Models;
using Microsoft.AspNetCore.Mvc;

namespace BookStore.API.Controllers;

[ApiController]
[Route("[controller]")]
public class BooksController
{
    private readonly IBooksService _booksService;

    public BooksController(IBooksService booksService)
    {
        this._booksService = booksService;
    }

    [HttpGet]
    public async Task<ActionResult<List<BooksResponse>>> GetBooks()
    {
        var books = await _booksService.GetAllBooks();

        var response = books.Select(b => new BooksResponse(b.Id, b.Title, b.Description, b.Price));

        return new OkObjectResult(response);
    }

    [HttpPost]
    public async Task<ActionResult<Guid>> CreateBook([FromBody] BookRequest request)
    {
        var (book, error) = Book.Create(
            Guid.NewGuid(),
            request.Title,
            request.Description,
            request.Price
        );

        if (!string.IsNullOrEmpty(error))
        {
            return new BadRequestObjectResult(error);
        }

        var bookId = await _booksService.CreateBook(book);

        return new OkObjectResult(bookId);
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<Guid>> UpdateBook(Guid id, [FromBody] BookRequest request)
    {
        var bookId = await _booksService.UpdateBook(id, request.Title, request.Description, request.Price);

        return new OkObjectResult(bookId);
    }

    [HttpDelete("{id:guid}")]
    public async Task<ActionResult<Guid>> DeleteBook(Guid id)
    {
        return new OkObjectResult(await _booksService.DeleteBook(id));
    }
}