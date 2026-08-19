using HackerRank1.Application.DTOs;

namespace HackerRank1.Application.Interfaces;

public interface IBooksService
{
    Task<IEnumerable<BookResponse>> GetAsync(int libraryId);

    Task<BookResponse?> AddAsync(int libraryId, BookForm form);
}