using Microsoft.AspNetCore.Identity;

namespace Courses.DataAccess.Entities;

public class AppRole : IdentityRole
{
    public AppRole() => Id = Guid.NewGuid().ToString();

    public AppRole(string name) : this() => Name = name;
}
