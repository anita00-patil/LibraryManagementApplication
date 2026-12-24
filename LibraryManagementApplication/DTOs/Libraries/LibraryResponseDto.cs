namespace LibraryManagementApplication.DTOs.Libraries
{
    public class LibraryResponseDto
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public string Address { get; set; } = string.Empty;

        public int TotalBooks { get; set; }

        public int TotalMembers { get; set; }
    }
}
