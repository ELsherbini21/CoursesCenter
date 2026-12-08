using Courses.DataAccess.Entities;
using Courses.DataAccess.Enums;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Courses.DataAccess.Seeding;

/// <summary>
/// Demo data for local development. Safe to run on every start:
/// it only adds what is missing and never changes existing rows.
/// </summary>
public class DbSeeder(AppDbContext db, UserManager<AppUser> userManager, RoleManager<AppRole> roleManager)
{
    private static readonly string[] Cities =
    [
        "Cairo", "Giza", "Alexandria", "Aswan", "Asyut", "Beheira", "Beni Suef", "Dakahlia", "Damietta",
        "Faiyum", "Gharbia", "Ismailia", "Kafr El Sheikh", "Luxor", "Matruh", "Minya", "Monufia",
        "New Valley", "North Sinai", "Port Said", "Qalyubia", "Qena", "Red Sea", "Sharqia", "Sohag",
        "South Sinai", "Suez"
    ];

    private static readonly (string First, string Last)[] TeacherNames =
        [("Ahmed", "Hassan"), ("Mona", "Ibrahim"), ("Karim", "Adel"), ("Sara", "Mostafa")];

    private static readonly (string First, string Last)[] StudentNames =
    [
        ("Omar", "Ali"), ("Nour", "Samy"), ("Youssef", "Tarek"), ("Laila", "Fathy"), ("Hany", "Magdy"),
        ("Salma", "Nabil"), ("Mostafa", "Gamal"), ("Rana", "Ashraf"), ("Ziad", "Khaled"), ("Farida", "Wael"),
        ("Amr", "Sherif"), ("Habiba", "Emad")
    ];

    private static readonly (string Name, int Hours, decimal Price)[] CourseData =
        [("C# Fundamentals", 24, 1500), ("ASP.NET Core MVC", 32, 2200), ("SQL Server", 20, 1200), ("JavaScript", 28, 1800)];

    public async Task SeedAsync(string defaultPassword)
    {
        await SeedRolesAsync();
        await SeedCitiesAsync();
        var admin = await EnsureUserAsync("admin@courses.local", "System", "Admin", AppRoles.Admin, defaultPassword, 0);

        // The demo academic data is created only once, into an empty database.
        if (await db.Courses.AnyAsync()) return;

        var courses = await SeedCoursesAsync();
        var teachers = await SeedTeachersAsync(courses, defaultPassword);
        var students = await SeedStudentsAsync(defaultPassword);
        await SeedEnrollmentsAsync(students, teachers);
        await SeedExamsAsync(teachers);
        await SeedAttemptsAsync();
        await SeedChatAsync(admin, teachers);
    }

    private async Task SeedRolesAsync()
    {
        foreach (var role in AppRoles.All)
        {
            if (!await roleManager.RoleExistsAsync(role))
                Check(await roleManager.CreateAsync(new AppRole(role)));
        }
    }

    private async Task SeedCitiesAsync()
    {
        if (await db.Cities.AnyAsync()) return;
        db.Cities.AddRange(Cities.Select(name => new City { Name = name }));
        await db.SaveChangesAsync();
    }

    private async Task<AppUser> EnsureUserAsync(
        string email, string firstName, string lastName, string role, string password, int index)
    {
        var user = await userManager.FindByEmailAsync(email);
        if (user is not null) return user;

        var cityIds = await db.Cities.OrderBy(c => c.Id).Select(c => c.Id).Take(5).ToListAsync();
        user = new AppUser
        {
            UserName = email.Split('@')[0],
            Email = email,
            EmailConfirmed = true,
            FirstName = firstName,
            LastName = lastName,
            Age = 20 + index % 15,
            PhoneNumber = $"010{10000000 + index:D8}",
            CityId = cityIds[index % cityIds.Count],
            IsAgree = true
        };
        Check(await userManager.CreateAsync(user, password));
        Check(await userManager.AddToRoleAsync(user, role));
        return user;
    }

