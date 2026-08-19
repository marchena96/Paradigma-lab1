using HackerRank1.Application.DTOs;
using HackerRank1.Application.Interfaces;
using HackerRank1.Domain.Entities;
using HackerRank1.Domain.Interfaces;

namespace HackerRank1.Application.Services;

public class BooksService : IBooksService
{
    private readonly IBookRepository _repository;

    public BooksService(IBookRepository repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<BookResponse>> GetAsync(int libraryId)
    {
        var books = await _repository.GetByLibraryAsync(libraryId);
        return books.Select(MapToResponse);
    }

    public async Task<BookResponse?> AddAsync(int libraryId, BookForm form)
    {
        var book = new Book
        {
            Name = form.Name,
            Category = form.Category ?? string.Empty,
            LibraryId = libraryId
        };

        await _repository.AddAsync(book);
        return MapToResponse(book);
    }

    private static BookResponse MapToResponse(Book book) => new()
    {
        Id = book.Id,
        Name = book.Name,
        Category = book.Category,
        LibraryId = book.LibraryId
    };
}
