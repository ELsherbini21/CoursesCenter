using Courses.DataAccess.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Courses.DataAccess.Configurations;

public class PeopleConfiguration :
    IEntityTypeConfiguration<AppUser>,
    IEntityTypeConfiguration<City>,
    IEntityTypeConfiguration<Course>,
    IEntityTypeConfiguration<Student>,
    IEntityTypeConfiguration<Teacher>,
    IEntityTypeConfiguration<StudentCourse>,
    IEntityTypeConfiguration<StudentTeacher>
{
    public void Configure(EntityTypeBuilder<AppUser> builder)
    {
        builder.Property(u => u.FirstName).HasMaxLength(50);
        builder.Property(u => u.LastName).HasMaxLength(50);
        builder.HasOne(u => u.City).WithMany().HasForeignKey(u => u.CityId)
            .OnDelete(DeleteBehavior.NoAction);
    }

    public void Configure(EntityTypeBuilder<City> builder)
    {
        builder.Property(c => c.Name).HasMaxLength(60);
        builder.HasIndex(c => c.Name).IsUnique();
    }

    public void Configure(EntityTypeBuilder<Course> builder)
    {
        builder.Property(c => c.Name).HasMaxLength(60);
        builder.Property(c => c.Price).HasPrecision(10, 2);
        builder.HasIndex(c => c.Name).IsUnique();
    }

    public void Configure(EntityTypeBuilder<Student> builder)
    {
        builder.HasIndex(s => s.AppUserId).IsUnique();
        builder.HasOne(s => s.AppUser).WithMany().HasForeignKey(s => s.AppUserId)
            .OnDelete(DeleteBehavior.NoAction);
    }

    public void Configure(EntityTypeBuilder<Teacher> builder)
    {
        builder.HasIndex(t => t.AppUserId).IsUnique();
        builder.HasOne(t => t.AppUser).WithMany().HasForeignKey(t => t.AppUserId)
            .OnDelete(DeleteBehavior.NoAction);
        builder.HasOne(t => t.Course).WithMany(c => c.Teachers).HasForeignKey(t => t.CourseId)
            .OnDelete(DeleteBehavior.NoAction);
    }

    public void Configure(EntityTypeBuilder<StudentCourse> builder)
    {
        builder.HasIndex(x => new { x.StudentId, x.CourseId }).IsUnique();
        builder.HasOne(sc => sc.Student).WithMany(s => s.StudentCourses).HasForeignKey(sc => sc.StudentId)
            .OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(sc => sc.Course).WithMany(c => c.StudentCourses).HasForeignKey(sc => sc.CourseId)
            .OnDelete(DeleteBehavior.Cascade);
    }

    public void Configure(EntityTypeBuilder<StudentTeacher> builder)
    {
        builder.HasIndex(x => new { x.StudentId, x.TeacherId }).IsUnique();
        builder.HasOne(st => st.Student).WithMany(s => s.StudentTeachers).HasForeignKey(st => st.StudentId)
            .OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(st => st.Teacher).WithMany(t => t.StudentTeachers).HasForeignKey(st => st.TeacherId)
            .OnDelete(DeleteBehavior.NoAction);
    }
}
