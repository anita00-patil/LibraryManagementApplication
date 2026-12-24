using LibraryManagementApplication.DTOs.Libraries;
using LibraryManagementApplication.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagementApplication.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LibrariesController : ControllerBase
    {
        private readonly ILibraryService _libraryService;

        public LibrariesController(ILibraryService libraryService)
        {
            _libraryService = libraryService;
        }

        // GET: api/libraries
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var libraries = await _libraryService.GetAllAsync();
            return Ok(libraries);
        }

        // GET: api/libraries/5
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var library = await _libraryService.GetByIdAsync(id);

            if (library == null)
                return NotFound(new { message = "Library not found." });

            return Ok(library);
        }

        // POST: api/libraries
        [HttpPost]
        public async Task<IActionResult> Create(CreateLibraryDto dto)
        {
            var library = await _libraryService.CreateAsync(dto);

            return CreatedAtAction(
                nameof(GetById),
                new { id = library.Id },
                library);
        }

        // PUT: api/libraries/5
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, UpdateLibraryDto dto)
        {
            var library = await _libraryService.UpdateAsync(id, dto);

            if (library == null)
                return NotFound(new { message = "Library not found." });

            return Ok(library);
        }

        // DELETE: api/libraries/5
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _libraryService.DeleteAsync(id);

            if (!deleted)
                return NotFound(new { message = "Library not found." });

            return NoContent();
        }
    }
}
