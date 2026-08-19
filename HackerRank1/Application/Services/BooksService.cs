using HackerRank1.Application.DTOs;
using HackerRank1.Application.Interfaces;
using HackerRank1.Domain.Entities;
using HackerRank1.Domain.Interfaces;

namespace HackerRank1.Application.Services;

public class BooksService : IBooksService
{
    private readonly IBookRepository _bookRepository;
    private readonly ILibraryRepository _libraryRepository;

    public BooksService(IBookRepository bookRepository, ILibraryRepository libraryRepository)
    {
        _bookRepository = bookRepository;
        _libraryRepository = libraryRepository;
    }

    public async Task<IEnumerable<BookResponse>> GetAsync(int libraryId)
    {
        var books = await _bookRepository.GetByLibraryAsync(libraryId);
        return books.Select(MapToResponse);
    }

    public async Task<BookResponse?> AddAsync(int libraryId, BookForm form)
    {
        var library = await _libraryRepository.GetByIdAsync(libraryId);
        if (library is null)
            return null;

        var book = new Book
        {
            Name = form.Name,
            Category = form.Category ?? string.Empty,
            LibraryId = libraryId
        };

        var created = await _bookRepository.AddAsync(book);
        return MapToResponse(created);
    }

    private static BookResponse MapToResponse(Book book) => new()
    {
        Id = book.Id,
        Name = book.Name,
        Category = book.Category,
        LibraryId = book.LibraryId
    };
}