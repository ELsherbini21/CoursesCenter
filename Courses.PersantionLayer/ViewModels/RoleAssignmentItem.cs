namespace Dummy.PersentLayer.Models
{
    // Helper class for the checklist in the view
    public class RoleAssignmentItem
    {
        public string RoleId { get; set; }
        public string RoleName { get; set; }
        // Crucial: Used to pre-check the box if the user already has this role
        public bool IsSelected { get; set; }
    }
}
