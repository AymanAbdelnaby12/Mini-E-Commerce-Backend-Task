 

namespace Mini_E_Commerce.Api.Dtos.UserProfile
{
    public class UpdateUserProfileDto
    {
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? UserName { get; set; }
        public string? Phone { get; set; }
        public string? Address { get; set; } 
        public DateTime? DateOfBirth { get; set; }
        public IFormFile? ProfilePicture { get; set; }
    }
}
