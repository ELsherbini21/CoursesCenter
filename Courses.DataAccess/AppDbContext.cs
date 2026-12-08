using Courses.DataAccess.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace Courses.DataAccess;

public class AppDbContext(DbContextOptions<AppDbContext> options)
    : IdentityDbContext<AppUser, AppRole, string>(options)
{
    public DbSet<City> Cities => Set<City>();
    public DbSet<Course> Courses => Set<Course>();
    public DbSet<Student> Students => Set<Student>();
    public DbSet<Teacher> Teachers => Set<Teacher>();
    public DbSet<StudentCourse> StudentCourses => Set<StudentCourse>();
    public DbSet<StudentTeacher> StudentTeachers => Set<StudentTeacher>();

    public DbSet<Exam> Exams => Set<Exam>();
    public DbSet<Question> Questions => Set<Question>();
    public DbSet<Answer> Answers => Set<Answer>();
    public DbSet<StudentExam> StudentExams => Set<StudentExam>();
    public DbSet<StudentAnswer> StudentAnswers => Set<StudentAnswer>();

    public DbSet<Group> Groups => Set<Group>();
    public DbSet<UserInGroup> UserInGroups => Set<UserInGroup>();
    public DbSet<Message> Messages => Set<Message>();
    public DbSet<MessageDetails> MessageDetails => Set<MessageDetails>();
    public DbSet<MessageReaction> MessageReactions => Set<MessageReaction>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }

    protected override void ConfigureConventions(ModelConfigurationBuilder builder)
    {
        builder.Properties<DateTime>().HaveConversion<UtcDateTimeConverter>();
    }

    // All dates are saved in UTC. SQL Server forgets that, so we mark them as UTC again when reading.
    private sealed class UtcDateTimeConverter() : ValueConverter<DateTime, DateTime>(
        value => value, value => DateTime.SpecifyKind(value, DateTimeKind.Utc));
}
