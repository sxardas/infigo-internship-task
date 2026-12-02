# ✅ Task Checklist & Progress Dashboard

A small ASP.NET Core MVC app for managing **projects**, their **tasks** and a **checklist inside every task**. Each
project
has a progress dashboard that shows how far along it is.

## 💡 What It Does

You create a project, add tasks to it, break each task into small checklist items, and tick them off. The app counts the
progress for you.

## 👀 Screenshots

### Projects overview

Project cards with the completion percentage, the tasks counter, the checklist counter and the name search.

![Projects overview](docs/01-projects-overview.png)

### Project details and progress dashboard

Progress ring, total and completed tasks, checklist progress, the **All / Completed / Not completed** switcher and the
task filters.

![Project details](docs/02-project-details.png)

### Tasks filtered by status

The global task list with the filter state stored in the query string (`/Tasks?...&isCompleted=true`).

![Task filter](docs/03-task-filter.png)

## 🚀 Getting Started

### Requirements

- [Docker](https://docs.docker.com/get-docker/) with Docker Compose. This is enough to run everything.
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0). Only needed if you want to run the app from the
  command line or an IDE instead of a container.
- Port `1433` (SQL Server) and `8080` (web app) must be free.

### 1. Clone the repository

```bash
git clone https://github.com/sxardas/infigo-internship-task.git
cd infigo-internship-task
```

### 2. Create the `.env` file

Copy `.env.example` to `.env`:

```bash
cp .env.example .env
```

| Variable            | Value                                                        |
|:--------------------|:-------------------------------------------------------------|
| `DATABASE_USERNAME` | SQL Server login. Keep `sa`.                                 |
| `DATABASE_PASSWORD` | Password of the `sa` user. SQL Server wants a **strong** one |

### 3. Start the app

Run the stack with Docker Compose:

```bash
docker compose up -d --build
```
## 📋 Assignment Checklist

| #     | Task                                            | Status |
|:------|:------------------------------------------------|:------:|
| 1     | Configure database connection                   |   ✅   |
| 2     | Add `ChecklistItem` entity and migration        |   ✅   |
| 3     | Display checklist items in task details         |   ✅   |
| 4     | Add new checklist items from the UI             |   ✅   |
| 5     | Toggle checklist item completion                |   ✅   |
| 6     | Project progress summary (+ checklist progress) |   ✅   |
| Bonus | Task filtering by status via query string       |   ✅   |
