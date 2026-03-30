# TaskFlow — Smart Task Management System

A modern, full-stack Task Management application built with **.NET Core Web API** and **Angular 15**. Features a premium dark-mode UI with glassmorphism design, task prioritization, due dates, categories, search, and real-time filtering.

---

## ✨ Features

- **CRUD Operations** — Create, read, update, and delete tasks
- **Toggle Completion** — One-click toggle between completed and pending
- **Priority Levels** — Assign Low, Medium, or High priority to tasks
- **Due Dates** — Set deadlines and see overdue warnings
- **Categories** — Organize tasks by category (Work, Personal, Shopping, etc.)
- **Search** — Real-time search across task titles and descriptions
- **Smart Filters** — Filter by status (All, Pending, Completed) or priority level
- **Dashboard Stats** — Live counters for Total, Completed, and Pending tasks
- **Premium Dark UI** — Glassmorphism design with smooth animations and micro-interactions

---

## 🛠 Tech Stack

| Layer     | Technology                              |
|-----------|-----------------------------------------|
| Backend   | ASP.NET Core Web API (.NET 10)          |
| Frontend  | Angular 15 with Reactive Forms          |
| Database  | SQL Server (LocalDB / SQLEXPRESS)       |
| ORM       | Entity Framework Core 10                |
| Styling   | Custom CSS (Dark Mode + Glassmorphism)  |
| Fonts     | Inter (Google Fonts)                    |
| Bonus     | ASP.NET Core MVC Razor View (optional)  |

---

## 📁 Project Structure

```
TaskFlow/
├── TaskManagement.Api/        # Backend Web API
│   ├── Controllers/           # API endpoints (TasksController)
│   ├── Models/                # Database entities + TaskPriority enum
│   ├── DTOs/                  # Data transfer objects
│   ├── Services/              # Business logic layer
│   ├── Repositories/          # Data access layer
│   ├── Data/                  # EF Core DbContext + seed data
│   └── Program.cs             # App configuration & DI setup
│
├── TaskManagement.Ui/         # Angular frontend
│   └── src/app/
│       ├── components/        # task-list, task-form
│       ├── services/          # API calls via HttpClient
│       └── models/            # TypeScript interfaces
│
├── TaskManagement.Mvc/        # Bonus MVC client (Razor views)
│   ├── Controllers/
│   └── Views/Tasks/
│
└── README.md
```

---

## 🔌 API Endpoints

### Core CRUD

| Method | Endpoint            | Description            |
|--------|---------------------|------------------------|
| GET    | `/api/tasks`        | Get all tasks          |
| GET    | `/api/tasks/{id}`   | Get a single task      |
| POST   | `/api/tasks`        | Create a new task      |
| PUT    | `/api/tasks/{id}`   | Update a task          |
| DELETE | `/api/tasks/{id}`   | Delete a task          |

### Extended Endpoints

| Method | Endpoint                    | Description                          |
|--------|-----------------------------|--------------------------------------|
| PATCH  | `/api/tasks/{id}/toggle`    | Toggle task completion status        |
| GET    | `/api/tasks/completed`      | Get all completed tasks              |
| GET    | `/api/tasks/pending`        | Get all pending tasks                |
| GET    | `/api/tasks/search?q=term`  | Search tasks by title or description |
| GET    | `/api/tasks/priority/{0-2}` | Filter by priority (0=Low, 1=Medium, 2=High) |
| GET    | `/api/tasks/category/{name}`| Filter by category name              |
| GET    | `/api/tasks/stats`          | Get task statistics (total, completed, pending) |

---

## 🧩 Data Model

```csharp
public class TaskItem
{
    int Id
    string Title            // Required, max 200 chars
    string? Description
    bool IsCompleted        // Default: false
    TaskPriority Priority   // Enum: Low(0), Medium(1), High(2)
    DateTime? DueDate
    string? Category        // e.g., "Work", "Personal"
    DateTime CreatedAt
    DateTime? UpdatedAt
}
```

---

## 🔄 How It Works (Request Flow)

1. You fill in the form (title, description, priority, due date, category) and hit **Create Task**
2. Angular's `TaskService` sends a `POST` request to the API
3. The `TasksController` receives the request and passes the DTO to the `TaskService`
4. The service maps the DTO into a `TaskItem` entity and hands it to the `TaskRepository`
5. The repository uses Entity Framework to insert the record into SQL Server
6. The saved task flows back as a `TaskItemDto` response to the frontend

Each layer has a clear responsibility — Controllers handle HTTP, Services handle logic, Repositories handle data.

---

## 🚀 How to Run

### Prerequisites

- .NET 6+ SDK (tested with .NET 10)
- Node.js (v16+)
- Angular CLI (`npm install -g @angular/cli`)
- SQL Server LocalDB or SQLEXPRESS

### 1. Start the Backend API

```bash
cd TaskManagement.Api
dotnet run --launch-profile https
```

The API starts on `https://localhost:7137`. Check Swagger at `https://localhost:7137/swagger`.

The database is auto-created on the first run with sample data — no migrations needed.

### 2. Start the Angular Frontend

```bash
cd TaskManagement.Ui
npm install
ng serve
```

Opens the app at `http://localhost:4200`. Make sure the API is already running before you start the frontend.

### 3. Start the MVC App (Optional)

```bash
cd TaskManagement.Mvc
dotnet run
```

Navigate to the `/Tasks` page to see a server-rendered task list.

---

## 🎨 UI Design

The frontend features a **premium dark-mode** design with:

- **Glassmorphism cards** with backdrop blur and subtle borders
- **Gradient accents** (violet → cyan color scheme)
- **Animated task cards** with staggered entrance animations
- **Interactive elements**: hover lift effects, glowing focus states, animated checkboxes
- **Stats dashboard** with live counters
- **Priority badges** with color-coded indicators (green/amber/red)
- **Due date badges** with overdue warnings
- **Category tags** for visual organization
- **Responsive layout** that works on all screen sizes

---

## ✅ Key Features Implemented

- Full async/await pattern across all backend layers
- Repository pattern with dependency injection
- DTO-based request/response models with validation
- CORS configuration for Angular frontend
- Seed data via EF Core's `OnModelCreating`
- Reactive forms with client-side validation
- Real-time search and filtering via dedicated API endpoints
- Toggle endpoint (PATCH) for efficient status updates
- Task statistics endpoint for dashboard
- Custom CSS design system with CSS variables
- Responsive UI with mobile-first approach

---

## 👤 Author

**Mohd Yusuf Ali**

Built as a demonstration of full-stack development skills with .NET and Angular.
