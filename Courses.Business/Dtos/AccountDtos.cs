using System.ComponentModel.DataAnnotations;

namespace Courses.Business.Dtos;

public record Lookup(int Id, string Name);

public class SignInForm
{
    [Required, EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required, DataType(DataType.Password)]
    public string Password { get; set; } = string.Empty;

    [Display(Name = "Remember me")]
    public bool RememberMe { get; set; }
}

public class SignUpForm
{
    [Required, StringLength(30, MinimumLength = 3), Display(Name = "User name")]
    public string UserName { get; set; } = string.Empty;

    [Required, StringLength(50), Display(Name = "First name")]
    public string FirstName { get; set; } = string.Empty;

    [Required, StringLength(50), Display(Name = "Last name")]
    public string LastName { get; set; } = string.Empty;

    [Required, EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required, DataType(DataType.Password), StringLength(100, MinimumLength = 8)]
    public string Password { get; set; } = string.Empty;

    [Required, DataType(DataType.Password), Compare(nameof(Password)), Display(Name = "Confirm password")]
    public string ConfirmPassword { get; set; } = string.Empty;

    [Range(10, 100)]
    public int Age { get; set; } = 20;

    [Required, RegularExpression(@"^01[0125]\d{8}$", ErrorMessage = "Enter an Egyptian mobile number (11 digits).")]
    [Display(Name = "Phone number")]
    public string PhoneNumber { get; set; } = string.Empty;

    [Range(1, int.MaxValue, ErrorMessage = "Choose a city."), Display(Name = "City")]
    public int CityId { get; set; }

    /// <summary>Only Student or Teacher. The service rejects anything else.</summary>
    [Required, Display(Name = "I am a")]
    public string Role { get; set; } = "Student";

    [Display(Name = "Course you teach")]
    public int? CourseId { get; set; }

    [Range(typeof(bool), "true", "true", ErrorMessage = "You must accept the terms."), Display(Name = "I accept the terms")]
    public bool IsAgree { get; set; }
}

public class ProfileForm
{
    [Required]
    public string UserId { get; set; } = string.Empty;

    [Required, StringLength(50), Display(Name = "First name")]
    public string FirstName { get; set; } = string.Empty;

    [Required, StringLength(50), Display(Name = "Last name")]
    public string LastName { get; set; } = string.Empty;

    [Required, RegularExpression(@"^01[0125]\d{8}$", ErrorMessage = "Enter an Egyptian mobile number (11 digits).")]
    [Display(Name = "Phone number")]
    public string PhoneNumber { get; set; } = string.Empty;

    [Range(10, 100)]
    public int Age { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Choose a city."), Display(Name = "City")]
    public int CityId { get; set; }
}

public record UserProfile(
    ProfileForm Form, string FullName, string UserName, string Email, string RoleName,
    string CityName, string? PictureUrl, List<string> CourseNames);

public record RoleItem(string Id, string Name, int UserCount, bool IsBuiltIn);

public record UserRoleItem(string UserId, string FullName, string Email, string RoleName, string? PictureUrl);
