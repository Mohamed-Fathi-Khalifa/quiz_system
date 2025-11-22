# 📚 Quiz System API - .NET 8

This project is a complete Web API designed to manage a comprehensive quiz and examination system. It is built using **ASP.NET Core 8** and strictly adheres to **Clean Architecture** principles, utilizing the **Service/Repository/Unit of Work** pattern.

## ✨ Core Features and Functionality

- **User Management:** Handles instructors (**`Instructor`**) who create content and students (**`Student`**) who take the exams.
- **Content Management:** Creation and organization of courses (**`Course`**), questions (**`Question`**), and multiple-choice options (**`Choice`**).
- **Exam Workflow:** Defines exams (**`Exam`**), manages the assignment of exams to students (**`ExamAssignment`**), and tracks the order of questions within a test (**`ExamQuestion`**).
- **Grading & Results:** Records granular student answers (**`StudentAnswer`**) and calculates the final result (**`Result`**) for a completed assignment.
- **Soft Deletion:** Implements logical deletion (**`IsDeleted`** flag) across all major entities to maintain historical data integrity.
- **API Standards:** Uses **DTOs** and centralized **`ErrorCode`** handling for consistent, self-describing API responses (200 OK, 404 Not Found, 409 Conflict, etc.).

---

## 🏗️ Project Architecture (Layered Approach)

The project structure is designed to separate concerns, making the system scalable, testable, and maintainable.

1.  **Controllers (API Layer):**
    - **Responsibility:** Handles HTTP requests, routes them, performs basic validation, and formats the final HTTP response.
    - **Interaction:** Calls methods in the **Services layer**.
    - **Data:** Uses **DTOs** for request and response payloads.
2.  **Services (Business Logic Layer):**
    - **Responsibility:** Contains all **core business rules** (e.g., verifying student enrollment, preventing duplicate submissions, auto-grading multiple-choice questions).
    - **Interaction:** Acts as the central orchestrator, using the **IUnitOfWork** interface for all data operations.
3.  **Interfaces (Contracts):**
    - Defines contracts for all **Services**, **Repositories**, and the **IUnitOfWork** pattern. This is crucial for **Dependency Injection (DI)** and allowing easy swapping of implementations.
4.  **Repositories / UnitOfWork (Data Access Layer):**
    - **Repositories:** Provide specialized access methods extending the generic **`IGeneralRepository<T>`**.
    - **UnitOfWork:** Manages the EF Core database context and aggregates all Repositories. It ensures data changes across multiple repositories are saved atomically via **`SaveChangesAsync()`**.
5.  **Data / Models (Domain Layer):**
    - Contains the **ApplicationDbContext** (EF Core configuration) and the core domain **Models** (e.g., `Student`, `Exam`).

---

## 📖 Key Entities and Their Functionality

The system provides **CRUD (Create, Read, Update, Delete)** operations for all major components:

| Entity                   | Role in the System                                                               | Key Functionality in Services                                                                           |
| :----------------------- | :------------------------------------------------------------------------------- | :------------------------------------------------------------------------------------------------------ |
| **Student / Instructor** | User accounts for content creation and consumption.                              | Basic CRUD, email validation (if implemented later).                                                    |
| **Course**               | Subject grouping.                                                                | Basic CRUD.                                                                                             |
| **Question**             | Test item.                                                                       | CRUD, Soft Deletion cascades to linked **`Choices`**.                                                   |
| **Choice**               | Multiple-choice options.                                                         | CRUD, validation against the associated **`Question`**.                                                 |
| **Exam**                 | The definition of a test.                                                        | Basic CRUD, filtering by **`Course`**.                                                                  |
| **ExamAssignment**       | **Assignment State:** Tracks a specific student's access and status for an exam. | Assigns Exam, updates `DueDate`, updates `IsTaken`/`IsCompleted` status.                                |
| **StudentAnswer**        | Records the student's submission for a single question.                          | Adds answer, auto-grades **`Choice`** answers immediately, ensures no duplicate answers for a question. |
| **Result**               | Final score record.                                                              | Adds `Result` and automatically marks the corresponding **`ExamAssignment`** as completed.              |

---

## ⚙️ Technical Requirements

- **Runtime:** **.NET 8 SDK**
- **Database:** **SQL Server** (configured via Connection String).
- **Tools:** **Entity Framework Core Tools** (`dotnet ef` or Package Manager Console).

## 🚀 Getting Started

### 1\. Configuration

Ensure your database connection string is set up in `appsettings.json`:

```json
// appsettings.json
"ConnectionStrings": {
    "CS": "Server=.;Database=quiz_system;Trusted_Connection=True;Encrypt=False;"
}
```

### 2\. Database Initialization

Since your project uses EF Core Migrations (and includes initial Seed Data), run the following commands from your project root to create the database schema and apply seed data:

```powershell
# (1) Ensure all code changes are compiled
dotnet build

# (2) Apply all existing migrations and create/update the database
dotnet ef database update
```

### 3\. Running the API

Start the application using .NET CLI:

```powershell
dotnet run
```

The **Swagger UI** endpoint will be accessible (usually at `https://localhost:[Port]/swagger`), providing full documentation and a testing interface for all controllers.
