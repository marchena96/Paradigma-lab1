using HackerRank1.Application.DTOs;
using HackerRank1.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace HackerRank1.Controllers;

[ApiController]
[Route("api/libraries/{libraryId}/[controller]")]
public class BooksController : ControllerBase
{
    private readonly IBooksService _booksService;
    private readonly ILibrariesService _librariesService;

    public BooksController(IBooksService booksService, ILibrariesService librariesService)
    {
        _booksService = booksService;
        _librariesService = librariesService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(int libraryId)
    {
        var library = await _librariesService.GetAsync(libraryId);
        if (library is null)
            return NotFound();

        var books = await _booksService.GetAsync(libraryId);
        return Ok(books);
    }

    [HttpPost]
    public async Task<IActionResult> Add(int libraryId, BookForm bookForm)
    {
        var library = await _librariesService.GetAsync(libraryId);
        if (library is null)
            return NotFound();

        var createdBook = await _booksService.AddAsync(libraryId, bookForm);
        return CreatedAtAction(nameof(GetAll), new { libraryId = createdBook!.LibraryId }, createdBook);
    }
}
