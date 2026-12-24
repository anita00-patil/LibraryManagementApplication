using LibraryManagementApplication.DTOs.Libraries;

namespace LibraryManagementApplication.Services.Interfaces
{
    public interface ILibraryService
    {
        Task<IEnumerable<LibraryResponseDto>> GetAllAsync();

        Task<LibraryResponseDto?> GetByIdAsync(int id);

        Task<LibraryResponseDto> CreateAsync(CreateLibraryDto dto);

        Task<LibraryResponseDto?> UpdateAsync(int id, UpdateLibraryDto dto);

        Task<bool> DeleteAsync(int id);
    }
}
