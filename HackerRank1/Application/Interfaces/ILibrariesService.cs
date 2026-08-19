using HackerRank1.Application.DTOs;

namespace HackerRank1.Application.Interfaces;

public interface ILibrariesService
{
    Task<IEnumerable<LibraryResponse>> GetAsync();

    Task<LibraryResponse?> GetAsync(int id);

    Task<LibraryResponse> AddAsync(LibraryForm form);

    Task<LibraryResponse?> UpdateAsync(int id, LibraryForm form);

    Task<bool> DeleteAsync(int id);
}