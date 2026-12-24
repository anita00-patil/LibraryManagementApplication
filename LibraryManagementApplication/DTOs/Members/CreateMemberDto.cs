using System.ComponentModel.DataAnnotations;

namespace LibraryManagementApplication.DTOs.Members
{
    public class CreateMemberDto
    {
        [Required]
        [MaxLength(150)]
        public string FullName { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        [MaxLength(150)]
        public string Email { get; set; } = string.Empty;

        [Required]
        [MaxLength(20)]
        public string PhoneNumber { get; set; } = string.Empty;

        [Range(1, int.MaxValue)]
        public int LibraryId { get; set; }

    }
}
