using System.ComponentModel.DataAnnotations;

namespace Dummy.PersentLayer.Models
{
    public class SignUpViewModel
    {
        [Required(ErrorMessage = "User Name is Required")]
        public string UserName { get; set; }

        [Required(ErrorMessage = "First Name is Required")]
        public string FirstName { get; set; }

        [Required(ErrorMessage = "Last Name is Required")]
        public string LastName { get; set; }

        [Required(ErrorMessage = "Email Is Required")]
        [EmailAddress(ErrorMessage = "Invalid Email")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Password Is Required")]
        [MinLength(5, ErrorMessage = "Minimum Password Length is 5")]
        [MaxLength(30, ErrorMessage = "Maximum Password Length is 30")]
        [DataType(DataType.Password)]
        public string Password { get; set; }

        [Required(ErrorMessage = "Confirm Password Is Required")]
        [Compare(nameof(Password), ErrorMessage = "Confirm Password doesn't match with Password")]
        [DataType(DataType.Password)]
        public string ConfirmPassword { get; set; }

        // --- NEW FIELDS ---
        [Required(ErrorMessage = "Age is Required")]
        [Range(18, 100, ErrorMessage = "Age must be between 18 and 100.")]
        public int Age { get; set; }

        [Required(ErrorMessage = "Phone Number is Required")]
        [Phone(ErrorMessage = "Invalid Phone Number")]
        public string PhoneNumber { get; set; }

        [Required(ErrorMessage = "Location is Required")]
        public int CityId { get; set; }

        [Required(ErrorMessage = "Role is Required")]
        public string RoleId { get; set; }

        // ?? CRITICAL CHANGE: Made nullable and removed [Required] 
        // Validation will be handled conditionally in the Controller/Service
        public int? CourseId { get; set; }

        [Required(ErrorMessage = "You must agree to the Terms and Conditions.")] // Added validation for IsAgree
        [Range(typeof(bool), "true", "true", ErrorMessage = "You must agree to the Terms and Conditions.")]
        public bool IsAgree { get; set; }
    }
}