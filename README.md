# 🎓 CoursesCenter - Learning Management System

A comprehensive Learning Management System (LMS) built with ASP.NET Core 9.0, featuring course management, real-time communication, and automated exam assessment capabilities.

![.NET](https://img.shields.io/badge/.NET-9.0-512BD4?style=flat-square&logo=dotnet)
![C#](https://img.shields.io/badge/C%23-11.0-239120?style=flat-square&logo=c-sharp)
![SQL Server](https://img.shields.io/badge/SQL%20Server-2019-CC2927?style=flat-square&logo=microsoft-sql-server)
![Bootstrap](https://img.shields.io/badge/Bootstrap-5.3-7952B3?style=flat-square&logo=bootstrap)

## 📋 Table of Contents

- [Features](#-features)
- [Technology Stack](#-technology-stack)
- [Architecture](#-architecture)
- [Project Structure](#-project-structure)
- [Getting Started](#-getting-started)
- [Configuration](#-configuration)
- [Usage](#-usage)
- [Screenshots](#-screenshots)
- [Contributing](#-contributing)
- [License](#-license)

## ✨ Features

### 🔐 Authentication & Authorization
- **Multi-role System:** Admin, Teacher, and Student roles with role-based access control
- **Secure Authentication:** ASP.NET Core Identity with password policies
- **User Management:** Registration, login, profile management, and role assignment

### 📚 Course Management
- **Course CRUD Operations:** Create, read, update, and delete courses
- **Course Enrollment:** Students can enroll in courses
- **Teacher Assignment:** Assign teachers to specific courses
- **Course Tracking:** Monitor student progress and course statistics

### 📝 Exam Management System
- **Dynamic Exam Creation:** Create exams with multiple question types
- **Question Management:** Add multiple-choice questions with answers
- **Automated Grading:** Automatic scoring and grade calculation (A-F)
- **Exam Status Tracking:** Real-time exam completion status (Completed/Pending)
- **Performance Analytics:** Detailed student performance reports including:
  - Score and percentage
  - Correct/Wrong/Skipped answers
  - Time taken to complete
  - Pass/Fail status
- **Exam Views:** Multiple viewing options (Group by Course, Group by Teacher, All Exams)

### 💬 Real-time Chat System
- **Group Chat:** SignalR-based real-time messaging
- **Typing Indicators:** See when users are typing
- **Message Read Receipts:** Track message delivery and read status
- **File Attachments:** Support for file sharing
- **Message Reactions:** React to messages with emojis
- **Connection Management:** Automatic connection state handling

### 🎨 Modern UI/UX
- **Responsive Design:** Mobile-first approach with full mobile support
- **Glassmorphism Design:** Modern glass-effect UI with gradient backgrounds
- **Interactive Dashboards:** Real-time statistics and analytics
- **Smooth Animations:** CSS animations and transitions
- **Toast Notifications:** User-friendly notification system
- **Modal Confirmations:** Secure action confirmations

## 🛠 Technology Stack

### Backend
- **Framework:** ASP.NET Core 9.0 MVC
- **ORM:** Entity Framework Core 9.0
- **Database:** SQL Server
- **Authentication:** ASP.NET Core Identity
- **Real-time:** SignalR
- **Image Processing:** SixLabors.ImageSharp

### Frontend
- **UI Framework:** Bootstrap 5.3
- **JavaScript:** jQuery 3.7.1
- **Icons:** Bootstrap Icons
- **Styling:** Custom CSS with CSS Variables

### Architecture Patterns
- **Clean Architecture:** Separation of concerns (DAL, BLL, Presentation)
- **Repository Pattern:** Data access abstraction
- **Unit of Work Pattern:** Transaction management
- **Dependency Injection:** Loose coupling and testability

## 🏗 Architecture

The project follows **Clean Architecture** principles with three main layers:

```
CoursesCenter/
├── Courses.DataAccessLayer/          # Data Access Layer
│   ├── Models/                       # Entity models
│   ├── AppDbContext.cs               # Database context
│   └── Data/                         # Migrations and seeding
│
├── Courses.BussinessLogicLayer/      # Business Logic Layer
│   ├── Interfaces/                   # Service contracts
│   ├── Repos/                        # Repository implementations
│   └── DTOS/                         # Data Transfer Objects
│
└── Courses.PersantionLayer/          # Presentation Layer
    ├── Controllers/                  # MVC Controllers
    ├── Views/                        # Razor views
    ├── ViewModels/                   # View models
    └── Helpers/                      # Helper classes
```

### Key Design Patterns

1. **Repository Pattern:** Abstracts data access logic
2. **Unit of Work Pattern:** Manages database transactions
3. **Dependency Injection:** IoC container for service management
4. **MVC Pattern:** Separation of concerns in presentation layer

## 📁 Project Structure

```
CoursesCenter/
│
├── Courses.DataAccessLayer/
│   ├── Models/
│   │   ├── ChatModels/              # Chat-related entities
│   │   ├── ExamModels/              # Exam-related entities
│   │   ├── AppUser.cs               # User entity
│   │   ├── Course.cs                # Course entity
│   │   ├── Student.cs               # Student entity
│   │   └── Teacher.cs               # Teacher entity
│   ├── AppDbContext.cs              # EF Core DbContext
│   └── Data/
│       ├── migrations/              # Database migrations
│       └── seedingData/            # Seed data
│
├── Courses.BussinessLogicLayer/
│   ├── Interfaces/
│   │   ├── IUnitOfWork.cs           # Unit of Work interface
│   │   ├── IGenericRepo.cs         # Generic repository interface
│   │   ├── IChatService.cs          # Chat service interface
│   │   └── IExamRepo.cs             # Exam repository interface
│   ├── Repos/
│   │   ├── UnitOfWork.cs            # Unit of Work implementation
│   │   ├── GenericRepo.cs          # Generic repository
│   │   ├── ChatHub.cs              # SignalR hub
│   │   └── ChatService.cs          # Chat service
│   └── DTOS/                        # Data Transfer Objects
│
└── Courses.PersantionLayer/
    ├── Controllers/
    │   ├── AccountController.cs     # Authentication
    │   ├── CourseController.cs      # Course management
    │   ├── ExamController.cs        # Exam management
    │   ├── StudentController.cs     # Student operations
    │   ├── TeacherController.cs    # Teacher operations
    │   └── ChatController.cs       # Chat functionality
    ├── Views/                       # Razor views
    ├── ViewModels/                  # View models
    ├── Helpers/                     # Helper classes
    └── wwwroot/                     # Static files
```

## 🚀 Getting Started

### Prerequisites

- **.NET 9.0 SDK** or later
- **SQL Server** 2019 or later (or SQL Server Express)
- **Visual Studio 2022** or **Visual Studio Code** (recommended)
- **Git** for version control

### Installation

1. **Clone the repository**
   ```bash
   git clone https://github.com/yourusername/CoursesCenter.git
   cd CoursesCenter
   ```

2. **Restore NuGet packages**
   ```bash
   dotnet restore
   ```

3. **Update connection string**
   
   Open `Courses.PersantionLayer/appsettings.json` and update the connection string:
   ```json
   {
     "ConnectionStrings": {
       "DefaultConnection": "Server=.;Database=LearningHub.Database;Trusted_Connection=True;TrustServerCertificate=true;"
     }
   }
   ```

4. **Run database migrations**
   ```bash
   cd Courses.PersantionLayer
   dotnet ef database update --project ../Courses.DataAccessLayer
   ```

5. **Run the application**
   ```bash
   dotnet run --project Courses.PersantionLayer
   ```

6. **Access the application**
   
   Navigate to `https://localhost:5001` or `http://localhost:5000`

### Default Admin Credentials

After running the application with seed data, you can login with:

- **Email:** admin@gmail.com
- **Password:** AdminPassword123@
- **Username:** First_admin

## ⚙️ Configuration

### Database Configuration

The application uses SQL Server by default. To change the database:

1. Update the connection string in `appsettings.json`
2. Update `AppDbContext.cs` if using a different database provider
3. Run migrations: `dotnet ef database update`

### Identity Configuration

Identity settings can be configured in `ServiceCollectionExtensions.cs`:

```csharp
services.AddIdentity<AppUser, AppRole>(options =>
{
    options.Password.RequireDigit = true;
    options.Password.RequireLowercase = true;
    options.Password.RequireUppercase = true;
    options.Password.RequireNonAlphanumeric = true;
    options.Password.RequiredLength = 8;
    options.User.RequireUniqueEmail = true;
})
```

### SignalR Configuration

SignalR hub is configured in `Program.cs` and `WebApplicationExtensions.cs`. The chat hub endpoint is available at `/chatHub`.

## 📖 Usage

### For Administrators

1. **Login** with admin credentials
2. **Manage Users:** Create, update, and assign roles to users
3. **Manage Courses:** Create and manage courses
4. **Manage Teachers:** Assign teachers to courses
5. **View All Exams:** Access all exams across the system
6. **Monitor Statistics:** View system-wide statistics

### For Teachers

1. **Login** with teacher credentials
2. **Create Exams:** Create exams for assigned courses
3. **Add Questions:** Add questions with multiple answers
4. **View Student Submissions:** Review student exam results
5. **Manage Groups:** Create and manage course groups
6. **Chat with Students:** Communicate via real-time chat

### For Students

1. **Register/Login** with student credentials
2. **Enroll in Courses:** Browse and enroll in available courses
3. **Take Exams:** Complete exams within time limits
4. **View Results:** Check exam scores and detailed analytics
5. **Chat with Teachers:** Communicate via group chat
6. **Track Progress:** Monitor course and exam progress

## 📸 Screenshots

### Exam Management Dashboard
- Modern UI with statistics cards
- Real-time exam status tracking
- Multiple view options (Course, Teacher, All)

### Real-time Chat Interface
- Group chat functionality
- Typing indicators
- Message reactions and file attachments

### Student Exam Interface
- Clean exam taking interface
- Timer and progress tracking
- Instant results and analytics

## 🤝 Contributing

Contributions are welcome! Please follow these steps:

1. Fork the repository
2. Create a feature branch (`git checkout -b feature/AmazingFeature`)
3. Commit your changes (`git commit -m 'Add some AmazingFeature'`)
4. Push to the branch (`git push origin feature/AmazingFeature`)
5. Open a Pull Request

### Coding Standards

- Follow C# coding conventions
- Use meaningful variable and method names
- Add XML documentation comments for public methods
- Write clean, maintainable code following SOLID principles

## 📝 License

This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details.

## 👤 Author

**Your Name**
- GitHub: [@yourusername](https://github.com/yourusername)
- Email: your.email@example.com

## 🙏 Acknowledgments

- ASP.NET Core team for the excellent framework
- Bootstrap team for the UI framework
- SignalR team for real-time communication capabilities
- All contributors and open-source libraries used in this project

---

⭐ If you find this project helpful, please consider giving it a star!

#   C o u r s e s C e n t e r  
 "# CoursesCenter" 
"# CoursesCenter" 
