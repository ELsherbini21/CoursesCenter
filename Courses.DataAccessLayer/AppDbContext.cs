using Courses.DataAccessLayer.Models;
using Courses.DataAccessLayer.Models.ChatModels;
using Courses.DataAccessLayer.Models.ChatModels.Courses.DataAccessLayer.Models.ChatModels;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace Courses.DataAccessLayer
{
    public class AppDbContext : IdentityDbContext<AppUser, AppRole, string>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {

        }

        public DbSet<Course> Courses { get; set; }

        public DbSet<Student> Students { get; set; }

        public DbSet<Teacher> Teachers { get; set; }

        public DbSet<Exam> Exams { get; set; }

        public DbSet<Question> Questions { get; set; }

        public DbSet<Answer> Answers { get; set; }

        public DbSet<StudentExam> StudentExams { get; set; }

        public DbSet<StudentAnswer> StudentAnswers { get; set; }

        public DbSet<City> Cities { get; set; }

        public DbSet<UserConnectionId> UserConnectionIds { get; set; }

        public DbSet<Group> Groups { get; set; }

        public DbSet<UserInGroup> UserInGroups { get; set; }

        public DbSet<MessageDetails> MessageDetails { get; set; }

        public DbSet<Message> Messages { get; set; }

        public DbSet<Group> GroupOfCoursePerTeachers { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer("Server=db36400.public.databaseasp.net; Database=db36400; User Id=db36400; Password=Ro8_7E=fc?4N; Encrypt=False; MultipleActiveResultSets=True", sqloption =>
                {
                    sqloption.EnableRetryOnFailure(
                            maxRetryCount: 5,
                            maxRetryDelay: TimeSpan.FromSeconds(10),
                            errorNumbersToAdd: null
                        );
                });
                optionsBuilder.UseLazyLoadingProxies();
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Here also i want to appy configurations that exsit in base class [IdentityDbContext].
            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());

            modelBuilder.Entity<Group>()
            .HasMany(g => g.Messages)
            .WithOne(m => m.Group)
            .HasForeignKey(m => m.GroupId)
            .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Group>()
                .HasMany(g => g.Members)
                .WithOne(ug => ug.Group)
                .HasForeignKey(ug => ug.GroupId)
                .OnDelete(DeleteBehavior.Cascade);


            modelBuilder.Entity<Message>()
            .HasOne(m => m.Sender)
            .WithMany()
            .HasForeignKey(m => m.SendUserId)
            .OnDelete(DeleteBehavior.NoAction); // 🔴 IMPORTANT

            modelBuilder.Entity<Message>()
                .HasMany(m => m.Reactions)
                .WithOne(r => r.Message)
                .HasForeignKey(r => r.MessageId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Message>()
                .HasMany(m => m.MessageDetails)
                .WithOne(md => md.Message)
                .HasForeignKey(md => md.MessageId)
                .OnDelete(DeleteBehavior.Cascade);



            modelBuilder.Entity<MessageDetails>()
                .HasOne(md => md.Receiver)
                .WithMany()
                .HasForeignKey(md => md.RecieverUserId)
                .OnDelete(DeleteBehavior.NoAction); // 🔴 IMPORTANT


            modelBuilder.Entity<MessageReaction>()
                .HasOne(r => r.User)
                .WithMany()
                .HasForeignKey(r => r.UserId)
                .OnDelete(DeleteBehavior.NoAction); // 🔴 IMPORTANT


            modelBuilder.Entity<FileAttachment>()
                .HasOne(f => f.Message)
                .WithMany()
                .HasForeignKey(f => f.MessageId)
                .OnDelete(DeleteBehavior.Cascade);


            modelBuilder.Entity<UserInGroup>()
    .HasOne(ug => ug.AppUser)
    .WithMany()
    .HasForeignKey(ug => ug.AppUserId)
    .OnDelete(DeleteBehavior.NoAction); // 🔴 IMPORTANT


            modelBuilder.Entity<UserConnectionId>()
    .HasOne(uc => uc.AppUser)
    .WithMany()
    .HasForeignKey(uc => uc.AppUserId)
    .OnDelete(DeleteBehavior.Cascade);



            modelBuilder.Entity<UserInGroup>()
    .HasIndex(x => new { x.GroupId, x.AppUserId })
    .IsUnique();


            modelBuilder.Entity<Message>()
    .HasQueryFilter(m => !m.IsDeleted);

            modelBuilder.Entity<Exam>()
    .HasOne(e => e.Course)
    .WithMany(c => c.Exams)
    .HasForeignKey(e => e.CourseId)
    .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Exam>()
                .HasOne(e => e.Teacher)
                .WithMany()
                .HasForeignKey(e => e.TeacherId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<Question>()
    .HasOne(q => q.Exam)
    .WithMany(e => e.Questions)
    .HasForeignKey(q => q.ExamId)
    .OnDelete(DeleteBehavior.Cascade);


            modelBuilder.Entity<Answer>()
    .HasOne(a => a.Question)
    .WithMany(q => q.AnswerList)
    .HasForeignKey(a => a.QuestionId)
    .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<StudentExam>()
    .HasOne(se => se.Exam)
    .WithMany()
    .HasForeignKey(se => se.ExamId)
    .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<StudentExam>()
                .HasOne(se => se.Student)
                .WithMany()
                .HasForeignKey(se => se.StudentId)
                .OnDelete(DeleteBehavior.NoAction); // 🔴 IMPORTANT


            modelBuilder.Entity<StudentAnswer>()
    .HasOne(sa => sa.StudentExam)
    .WithMany(se => se.StudentAnswers)
    .HasForeignKey(sa => sa.StudentExamId)
    .OnDelete(DeleteBehavior.Cascade); // ✅ OWNER

            modelBuilder.Entity<StudentAnswer>()
                .HasOne(sa => sa.Question)
                .WithMany()
                .HasForeignKey(sa => sa.QuestionId)
                .OnDelete(DeleteBehavior.NoAction); // 🔴 IMPORTANT


            modelBuilder.Entity<StudentExam>()
    .HasIndex(x => new { x.StudentId, x.ExamId })
    .IsUnique();


            modelBuilder.Entity<AppUser>()
    .HasOne(u => u.City)
    .WithMany()
    .HasForeignKey(u => u.CityId)
    .OnDelete(DeleteBehavior.NoAction);


            modelBuilder.Entity<Teacher>()
    .HasOne(t => t.AppUser)
    .WithMany()
    .HasForeignKey(t => t.AppUserId)
    .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<Teacher>()
                .HasOne(t => t.Course)
                .WithMany(c => c.Teachers)
                .HasForeignKey(t => t.CourseId)
                .OnDelete(DeleteBehavior.NoAction);


            modelBuilder.Entity<Student>()
        .HasOne(s => s.AppUser)
        .WithMany()
        .HasForeignKey(s => s.AppUserId)
        .OnDelete(DeleteBehavior.NoAction);



            modelBuilder.Entity<StudentsTeachers>()
    .HasOne(st => st.Student)
    .WithMany(s => s.StudentsTeachers)
    .HasForeignKey(st => st.StudentId)
    .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<StudentsTeachers>()
                .HasOne(st => st.Teacher)
                .WithMany(t => t.StudentsTeachers)
                .HasForeignKey(st => st.TeacherId)
                .OnDelete(DeleteBehavior.NoAction);



            modelBuilder.Entity<StudentsTeachers>()
    .HasIndex(x => new { x.StudentId, x.TeacherId })
    .IsUnique();




            modelBuilder.Entity<StudentsCuorses>()
                .HasOne(sc => sc.Student)
                .WithMany(s => s.StudentsCuorses)
                .HasForeignKey(sc => sc.StudentId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<StudentsCuorses>()
                .HasOne(sc => sc.Course)
                .WithMany(c => c.StudentsCuorses)
                .HasForeignKey(sc => sc.CourseId)
                .OnDelete(DeleteBehavior.Cascade);


            modelBuilder.Entity<Course>()
    .HasMany(c => c.Exams)
    .WithOne(e => e.Course)
    .HasForeignKey(e => e.CourseId)
    .OnDelete(DeleteBehavior.Cascade);


            modelBuilder.Entity<Exam>()
                .HasOne(e => e.Teacher)
                .WithMany(t => t.Exams)
                .HasForeignKey(e => e.TeacherId)
                .OnDelete(DeleteBehavior.NoAction);










        }

    }
}
