namespace Dummy.PersentLayer.Models
{


    public class QuestionResultViewModel
    {
        public int QuestionId { get; set; }
        public string Body { get; set; }
        public int Mark { get; set; }
        public decimal MarkObtained { get; set; }
        public bool IsCorrect { get; set; }
        public string StudentAnswer { get; set; }
        public string CorrectAnswer { get; set; }
        public List<AnswerOptionViewModel> Options { get; set; } = new List<AnswerOptionViewModel>();
    }

}
