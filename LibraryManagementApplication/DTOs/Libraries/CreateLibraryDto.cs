using System.ComponentModel.DataAnnotations;

namespace LibraryManagementApplication.DTOs.Libraries
{
    public class CreateLibraryDto
    {
        [Required]
        [MaxLength(150)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [MaxLength(300)]
        public string Address { get; set; } = string.Empty;
    }
}
