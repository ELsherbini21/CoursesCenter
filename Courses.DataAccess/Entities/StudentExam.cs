using Courses.DataAccess.Enums;

namespace Courses.DataAccess.Entities;

/// <summary>One attempt of one student at one exam.</summary>
public class StudentExam : BaseEntity
{
    public int ExamId { get; set; }
    public Exam Exam { get; set; } = null!;
    public int StudentId { get; set; }
    public Student Student { get; set; } = null!;

    public ExamAttemptStatus Status { get; set; } = ExamAttemptStatus.InProgress;
    public DateTime StartTime { get; set; }
    public DateTime? SubmitTime { get; set; }

    public int TotalQuestions { get; set; }
    public int CorrectAnswers { get; set; }
    public int WrongAnswers { get; set; }
    public int SkippedQuestions { get; set; }
    public int Score { get; set; }
    public int TotalMarks { get; set; }
    public decimal Percentage { get; set; }
    public string Grade { get; set; } = string.Empty;
    public bool IsPassed { get; set; }

    public ICollection<StudentAnswer> StudentAnswers { get; set; } = [];
}
