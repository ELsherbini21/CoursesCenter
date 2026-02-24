namespace Dummy.PersentLayer.Models
{
    public class UserRoleSummaryViewModel
    {
        public string Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string UserName { get; set; }
        public string Email { get; set; }
        // The key addition: a list of the user's current roles
        public IList<string> CurrentRoles { get; set; } = new List<string>();
    }
}
