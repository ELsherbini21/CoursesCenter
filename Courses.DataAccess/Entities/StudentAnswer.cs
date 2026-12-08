namespace Courses.DataAccess.Entities;

public class StudentAnswer : BaseEntity
{
    public int StudentExamId { get; set; }
    public StudentExam StudentExam { get; set; } = null!;
    public int QuestionId { get; set; }
    public Question Question { get; set; } = null!;
    public int? SelectedAnswerId { get; set; }
    public Answer? SelectedAnswer { get; set; }
    public bool IsCorrect { get; set; }
    public int MarkObtained { get; set; }
}
