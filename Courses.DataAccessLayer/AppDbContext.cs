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

        // Academic Entities
        public DbSet<Course> Courses { get; set; }
        public DbSet<Student> Students { get; set; }
        public DbSet<Teacher> Teachers { get; set; }
        public DbSet<StudentsTeachers> StudentsTeachers { get; set; }
        public DbSet<StudentsCuorses> StudentsCuorses { get; set; }

        // Exam Entities
        public DbSet<Exam> Exams { get; set; }
        public DbSet<Question> Questions { get; set; }
        public DbSet<Answer> Answers { get; set; }
        public DbSet<StudentExam> StudentExams { get; set; }
        public DbSet<StudentAnswer> StudentAnswers { get; set; }

        // Location
        public DbSet<City> Cities { get; set; }

        // Chat/Messaging Entities
        public DbSet<Group> Groups { get; set; }
        public DbSet<UserInGroup> UserInGroups { get; set; }
        public DbSet<Message> Messages { get; set; }
        public DbSet<MessageDetails> MessageDetails { get; set; }
        public DbSet<MessageReaction> MessageReactions { get; set; }
        public DbSet<FileAttachment> FileAttachments { get; set; }
        public DbSet<UserConnectionId> UserConnectionIds { get; set; }

        // 🔴 ADD THIS METHOD AS FALLBACK
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer(
"Server=localhost; Database=db36400; Trusted_Connection=True; TrustServerCertificate=True; MultipleActiveResultSets=True;",
                    sqloption =>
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
            base.OnModelCreating(modelBuilder);

            // Apply all configurations from assembly automatically
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        }
    }
}