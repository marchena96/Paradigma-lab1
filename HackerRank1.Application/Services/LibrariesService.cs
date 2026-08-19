using HackerRank1.Application.DTOs;
using HackerRank1.Application.Interfaces;
using HackerRank1.Domain.Entities;
using HackerRank1.Domain.Interfaces;

namespace HackerRank1.Application.Services;

public class LibrariesService : ILibrariesService
{
    private readonly ILibraryRepository _repository;

    public LibrariesService(ILibraryRepository repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<LibraryResponse>> GetAsync()
    {
        var libraries = await _repository.GetAllAsync();
        return libraries.Select(MapToResponse);
    }

    public async Task<LibraryResponse?> GetAsync(int id)
    {
        var library = await _repository.GetByIdAsync(id);
        return library is null ? null : MapToResponse(library);
    }

    public async Task<LibraryResponse> AddAsync(LibraryForm form)
    {
        var library = new Library
        {
            Name = form.Name,
            Location = form.Location
        };

        await _repository.AddAsync(library);
        return MapToResponse(library);
    }

    public async Task<LibraryResponse?> UpdateAsync(int id, LibraryForm form)
    {
        var library = await _repository.GetByIdAsync(id);
        if (library is null)
            return null;

        library.Name = form.Name;
        library.Location = form.Location;

        await _repository.UpdateAsync(library);
        return MapToResponse(library);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var library = await _repository.GetByIdAsync(id);
        if (library is null)
            return false;

        await _repository.DeleteAsync(library);
        return true;
    }

    private static LibraryResponse MapToResponse(Library library) => new()
    {
        Id = library.Id,
        Name = library.Name,
        Location = library.Location
    };
}
