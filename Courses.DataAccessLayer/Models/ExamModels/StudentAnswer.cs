namespace Courses.DataAccessLayer.Models
{
    public class StudentAnswer : BaseEntity
    {
        public int StudentExamId { get; set; }
        public virtual StudentExam StudentExam { get; set; }

        public int QuestionId { get; set; }
        public virtual Question Question { get; set; }

        public int? SelectedAnswerId { get; set; }
        public string SelectedAnswerText { get; set; }
        public bool IsCorrect { get; set; }

        public decimal MarkObtained { get; set; }
        public int TimeSpentOnQuestion { get; set; } = 0;
        public DateTime AnsweredAt { get; set; } = DateTime.Now;
    }
}