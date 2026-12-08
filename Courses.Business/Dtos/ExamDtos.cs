using System.ComponentModel.DataAnnotations;
using Courses.DataAccess.Enums;

namespace Courses.Business.Dtos;

/// <summary>The Attempt fields are filled only when a student looks at the list.</summary>
public record ExamListItem(
    int Id, string Title, int DurationMinutes, bool IsOpen, string CourseName, string TeacherName,
    int QuestionCount, int AttemptCount, int? AttemptId, ExamAttemptStatus? AttemptStatus, decimal? Percentage);

public class ExamForm
{
    [Required, StringLength(150, MinimumLength = 3)]
    public string Title { get; set; } = string.Empty;

    [Range(1, 240), Display(Name = "Duration (minutes)")]
    public int DurationMinutes { get; set; } = 30;

    [Range(1, int.MaxValue, ErrorMessage = "Choose a teacher."), Display(Name = "Teacher and course")]
    public int TeacherId { get; set; }
}

public record AnswerItem(int Id, string Text, bool IsCorrect);

public record QuestionItem(int Id, string Body, int Mark, QuestionType Type, List<AnswerItem> Answers);

public record AttemptItem(
    int Id, string StudentName, string ExamTitle, int Score, int TotalMarks,
    decimal Percentage, string Grade, bool IsPassed, DateTime? SubmitTime);

public record ExamDetails(
    int Id, string Title, string CourseName, string TeacherName, bool IsOpen, int DurationMinutes,
    List<QuestionItem> Questions, List<AttemptItem> Attempts, bool IsLocked);

public class QuestionForm
{
    public int? Id { get; set; }

    public int ExamId { get; set; }

    [Required, StringLength(1000), Display(Name = "Question")]
    public string Body { get; set; } = string.Empty;

    [Range(1, 10)]
    public int Mark { get; set; } = 2;

    public QuestionType Type { get; set; } = QuestionType.Mcq;

    /// <summary>Used by multiple choice only. Empty boxes are ignored.</summary>
    public List<string?> Options { get; set; } = [];

    /// <summary>Position of the right answer: in Options, or 0 = True and 1 = False.</summary>
    [Range(0, 5, ErrorMessage = "Mark the correct answer.")]
    public int CorrectIndex { get; set; }
}

/// <summary>What the student sees during an exam. It never contains the right answers.</summary>
public record ExamSheet(int AttemptId, string Title, int SecondsLeft, List<SheetQuestion> Questions);

public record SheetQuestion(int Id, string Body, int Mark, List<Lookup> Options);

/// <summary>Either a sheet to answer, or the id of an attempt that is already finished.</summary>
public record ExamStart(ExamSheet? Sheet, int? FinishedAttemptId);

public record QuestionResult(string Body, int Mark, int MarkObtained, bool IsCorrect, int? SelectedAnswerId, List<AnswerItem> Answers);

public record ExamResult(
    int AttemptId, int ExamId, string ExamTitle, string CourseName, string StudentName, ExamAttemptStatus Status,
    DateTime? SubmitTime, int TimeTakenSeconds, int Score, int TotalMarks, decimal Percentage, string Grade, bool IsPassed,
    int CorrectAnswers, int WrongAnswers, int SkippedQuestions, List<QuestionResult> Questions);
