namespace LibraryManagementApplication.DTOs.Members
{
    public class MemberResponseDto
    {
        public int Id { get; set; }

        public string FullName { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string PhoneNumber { get; set; } = string.Empty;

        public DateTime RegistrationDate { get; set; }

        public int LibraryId { get; set; }

        public string? LibraryName { get; set; }
    }
}
