using HackerRank1.Domain.Entities;

namespace HackerRank1.Domain.Interfaces;

public interface ILibraryRepository
{
    Task<IEnumerable<Library>> GetAllAsync();
    Task<Library?> GetByIdAsync(int id);
    Task<Library> AddAsync(Library library);
    Task UpdateAsync(Library library);
    Task DeleteAsync(Library library);
}
