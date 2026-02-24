using Microsoft.AspNetCore.Identity;

namespace Courses.DataAccessLayer.Models
{
    public class AppRole : IdentityRole
    {
        public AppRole()
        {
            base.Id = Guid.NewGuid().ToString();

        }
    }
}
