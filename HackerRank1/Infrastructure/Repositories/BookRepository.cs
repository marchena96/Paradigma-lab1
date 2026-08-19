using HackerRank1.Domain.Entities;
using HackerRank1.Domain.Interfaces;
using HackerRank1.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace HackerRank1.Infrastructure.Repositories;

public class BookRepository : IBookRepository
{
    private readonly LibraryContext _context;

    public BookRepository(LibraryContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Book>> GetByLibraryAsync(int libraryId)
        => await _context.Books.Where(b => b.LibraryId == libraryId).ToListAsync();

    public async Task<Book?> GetByIdAsync(int id)
        => await _context.Books.FirstOrDefaultAsync(x => x.Id == id);

    public async Task<Book> AddAsync(Book book)
    {
        await _context.Books.AddAsync(book);
        await _context.SaveChangesAsync();
        return book;
    }

    public async Task<Book> UpdateAsync(Book book)
    {
        _context.Books.Update(book);
        await _context.SaveChangesAsync();
        return book;
    }

    public async Task<bool> DeleteAsync(Book book)
    {
        _context.Books.Remove(book);
        await _context.SaveChangesAsync();
        return true;
    }
}