using Newtonsoft.Json;

namespace Dummy.PersentLayer.Models
{

    public class StudentExamSubmissionViewModel
    {
        public int ExamId { get; set; }
        public string StudentAnswersJson { get; set; } = "{}";
        public int TimeSpent { get; set; }
        public int TotalQuestions { get; set; }
        public int AnsweredQuestions { get; set; }
        public int FlaggedQuestions { get; set; }

        public Dictionary<int, int> GetStudentAnswers()
        {
            return string.IsNullOrEmpty(StudentAnswersJson)
                ? new Dictionary<int, int>()
                : JsonConvert.DeserializeObject<Dictionary<int, int>>(StudentAnswersJson);
        }

        public void SetStudentAnswers(Dictionary<int, int> answers)
        {
            StudentAnswersJson = JsonConvert.SerializeObject(answers);
        }
    }

    


}