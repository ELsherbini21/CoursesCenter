namespace Dummy.PersentLayer.Models
{
    public class QuestionClientViewModel
    {
        public int QuestionId { get; set; }
        public string Body { get; set; }
        public int Mark { get; set; }
        public string Type { get; set; }
        public List<AnswerClientViewModel> AnswerList { get; set; } = new List<AnswerClientViewModel>();
    }
}
