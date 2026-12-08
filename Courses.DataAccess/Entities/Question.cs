using Courses.DataAccess.Enums;

namespace Courses.DataAccess.Entities;

public class Question : BaseEntity
{
    public string Body { get; set; } = string.Empty;
    public int Mark { get; set; }
    public QuestionType Type { get; set; }
    public int ExamId { get; set; }
    public Exam Exam { get; set; } = null!;

    public ICollection<Answer> Answers { get; set; } = [];
}
