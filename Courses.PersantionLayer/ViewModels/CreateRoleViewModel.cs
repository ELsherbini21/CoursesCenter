using System.ComponentModel.DataAnnotations;

namespace Dummy.PersentLayer.Models
{
    public class CreateRoleViewModel
    {
        [Required(ErrorMessage = "Role Name is required.")]
        [StringLength(50, MinimumLength = 3, ErrorMessage = "Role name must be between 3 and 50 characters.")]
        [Display(Name = "Role Name")]
        public string RoleName { get; set; }
    }

}
