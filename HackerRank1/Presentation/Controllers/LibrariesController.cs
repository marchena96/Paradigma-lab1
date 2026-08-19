using System.Threading.Tasks;
using HackerRank1.Application.DTOs;
using HackerRank1.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace HackerRank1.Presentation.Controllers;

[ApiController]
[Route("api/[controller]")]
public class LibrariesController : ControllerBase
{
    private readonly ILibrariesService _librariesService;

    public LibrariesController(ILibrariesService librariesService)
    {
        _librariesService = librariesService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var libraries = await _librariesService.GetAsync();
        return Ok(libraries);
    }

    [HttpGet("{libraryId}")]
    public async Task<IActionResult> Get(int libraryId)
    {
        var library = await _librariesService.GetAsync(libraryId);
        if (library == null)
            return NotFound();
        return Ok(library);
    }

    [HttpPost]
    public async Task<IActionResult> Add(LibraryForm form)
    {
        var library = await _librariesService.AddAsync(form);
        return Ok(library);
    }

    [HttpPut("{libraryId}")]
    public async Task<IActionResult> Update(int libraryId, LibraryForm form)
    {
        var updated = await _librariesService.UpdateAsync(libraryId, form);
        if (updated == null)
            return NotFound();
        return NoContent();
    }

    [HttpDelete("{libraryId}")]
    public async Task<IActionResult> Delete(int libraryId)
    {
        var deleted = await _librariesService.DeleteAsync(libraryId);
        if (!deleted)
            return NotFound();
        return NoContent();
    }
}