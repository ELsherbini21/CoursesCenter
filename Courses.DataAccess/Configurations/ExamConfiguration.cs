using Courses.DataAccess.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Courses.DataAccess.Configurations;

public class ExamConfiguration :
    IEntityTypeConfiguration<Exam>,
    IEntityTypeConfiguration<Question>,
    IEntityTypeConfiguration<Answer>,
    IEntityTypeConfiguration<StudentExam>,
    IEntityTypeConfiguration<StudentAnswer>
{
    public void Configure(EntityTypeBuilder<Exam> builder)
    {
        builder.Property(e => e.Title).HasMaxLength(150);
        builder.HasOne(e => e.Course).WithMany(c => c.Exams).HasForeignKey(e => e.CourseId)
            .OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(e => e.Teacher).WithMany(t => t.Exams).HasForeignKey(e => e.TeacherId)
            .OnDelete(DeleteBehavior.Restrict);
    }

    public void Configure(EntityTypeBuilder<Question> builder)
    {
        builder.Property(q => q.Body).HasMaxLength(1000);
        builder.HasOne(q => q.Exam).WithMany(e => e.Questions).HasForeignKey(q => q.ExamId)
            .OnDelete(DeleteBehavior.Cascade);
    }

    public void Configure(EntityTypeBuilder<Answer> builder)
    {
        builder.Property(a => a.Text).HasMaxLength(500);
        builder.HasOne(a => a.Question).WithMany(q => q.Answers).HasForeignKey(a => a.QuestionId)
            .OnDelete(DeleteBehavior.Cascade);
    }

    public void Configure(EntityTypeBuilder<StudentExam> builder)
    {
        builder.HasIndex(x => new { x.StudentId, x.ExamId }).IsUnique();
        builder.Property(x => x.Percentage).HasPrecision(5, 2);
        builder.Property(x => x.Grade).HasMaxLength(2);
        builder.HasOne(se => se.Exam).WithMany(e => e.StudentExams).HasForeignKey(se => se.ExamId)
            .OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(se => se.Student).WithMany(s => s.StudentExams).HasForeignKey(se => se.StudentId)
            .OnDelete(DeleteBehavior.NoAction);
    }

    public void Configure(EntityTypeBuilder<StudentAnswer> builder)
    {
        builder.HasOne(sa => sa.StudentExam).WithMany(se => se.StudentAnswers).HasForeignKey(sa => sa.StudentExamId)
            .OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(sa => sa.Question).WithMany().HasForeignKey(sa => sa.QuestionId)
            .OnDelete(DeleteBehavior.NoAction);
        builder.HasOne(sa => sa.SelectedAnswer).WithMany().HasForeignKey(sa => sa.SelectedAnswerId)
            .OnDelete(DeleteBehavior.NoAction);
    }
}
