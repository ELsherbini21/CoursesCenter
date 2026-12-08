# CoursesCenter

A web app for a training centre, built with ASP.NET Core 9 MVC. It manages courses, teachers, students and exams, and has a real-time group chat.

## Features

| Role | Can do |
|---|---|
| Admin | Dashboard with charts; manage courses, teachers, students, enrollments, roles and user roles; see all exams |
| Teacher | Create exams; add multiple choice and true/false questions; open and close exams; see results; chat with their students |
| Student | See their courses; take exams with a time limit; see results; chat with their group |

- Exams are graded on the server. A question is locked once a student has attempted the exam.
- Chat (SignalR) with typing indicator, reactions, message delete, file upload and voice notes.
- Password helper on sign-up. It uses Google Gemini when a key is set and works without one.
- Light and dark theme.

## Technology

ASP.NET Core 9 MVC, Entity Framework Core 9, SQL Server, ASP.NET Core Identity, SignalR, Bootstrap 5.3, Chart.js.

## Structure

```
Courses.Web         Controllers, Hubs, Views, wwwroot
     |  calls
Courses.Business    Services, Repositories, Unit of Work, DTOs
     |  uses
Courses.DataAccess  Entities, AppDbContext, Configurations, Migrations, Seeding
```

## Run it

You need the .NET SDK (9 or later) and a local SQL Server.

1. Check the connection string in `Courses.Web/appsettings.json`. The default uses `localhost` with Windows authentication.
2. Start the app:

   ```bash
   dotnet run --project Courses.Web --launch-profile https
   ```

3. Open <https://localhost:7018>.

In the Development environment the app creates the database and adds the demo data on start. Other environments do neither: apply the migrations and create the roles before the first run.

### Demo accounts (Development only)

| Role | Email | Password |
|---|---|---|
| Admin | `admin@courses.local` | `Pass@123` |
| Teacher | `teacher1@courses.local` to `teacher4@courses.local` | `Pass@123` |
| Student | `student1@courses.local` to `student12@courses.local` | `Pass@123` |

The password comes from `Seed:DefaultPassword` in `appsettings.Development.json`. `student1` has no exam attempts, so use that account to try taking an exam.

### Gemini key (optional)

Keep the key out of the code, in .NET user secrets:

```bash
dotnet user-secrets set "Gemini:ApiKey" "<your-key>" --project Courses.Web
```

### Database changes

```bash
cd Courses.Web
dotnet tool restore
dotnet ef migrations add <Name> --project ../Courses.DataAccess --startup-project .
```

## Known limits

- Anyone can sign up as a teacher. There is no admin approval step yet.
- A member removed from a chat group keeps receiving its messages until they reload the page.
- Scripts loaded from a CDN have no integrity hashes.
- There are no automated tests in the repository.
