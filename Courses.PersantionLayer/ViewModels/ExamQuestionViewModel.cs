using Courses.DataAccessLayer.Models;
using System.ComponentModel.DataAnnotations;

namespace Dummy.PersentLayer.Models
{
    public class ExamQuestionViewModel
    {
        public int? questionId { get; set; }

        [Required]
        public int ExamId { get; set; }

        [Required]
        public string ExamName { get; set; }

        // related for Questions.

        [Required]
        public string Body { get; set; }

        [Required]
        [Range(1, 10)]
        public string Mark { get; set; }

        // related to answers .
        public List<string> AnswersList { get; set; } = new List<string>();

        [Required]
        public string RightAnswer { get; set; }
    }
}
