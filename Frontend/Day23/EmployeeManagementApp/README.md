# 🏢 Employee Management System (.NET Core MVC + Razor + EF Core)

A clean, modern, beginner-friendly **ASP.NET Core MVC** web application designed to demonstrate the fundamentals of enterprise web development using **Razor programming**, **Entity Framework Core**, **Microsoft SQL Server**, **CRUD & PATCH operations**, **Cookie Authentication & Role-Based Authorization**, and **Global Exception Handling**.

---

## 🎯 Architecture Overview (MVC Pattern)

This project follows the industry-standard **Model-View-Controller (MVC)** design pattern:

```
                  ┌──────────────────────────────┐
                  │          Controller          │
                  │ (EmployeeController.cs, etc.)│
                  └───────▲──────────────┬───────┘
                          │              │
       1. Request Handler │              │ 3. Passes Model Data
                          │              ▼
   ┌──────────────────────┴┐           ┌──────────────────────┐
   │         Model         │           │         View         │
   │ (Employee.cs, User.cs)│           │  (Razor .cshtml UI)  │
   │  & EF Core DbContext  │           └──────────────────────┘
   └───────────────────────┘
```

1. **Model (`/Models`)**: Defines the data structure, database tables, and validation rules using C# Data Annotations (`[Required]`, `[Range]`, `[EmailAddress]`).
2. **View (`/Views`)**: Dynamic HTML pages rendered on the server using the **Razor Engine (`.cshtml`)** with Bootstrap 5 styling and vanilla JavaScript.
3. **Controller (`/Controllers`)**: Intercepts HTTP requests, queries the database via EF Core, executes business logic, and returns Views or JSON responses.

---

## 🚀 Key Features Implemented

### 1. 📋 Full CRUD Operations
- **C - Create**: Register new employees with client-side & server-side validation (`/Employee/Create`).
- **R - Read**: Comprehensive dashboard with KPI summary metric cards (Total, Active, On Leave, Inactive, Payroll) and detailed profile view (`/Employee/Details/1`).
- **U - Update**: Full edit form to modify all employee properties (`/Employee/Edit/1`).
- **D - Delete**: Safely remove an employee with a confirmation modal (Restricted to **Admin** role).

### 2. ⚡ PATCH-Level Operation (Partial Update)
- **Difference between PUT and PATCH**:
  - `PUT`: Replaces the *entire* resource. Requires re-submitting every field (Name, Email, Mobile, Age, etc.).
  - `PATCH`: Modifies *only specific requested fields* (e.g. updating Department, Designation, Salary, or Status) without touching or re-validating the remaining properties.
- **Implementation**:
  - In `EmployeeController.cs`: `[HttpPatch("Employee/Patch")]` consumes `PatchEmployeeDto`.
  - In `Index.cshtml`: Clicking the **"Patch"** button opens a slick Bootstrap modal. JavaScript sends an asynchronous `fetch()` request with method `PATCH` and JSON payload.
  - The table row is updated in real time without a full page reload!

### 3. 🔐 Authentication & Role-Based Authorization
- **Cookie Authentication** (`Microsoft.AspNetCore.Authentication.Cookies`):
  - Lightweight, transparent, and easy to understand without third-party bloat.
  - Generates secure encrypted HTTP-only session cookies upon login (`AccountController.cs`).
- **Role-Based Authorization**:
  - `[Authorize]`: Protects the entire `EmployeeController` so unauthenticated visitors are automatically redirected to `/Account/Login`.
  - `[Authorize(Roles = "Admin")]`: Restricts critical operations (such as permanently deleting records) exclusively to Administrators.
  - Non-admin users attempting forbidden operations receive a custom **403 Access Denied** page (`/Account/AccessDenied`).

### 4. 🛡️ Exception Handling
- **Global Middleware**: Configured in `Program.cs` via `app.UseExceptionHandler("/Home/Error")` and `app.UseStatusCodePagesWithReExecute("/Home/Error", "?statusCode={0}")`.
- **Friendly Error View**: Captures unhandled errors using `IExceptionHandlerPathFeature`, logs them via `ILogger`, and presents a clean error page with diagnostic request IDs instead of raw server crashes.
- **Controller-level Try-Catch**: Wraps database transactions and provides feedback to users via `TempData["ErrorMessage"]`.
- **Test Endpoint**: Visit `/Home/SimulateError` to test and see exception handling in action!

### 5. 🗄️ ORM & Database: EF Core + SQL Server
- Built with **Entity Framework Core** (`Microsoft.EntityFrameworkCore.SqlServer`).
- Database name: `EmployeeManagementDb` hosted on local SQL Server.
- Automatic database creation and demo data seeding via `DbInitializer.cs` on startup.

---

## 👥 Pre-Seeded Demo User Accounts

| Role | Email | Password | Permissions |
| :--- | :--- | :--- | :--- |
| **Administrator** | `admin@company.com` | `Admin@123` | Full Access (View, Create, Edit, **Patch**, **Delete**) |
| **Standard User** | `user@company.com` | `User@123` | Read, Create, Edit, Quick Patch (Cannot Delete) |

---

## 🏃 How to Run the Application

1. Make sure **Microsoft SQL Server** (or SQLEXPRESS / LocalDB) is running.
2. Open terminal in the project directory:
   ```bash
   cd EmployeeManagementApp
   ```
3. Run the application:
   ```bash
   dotnet run
   ```
4. Open your browser and navigate to the printed URL (e.g., `http://localhost:5000` or `https://localhost:5001`).
5. Click **"Sign In"** and use the pre-filled demo credentials or click **"Auto Fill"** to test!