    private async Task<List<Course>> SeedCoursesAsync()
    {
        var today = DateOnly.FromDateTime(DateTime.Today);
        var courses = CourseData.Select((c, i) => new Course
        {
            Name = c.Name,
            TotalHoursPerMonth = c.Hours,
            Price = c.Price,
            StartDate = today.AddDays(-30 + i * 10),
            EndDate = today.AddDays(60 + i * 10)
        }).ToList();

        db.Courses.AddRange(courses);
        await db.SaveChangesAsync();
        return courses;
    }

    private async Task<List<Teacher>> SeedTeachersAsync(List<Course> courses, string password)
    {
        var teachers = new List<Teacher>();
        for (var i = 0; i < TeacherNames.Length; i++)
        {
            var (first, last) = TeacherNames[i];
            var user = await EnsureUserAsync($"teacher{i + 1}@courses.local", first, last, AppRoles.Teacher, password, i + 1);
            teachers.Add(new Teacher { AppUserId = user.Id, CourseId = courses[i % courses.Count].Id });
        }

        db.Teachers.AddRange(teachers);
        await db.SaveChangesAsync();
        return teachers;
    }

    private async Task<List<Student>> SeedStudentsAsync(string password)
    {
        var students = new List<Student>();
        for (var i = 0; i < StudentNames.Length; i++)
        {
            var (first, last) = StudentNames[i];
            var user = await EnsureUserAsync($"student{i + 1}@courses.local", first, last, AppRoles.Student, password, i + 10);
            students.Add(new Student { AppUserId = user.Id });
        }

        db.Students.AddRange(students);
        await db.SaveChangesAsync();
        return students;
    }

    // Every student takes two courses, so each course gets six students.
    private async Task SeedEnrollmentsAsync(List<Student> students, List<Teacher> teachers)
    {
        for (var i = 0; i < students.Count; i++)
        {
            foreach (var teacher in new[] { teachers[i % teachers.Count], teachers[(i + 1) % teachers.Count] })
            {
                db.StudentCourses.Add(new StudentCourse { StudentId = students[i].Id, CourseId = teacher.CourseId, IsPaid = i % 3 != 0 });
                db.StudentTeachers.Add(new StudentTeacher { StudentId = students[i].Id, TeacherId = teacher.Id });
            }
        }

        await db.SaveChangesAsync();
    }

    private async Task SeedExamsAsync(List<Teacher> teachers)
    {
        for (var i = 0; i < teachers.Count; i++)
        {
            var courseName = CourseData[i].Name;
            db.Exams.Add(BuildExam($"{courseName} - Quiz 1", 15, true, teachers[i], courseName));
            db.Exams.Add(BuildExam($"{courseName} - Midterm", 45, i % 2 == 0, teachers[i], courseName));
        }

        await db.SaveChangesAsync();
    }

    private static Exam BuildExam(string title, int minutes, bool isOpen, Teacher teacher, string courseName) => new()
    {
        Title = title,
        DurationMinutes = minutes,
        IsOpen = isOpen,
        TeacherId = teacher.Id,
        CourseId = teacher.CourseId,
        Questions =
        [
            Mcq($"Which option best describes {courseName}?", 3,
                "A technology used to build software", "A type of hardware", "An operating system", "A network cable"),
            Mcq("What should you do before changing working code?", 3,
                "Understand it and test it", "Delete it", "Copy it three times", "Rename every file"),
            TrueFalse($"Practice is important when learning {courseName}.", 2, true),
            TrueFalse("Duplicated code makes a project easier to maintain.", 2, false)
        ]
    };

    private static Question Mcq(string body, int mark, string correct, params string[] wrong) => new()
    {
        Body = body,
        Mark = mark,
        Type = QuestionType.Mcq,
        Answers =
        [
            new Answer { Text = correct, IsCorrect = true },
            .. wrong.Select(text => new Answer { Text = text })
        ]
    };

    private static Question TrueFalse(string body, int mark, bool isTrue) => new()
    {
        Body = body,
        Mark = mark,
        Type = QuestionType.TrueFalse,
        Answers = [new Answer { Text = "True", IsCorrect = isTrue }, new Answer { Text = "False", IsCorrect = !isTrue }]
    };

