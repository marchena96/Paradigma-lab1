using System.Threading.Tasks;
using HackerRank1.Application.DTOs;
using HackerRank1.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace HackerRank1.Presentation.Controllers;

[ApiController]
[Route("api/libraries/{libraryId}/[controller]")]
public class BooksController : ControllerBase
{
    private readonly ILibrariesService _librariesService;
    private readonly IBooksService _booksService;

    public BooksController(IBooksService booksService, ILibrariesService librariesService)
    {
        _librariesService = librariesService;
        _booksService = booksService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(int libraryId)
    {
        var library = await _librariesService.GetAsync(libraryId);
        if (library == null)
            return NotFound();

        var books = await _booksService.GetAsync(libraryId);
        return Ok(books);
    }

    [HttpPost]
    public async Task<IActionResult> Add(int libraryId, BookForm bookForm)
    {
        var library = await _librariesService.GetAsync(libraryId);
        if (library == null)
            return NotFound();

        var createdBook = await _booksService.AddAsync(libraryId, bookForm);
        if (createdBook == null)
            return NotFound();

        return CreatedAtAction(nameof(GetAll), new { libraryId = createdBook.LibraryId }, createdBook);
    }
}