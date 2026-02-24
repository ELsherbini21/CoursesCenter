using Courses.DataAccessLayer.Models;
using Microsoft.CodeAnalysis.CodeFixes;

namespace Dummy.PersentLayer.Models
{
    public class ExamViewModel
    {
        public ExamViewModel()
        {

        }
        public string Title { get; set; }

        public int Id { get; set; }

        public int Time { get; set; }

        public int CourseId { get; set; }

        public int teacherId { get; set; }


        // to display course.name
        public Course? Course { get; set; }

        public Teacher? Teacher { get; set; }

        public bool? IsExamCompleted { get; set; } = false;


        public Exam GetExamFromExamViewModel()
            => new Exam()
            {
                Id = this.Id,
                Time = this.Time,
                CourseId = this.CourseId,
                Title = this.Title,
                TeacherId = this.teacherId,
                IsExamCompleted = this.IsExamCompleted.Value
            };

    }



}
