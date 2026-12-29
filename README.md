# YourStudentSpace

**YourStudentSpace** is a cross-platform **.NET MAUI Blazor Hybrid** application (targeting `.NET 11` on Windows, Android, iOS, and Mac Catalyst) designed to help a teacher modernize student assessment and grade management in one calm, secure desktop workspace.

---

## Project Scenario

A teacher wants to replace manual tracking with a secure, feature-rich desktop application that can:

- Create, update, and delete student academic records (student details, subjects, assessments, marks, and grades).
- Organize students into academic programmes, semesters, or classes.
- Record marks across weighted assessment components (coursework, practical exam, group coursework, and unseen exam).
- Automatically calculate total marks, percentage, grade, and grade point using configurable grading criteria.
- Validate marks against maximum marks and prevent invalid or duplicate assessment records.
- Navigate records through a student list, subject-wise view, and semester-wise view with search and filtering.
- Provide an analytics dashboard (class average, highest/lowest marks, grade distribution, pass/fail stats, subject performance, trends, and students requiring academic support).
- Protect access with password or PIN authentication and export student grade reports as PDF.
- Store all academic data locally in an **SQLite** database, with light/dark theme customization.

---

## What Is Developed So Far

### UI, Navigation & Theme
- **Welcome Screen (`/`)** — Time-of-day greeting with animated waves, light/dark theme toggle, and transition into Login (`Components/Pages/Welcome.razor`).
- **Authentication Screen (`/auth`)** — Login card with back navigation, error feedback, and theme toggle, backed by an in-memory prototype `AuthService` (`Services/AuthService.cs`).
- **Home Page (`/home`)** — Personalized hero greeting for the signed-in user with a compact, centered layout (`Components/Pages/Home.razor`).
- **Floating Navigation Dock** — Expandable bottom-left dock linking to Home, Students, Subjects, Grades, and Dashboard, with stacked Theme Toggle and Logout buttons, a smooth sliding active indicator, and hover tooltip pills above each icon (`Components/Shared/FloatingDock.razor`, `wwwroot/dockMagnet.js`).
- **Light & Dark Theme System** — Persisted with `Preferences.Default` (`Services/ThemeService.cs`), featuring drifting night clouds in dark mode and taller daytime clouds with flying birds in light mode (`Components/Layout/MainLayout.razor`).
- **Branding** — App title updated to **YourStudentSpace** in `App.xaml.cs`, `Coursework.csproj`, and `wwwroot/index.html`.

### Student Management (`/students`)
- **CRUD & Status Management** — Add, edit, activate/deactivate, and delete students from a compact table view with themed pop-up modals (`Components/Pages/Students.razor`).
- **Validation** — Enforces required fields (`ID`, `First Name`, `Last Name`), duplicate ID checks, **exactly 10-digit numeric phone numbers**, and **emails containing `@`** (`Services/StudentService.cs`).
- **Local Persistence (Temporary)** — Persists the `List<StudentRecord>` as JSON (`students.json`) inside `FileSystem.AppDataDirectory` so records survive app restarts.

### Global Search & Filter
- **Live Search Bar** — Accessible from any page, themed for both light and dark mode, searching across student ID, first/last/full name, phone number, and email (`Components/Shared/FloatingSearch.razor`).
- **Direct Row Jump** — Selecting a result (or pressing `Enter` for the first match) navigates to `/students?highlight=<id>`, scrolls directly to that row, and highlights it (`wwwroot/searchVisibility.js`).
- **Filter Popup** — Clicking **Filter** opens a right-side checklist popup with an **Active status** filter.

### Partial / Placeholder
- **Dashboard (`/dashboard`)** — Compact centered layout with header, Overview section, and stat cards (`Subjects`, `Students`, `Grades`), currently displaying placeholder `0` values (`Components/Pages/Dashboard.razor`).

---

## Roadmap (Remaining Work)

| Area | Status | Next Steps |
| :--- | :--- | :--- |
| **SQLite Database** | Not started | Replace `students.json` and in-memory `AuthService` with local SQLite storage and hashed credentials/PIN. |
| **Programmes / Semesters / Classes** | Not started | Extend student records to group students by programme, semester, or class. |
| **Subjects (`/subjects`)** | Route linked only | Build subject CRUD with per-subject assessment components and weightings. |
| **Assessments & Grades (`/grades`)** | Route linked only | Record marks (coursework, practical, group, unseen exam), validate max marks, prevent duplicates, auto-calculate totals/percentage/grade/GPA, and add configurable grading schemes. |
| **Dashboard Analytics** | Placeholder UI | Wire live counts plus class average, highest/lowest marks, grade distribution, pass/fail stats, subject performance, trends, and students needing support. |
| **Expanded Search & Filtering** | Partial | Add programme search, subject-wise/semester-wise views, filters for semester/subject/grade/performance range, and pagination. |
| **PDF Report Export** | Not started | Generate and export formatted student grade reports as PDF. |

---

## Tech Stack

- **Framework:** .NET 11, .NET MAUI Blazor Hybrid
- **UI:** Razor components, scoped CSS with light/dark CSS custom properties, lightweight JS interop (`searchVisibility.js`, `dockMagnet.js`)
- **Current Storage:** `System.Text.Json` (`students.json`) + MAUI `Preferences` (theme) — planned migration to **SQLite**
