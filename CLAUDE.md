# CoursesCenter architecture

ASP.NET Core 9 MVC, EF Core 9 (SQL Server), Identity, SignalR, Bootstrap 5.3. Setup is in `README.md`.

## Layers
`Courses.Web` → `Courses.Business` → `Courses.DataAccess`

- Controllers and `Hubs/ChatHub.cs` are thin: they call a service and return a view or send an event.
- Services (`Courses.Business/Services`) hold the rules. Interface and class share one file.
- Data access goes through `IUnitOfWork.Repo<T>()`. `Query()` returns `IQueryable`, so filter and project in SQL.
- No lazy loading: use `Include` or projections. Split queries are the default.
- No separate view models or mappers: views use the records and form classes in `Courses.Business/Dtos`.

## Reuse these
- `Result` / `Result<T>`: outcome of a service call.
- `UserContext` (`User.ToUserContext()`): who is calling. Services use it for ownership checks.
- `AppController`: `CurrentUser`, `Notify`.
- `AppRoles`: role names. Never write them as text.
- `GradeScale`: grades and pass mark.
- `FileStorageService`: the only code that writes uploads to disk.

## Rules
- Every controller has `[Authorize]`; anonymous actions say `[AllowAnonymous]`.
- A role check is not enough: also check that the record belongs to the caller.
- Anti-forgery is checked on every POST by a global filter. In JavaScript use `App.post`.
- Never compute a score from values sent by the browser.
- Dates are stored in UTC (`AppDbContext.ConfigureConventions`).
- Styles go in `wwwroot/css/app.css`, page scripts in `wwwroot/js/pages/`. No inline style or script blocks.
