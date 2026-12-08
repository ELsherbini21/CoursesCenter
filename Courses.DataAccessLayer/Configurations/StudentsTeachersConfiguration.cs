using Courses.DataAccessLayer.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Courses.DataAccessLayer.Configurations
{
    public class StudentsTeachersConfiguration : IEntityTypeConfiguration<StudentsTeachers>
    {
        public void Configure(EntityTypeBuilder<StudentsTeachers> builder)
        {
            builder.HasIndex(x => new { x.StudentId, x.TeacherId }).IsUnique();

            builder.HasOne(st => st.Student)
                .WithMany(s => s.StudentsTeachers)
                .HasForeignKey(st => st.StudentId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasOne(st => st.Teacher)
                .WithMany(t => t.StudentsTeachers)
                .HasForeignKey(st => st.TeacherId)
                .OnDelete(DeleteBehavior.NoAction);
        }
    }
}