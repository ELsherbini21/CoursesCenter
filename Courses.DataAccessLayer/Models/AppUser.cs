using Courses.DataAccessLayer.Models.ChatModels;
using Microsoft.AspNetCore.Identity;

namespace Courses.DataAccessLayer.Models
{
    public class AppUser : IdentityUser
    {
        public string FirstName { get; set; }

        public string LastName { get; set; }

        public bool IsAgree { get; set; }

        public int Age { get; set; }

        public int CityId { get; set; }
        public virtual City City { get; set; }

        public string? ProfilePicturePath { get; set; }

        public virtual ICollection<UserInGroup> UserInGroups { get; set; } = new List<UserInGroup>();

        public DateTime? LastLoginDate { get; set; }  // Added this


    }
}
