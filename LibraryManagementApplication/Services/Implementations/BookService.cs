using LibraryManagementApplication.DTOs.Book;
using LibraryManagementApplication.Models;
using LibraryManagementApplication.Repositories.Interfaces;
using LibraryManagementApplication.Services.Interfaces;

namespace LibraryManagementApplication.Services.Implementations
{
    public class BookService : IBookService
    {
        private readonly ILibraryManagementRepository<Book> _bookRepository;
        private readonly ILibraryManagementRepository<Library> _libraryRepository;

        public BookService(ILibraryManagementRepository<Book> bookRepository, ILibraryManagementRepository<Library> libraryRepository)
        {
            _bookRepository = bookRepository;
            _libraryRepository = libraryRepository;
        }

        public async Task<IEnumerable<BookResponseDto>> GetAllAsync()
        {
            var books = await _bookRepository
                .GetAllWithIncludesAsync(b => b.Library);

            return books.Select(MapToResponseDto);
        }

        public async Task<BookResponseDto?> GetByIdAsync(int id)
        {
            var book = await _bookRepository
                .GetByIdWithIncludesAsync(id, b => b.Library);

            return book == null ? null : MapToResponseDto(book);
        }

        public async Task<BookResponseDto> CreateAsync(CreateBookDto dto)
        {
            // Validate library existence
            var libraryExists = await _libraryRepository
                .ExistsAsync(dto.LibraryId);

            if (!libraryExists)
            {
                throw new KeyNotFoundException(
                    $"Library with ID {dto.LibraryId} was not found.");
            }

            var book = new Book
            {
                Title = dto.Title.Trim(),
                Author = dto.Author.Trim(),
                ISBN = dto.ISBN.Trim(),
                PublishedYear = dto.PublishedYear,
                LibraryId = dto.LibraryId,
                IsAvailable = true
            };

            await _bookRepository.AddAsync(book);
            await _bookRepository.SaveChangesAsync();

            return await GetByIdAsync(book.Id)
                ?? throw new InvalidOperationException(
                    "Unable to retrieve the created book.");
        }

        public async Task<BookResponseDto?> UpdateAsync(
            int id, UpdateBookDto dto)
        {
            var book = await _bookRepository.GetByIdAsync(id);

            if (book == null)
                return null;

            var libraryExists = await _libraryRepository
                .ExistsAsync(dto.LibraryId);

            if (!libraryExists)
            {
                throw new KeyNotFoundException(
                    $"Library with ID {dto.LibraryId} was not found.");
            }

            book.Title = dto.Title.Trim();
            book.Author = dto.Author.Trim();
            book.ISBN = dto.ISBN.Trim();
            book.PublishedYear = dto.PublishedYear;
            book.IsAvailable = dto.IsAvailable;
            book.LibraryId = dto.LibraryId;

            _bookRepository.Update(book);
            await _bookRepository.SaveChangesAsync();

            return await GetByIdAsync(id);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var book = await _bookRepository.GetByIdAsync(id);

            if (book == null)
                return false;

            _bookRepository.Delete(book);
            await _bookRepository.SaveChangesAsync();

            return true;
        }

        private static BookResponseDto MapToResponseDto(Book book)
        {
            return new BookResponseDto
            {
                Id = book.Id,
                Title = book.Title,
                Author = book.Author,
                ISBN = book.ISBN,
                PublishedYear = book.PublishedYear,
                IsAvailable = book.IsAvailable,
                LibraryId = book.LibraryId,
                LibraryName = book.Library?.Name
            };
        }
    }
}
