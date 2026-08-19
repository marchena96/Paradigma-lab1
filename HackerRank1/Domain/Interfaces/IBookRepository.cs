using HackerRank1.Domain.Entities;

namespace HackerRank1.Domain.Interfaces;

public interface IBookRepository
{
    Task<IEnumerable<Book>> GetByLibraryAsync(int libraryId);

    Task<Book?> GetByIdAsync(int id);

    Task<Book> AddAsync(Book book);

    Task<Book> UpdateAsync(Book book);

    Task<bool> DeleteAsync(Book book);
}