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

        var created = await _repository.AddAsync(library);
        return MapToResponse(created);
    }

    public async Task<LibraryResponse?> UpdateAsync(int id, LibraryForm form)
    {
        var existing = await _repository.GetByIdAsync(id);
        if (existing is null)
            return null;

        existing.Name = form.Name;
        existing.Location = form.Location;

        var updated = await _repository.UpdateAsync(existing);
        return MapToResponse(updated);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var existing = await _repository.GetByIdAsync(id);
        if (existing is null)
            return false;

        return await _repository.DeleteAsync(existing);
    }

    private static LibraryResponse MapToResponse(Library library) => new()
    {
        Id = library.Id,
        Name = library.Name,
        Location = library.Location
    };
}