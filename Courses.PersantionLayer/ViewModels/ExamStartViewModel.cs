namespace Dummy.PersentLayer.Models
{
    // Define this class in your ViewModels folder (e.g., ExamViewModel.cs)
    public class ExamStartViewModel
    {
        public int ExamId { get; set; }
        public string ExamTitle { get; set; }
        public int DurationMinutes { get; set; }
        public List<QuestionClientViewModel> Questions { get; set; } = new List<QuestionClientViewModel>();
    }
}
