namespace Courses.BussinessLogicLayer.Interfaces
{
    public interface IGroupValidationService
    {
        Task<bool> ValidateGroupMembershipAsync(int groupId, string userId);
    }

}