    // A few finished attempts, so the results pages and dashboard charts are not empty.
    // The first student keeps every exam untaken, so you can try the exam flow yourself.
    private async Task SeedAttemptsAsync()
    {
        var exams = await db.Exams
            .Where(e => e.IsOpen && e.Title.EndsWith("Quiz 1"))
            .Include(e => e.Questions).ThenInclude(q => q.Answers)
            .ToListAsync();
        var links = await db.StudentTeachers.OrderBy(st => st.StudentId).ToListAsync();
        var firstStudentId = links[0].StudentId;

        var n = 0;
        foreach (var exam in exams)
        {
            foreach (var link in links.Where(l => l.TeacherId == exam.TeacherId && l.StudentId != firstStudentId).Take(3))
            {
                var correctCount = 1 + n++ % exam.Questions.Count;
                var answers = exam.Questions.Select((q, i) =>
                {
                    var picked = q.Answers.First(a => a.IsCorrect == i < correctCount);
                    return new StudentAnswer
                    {
                        QuestionId = q.Id,
                        SelectedAnswerId = picked.Id,
                        IsCorrect = picked.IsCorrect,
                        MarkObtained = picked.IsCorrect ? q.Mark : 0
                    };
                }).ToList();

                var total = exam.Questions.Sum(q => q.Mark);
                var score = answers.Sum(a => a.MarkObtained);
                var percentage = Math.Round(score * 100m / total, 2);
                var started = DateTime.UtcNow.AddDays(-n);

                db.StudentExams.Add(new StudentExam
                {
                    ExamId = exam.Id,
                    StudentId = link.StudentId,
                    Status = ExamAttemptStatus.Submitted,
                    StartTime = started,
                    SubmitTime = started.AddMinutes(8),
                    TotalQuestions = exam.Questions.Count,
                    CorrectAnswers = answers.Count(a => a.IsCorrect),
                    WrongAnswers = answers.Count(a => !a.IsCorrect),
                    Score = score,
                    TotalMarks = total,
                    Percentage = percentage,
                    Grade = GradeScale.For(percentage),
                    IsPassed = GradeScale.IsPass(percentage),
                    StudentAnswers = answers
                });
            }
        }

        await db.SaveChangesAsync();
    }

    private async Task SeedChatAsync(AppUser admin, List<Teacher> teachers)
    {
        for (var i = 0; i < teachers.Count; i++)
        {
            var teacher = teachers[i];
            var teacherUser = (await userManager.FindByIdAsync(teacher.AppUserId))!;
            var courseName = CourseData[i].Name;
            var studentUserIds = await db.StudentTeachers
                .Where(st => st.TeacherId == teacher.Id)
                .Select(st => st.Student.AppUserId)
                .ToListAsync();

            db.Groups.Add(new Group
            {
                Name = $"{courseName} - {teacherUser.FirstName}",
                Description = $"Chat group for {courseName}",
                CreatedByUserId = admin.Id,
                TeacherId = teacher.Id,
                Members =
                [
                    new UserInGroup { AppUserId = admin.Id, IsAdmin = true },
                    new UserInGroup { AppUserId = teacherUser.Id, IsAdmin = true },
                    .. studentUserIds.Select(id => new UserInGroup { AppUserId = id })
                ],
                Messages =
                [
                    new Message { SenderId = teacherUser.Id, Text = $"Welcome to {courseName}!", SentAt = DateTime.UtcNow.AddHours(-5) },
                    new Message { SenderId = studentUserIds[0], Text = "Thank you, happy to be here.", SentAt = DateTime.UtcNow.AddHours(-4) }
                ]
            });
        }

        await db.SaveChangesAsync();
    }

    private static void Check(IdentityResult result)
    {
        if (!result.Succeeded)
            throw new InvalidOperationException(string.Join("; ", result.Errors.Select(e => e.Description)));
    }
}
