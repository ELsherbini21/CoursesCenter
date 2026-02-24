namespace Dummy.PersentLayer.Models
{
    // This model is used to pass all user information to the profile view.
    public class UserProfileViewModel
    {
        // --- Profile Header ---
        public string UserId { get; set; } // Useful for Edit/Admin links
        public string UserName { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string FullName => $"{FirstName} {LastName}";
        public string Initial => FirstName.Length > 0 ? FirstName[0].ToString().ToUpper() : "U"; // 'U' for Unknown/Default

        // --- Contact & Basic Info ---
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public int Age { get; set; }

        // --- Mapped Data ---
        public string CityName { get; set; }
        public string RoleName { get; set; }

        // --- Course Data (Conditional) ---

        // Used ONLY for the Teacher role (one course)
        public string? TaughtCourseName { get; set; }

        // Used ONLY for the Student role (many courses)
        public List<string> StudentCourses { get; set; } = new List<string>();

        // --- Metadata ---
        public DateTime? RegistrationDate { get; set; }

        public IFormFile? ProfilePicture { get; set; }

        public string? ProfilePictureUrl { get; set; }
    }

}
