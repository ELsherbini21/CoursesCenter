using Courses.DataAccessLayer.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Courses.DataAccessLayer.Configurations
{
    public class StudentsCoursesConfiguration : IEntityTypeConfiguration<StudentsCuorses>
    {
        public void Configure(EntityTypeBuilder<StudentsCuorses> builder)
        {
            builder.HasOne(sc => sc.Student)
                .WithMany(s => s.StudentsCuorses)
                .HasForeignKey(sc => sc.StudentId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(sc => sc.Course)
                .WithMany(c => c.StudentsCuorses)
                .HasForeignKey(sc => sc.CourseId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}