namespace Dummy.PersentLayer.Models
{
    public class UserRolesViewModel
    {
        // The ID of the user we are modifying
        public string UserId { get; set; }

        // The full name or identifier of the user
        public string UserName { get; set; }

        // A list of all available roles in the system
        public List<RoleAssignmentItem> AllRoles { get; set; } = new List<RoleAssignmentItem>();
    }
}
