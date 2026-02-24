namespace Courses.DataAccessLayer.Models
{
    public class StudentExam : BaseEntity
    {
        public int ExamId { get; set; }
        public virtual Exam Exam { get; set; }

        public int StudentId { get; set; }
        public virtual Student Student { get; set; }

        public DateTime StartTime { get; set; }
        public DateTime SubmitTime { get; set; }
        public int TotalQuestions { get; set; }
        public int CorrectAnswers { get; set; }
        public int WrongAnswers { get; set; }
        public int SkippedQuestions { get; set; }

        public decimal Score { get; set; }
        public decimal Percentage { get; set; }
        public string Grade { get; set; }
        public bool IsPassed { get; set; }
        public string Status { get; set; } = "Submitted";

        public int TimeTakenSeconds { get; set; }
        public string IpAddress { get; set; }
        public string BrowserInfo { get; set; }

        public virtual ICollection<StudentAnswer> StudentAnswers { get; set; } = new List<StudentAnswer>();
    }
}