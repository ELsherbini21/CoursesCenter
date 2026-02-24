namespace Courses.DataAccessLayer.Models
{
    public class BaseEntity
    {
        public int Id { get; set; }

        public string ExternalId { get; set; } = Guid.NewGuid().ToString();

    }




}
