namespace Dummy.PersentLayer.Models
{
    public class ExamResultsViewModel
    {
        public int StudentExamId { get; set; }
        public int ExamId { get; set; }
        public string ExamTitle { get; set; }
        public string CourseName { get; set; }
        public string StudentName { get; set; }
        public string StudentId { get; set; }
        public DateTime ExamDate { get; set; }

        // Score Information
        public decimal Score { get; set; }
        public decimal TotalMarks { get; set; }
        public decimal Percentage { get; set; }
        public string Grade { get; set; }
        public bool IsPassed { get; set; }

        // Question Statistics
        public int CorrectAnswers { get; set; }
        public int WrongAnswers { get; set; }
        public int SkippedQuestions { get; set; }
        public int TimeTaken { get; set; } // in seconds

        // Detailed Questions
        public List<QuestionResultViewModel> Questions { get; set; } = new List<QuestionResultViewModel>();
    }

}
