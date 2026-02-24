using System.Security.Principal;

namespace Courses.DataAccessLayer.Models
{

    public class Exam : BaseEntity
    {
        public string Title { get; set; }

        public int Time { get; set; }

        public virtual List<Question> Questions { get; set; } = new List<Question>();

        public int CourseId { get; set; }
        public virtual Course Course { get; set; }


        // Teacher who will create this exam 
        public int TeacherId { get; set; }
        public virtual Teacher Teacher { get; set; }

        public bool IsExamCompleted { get; set; } = false;
    }
}
