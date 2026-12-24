using LibraryManagementApplication.DTOs.Libraries;
using LibraryManagementApplication.Models;
using LibraryManagementApplication.Repositories.Interfaces;
using LibraryManagementApplication.Services.Interfaces;

namespace LibraryManagementApplication.Services.Implementations
{
    public class LibraryService : ILibraryService
    {
        private readonly ILibraryManagementRepository<Library> _libraryRepository;

        public LibraryService(
            ILibraryManagementRepository<Library> libraryRepository)
        {
            _libraryRepository = libraryRepository;
        }

        public async Task<IEnumerable<LibraryResponseDto>> GetAllAsync()
        {
            var libraries = await _libraryRepository
                .GetAllWithIncludesAsync(l => l.Books, l => l.Members);

            return libraries.Select(MapToResponseDto);
        }

        public async Task<LibraryResponseDto?> GetByIdAsync(int id)
        {
            var library = await _libraryRepository
                .GetByIdWithIncludesAsync(id, l => l.Books, l => l.Members);

            return library == null ? null : MapToResponseDto(library);
        }

        public async Task<LibraryResponseDto> CreateAsync(CreateLibraryDto dto)
        {
            var library = new Library
            {
                Name = dto.Name.Trim(),
                Address = dto.Address.Trim()
            };

            await _libraryRepository.AddAsync(library);
            await _libraryRepository.SaveChangesAsync();

            return MapToResponseDto(library);
        }

        public async Task<LibraryResponseDto?> UpdateAsync(
            int id, UpdateLibraryDto dto)
        {
            var library = await _libraryRepository.GetByIdAsync(id);

            if (library == null)
                return null;

            library.Name = dto.Name.Trim();
            library.Address = dto.Address.Trim();

            _libraryRepository.Update(library);
            await _libraryRepository.SaveChangesAsync();

            return await GetByIdAsync(id);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var library = await _libraryRepository
                .GetByIdWithIncludesAsync(id, l => l.Books, l => l.Members);

            if (library == null)
                return false;

            if (library.Books.Any() || library.Members.Any())
                throw new InvalidOperationException(
                    "Cannot delete a library that has books or registered members.");

            _libraryRepository.Delete(library);
            await _libraryRepository.SaveChangesAsync();

            return true;
        }

        private static LibraryResponseDto MapToResponseDto(Library library)
        {
            return new LibraryResponseDto
            {
                Id = library.Id,
                Name = library.Name,
                Address = library.Address,
                TotalBooks = library.Books.Count,
                TotalMembers = library.Members.Count
            };
        }
    }
}
