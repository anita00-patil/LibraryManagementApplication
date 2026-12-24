using LibraryManagementApplication.DTOs.Members;
using LibraryManagementApplication.Models;
using LibraryManagementApplication.Repositories.Interfaces;
using LibraryManagementApplication.Services.Interfaces;

namespace LibraryManagementApplication.Services.Implementations
{
    public class MemberService : IMemberService
    {
        private readonly ILibraryManagementRepository<Member> _memberRepository;
        private readonly ILibraryManagementRepository<Library> _libraryRepository;

        public MemberService(
            ILibraryManagementRepository<Member> memberRepository,
            ILibraryManagementRepository<Library> libraryRepository)
        {
            _memberRepository = memberRepository;
            _libraryRepository = libraryRepository;
        }

        public async Task<IEnumerable<MemberResponseDto>> GetAllAsync()
        {
            var members = await _memberRepository
                .GetAllWithIncludesAsync(m => m.Library);

            return members.Select(MapToResponseDto);
        }

        public async Task<MemberResponseDto?> GetByIdAsync(int id)
        {
            var member = await _memberRepository
                .GetByIdWithIncludesAsync(id, m => m.Library);

            return member == null ? null : MapToResponseDto(member);
        }

        public async Task<MemberResponseDto> CreateAsync(CreateMemberDto dto)
        {
            var libraryExists = await _libraryRepository.ExistsAsync(dto.LibraryId);

            if (!libraryExists)
                throw new KeyNotFoundException(
                    $"Library with ID {dto.LibraryId} was not found.");

            var email = dto.Email.Trim().ToLowerInvariant();

            var member = new Member
            {
                FullName = dto.FullName.Trim(),
                Email = email,
                PhoneNumber = dto.PhoneNumber.Trim(),
                LibraryId = dto.LibraryId,
                RegistrationDate = DateTime.UtcNow
            };

            await _memberRepository.AddAsync(member);
            await _memberRepository.SaveChangesAsync();

            return await GetByIdAsync(member.Id)
                ?? throw new InvalidOperationException(
                    "Unable to retrieve the created member.");
        }

        public async Task<MemberResponseDto?> UpdateAsync(
            int id, UpdateMemberDto dto)
        {
            var member = await _memberRepository.GetByIdAsync(id);

            if (member == null)
                return null;

            var libraryExists = await _libraryRepository.ExistsAsync(dto.LibraryId);

            if (!libraryExists)
                throw new KeyNotFoundException(
                    $"Library with ID {dto.LibraryId} was not found.");

            var email = dto.Email.Trim().ToLowerInvariant();

            member.FullName = dto.FullName.Trim();
            member.Email = email;
            member.PhoneNumber = dto.PhoneNumber.Trim();
            member.LibraryId = dto.LibraryId;

            _memberRepository.Update(member);
            await _memberRepository.SaveChangesAsync();

            return await GetByIdAsync(id);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var member = await _memberRepository.GetByIdAsync(id);

            if (member == null)
                return false;

            _memberRepository.Delete(member);
            await _memberRepository.SaveChangesAsync();

            return true;
        }

        private static MemberResponseDto MapToResponseDto(Member member)
        {
            return new MemberResponseDto
            {
                Id = member.Id,
                FullName = member.FullName,
                Email = member.Email,
                PhoneNumber = member.PhoneNumber,
                RegistrationDate = member.RegistrationDate,
                LibraryId = member.LibraryId,
                LibraryName = member.Library?.Name
            };
        }
    }
}
