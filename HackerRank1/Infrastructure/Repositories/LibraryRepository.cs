using HackerRank1.Domain.Entities;
using HackerRank1.Domain.Interfaces;
using HackerRank1.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace HackerRank1.Infrastructure.Repositories;

public class LibraryRepository : ILibraryRepository
{
    private readonly LibraryContext _context;

    public LibraryRepository(LibraryContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Library>> GetAllAsync()
        => await _context.Libraries.ToListAsync();

    public async Task<Library?> GetByIdAsync(int id)
        => await _context.Libraries.FirstOrDefaultAsync(x => x.Id == id);

    public async Task<Library> AddAsync(Library library)
    {
        await _context.Libraries.AddAsync(library);
        await _context.SaveChangesAsync();
        return library;
    }

    public async Task<Library> UpdateAsync(Library library)
    {
        _context.Libraries.Update(library);
        await _context.SaveChangesAsync();
        return library;
    }

    public async Task<bool> DeleteAsync(Library library)
    {
        _context.Libraries.Remove(library);
        await _context.SaveChangesAsync();
        return true;
    }
}