namespace Courses.DataAccessLayer.Models
{
    public class Question : BaseEntity
    {
        public string Body { get; set; }

        public string Mark { get; set; }

        public virtual ICollection<Answer> AnswerList { get; set; } = new List<Answer>();

        public string RightAnswer { get; set; }


        // My Edition [Each Question should Related to exam ]
        public int ExamId { get; set; }
        public virtual Exam Exam { get; set; }

        public string Type { get; set; }

    }
}