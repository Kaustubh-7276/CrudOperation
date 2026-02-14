# CrudOperation – Financial Records Management System

A modern ASP.NET MVC web application to manage financial entries, users, audit logs, and business insights through interactive dashboards.

---

## 🚀 Features

- 🔐 User Authentication (Login, Register, Forgot/Reset Password)
- 📒 Entries Management (Create, Edit, Delete)
- 📊 Dashboard
  - Account-wise Credit/Debit comparison
  - Monthly trend (Credit vs Debit)
  - Credit vs Debit ratio (Pie chart)
  - Date range filtering
  - CSV export
- 📝 Audit Logs (Auto capture on Edit/Delete)
- 👤 User Management (Admin only)
- 🔁 Auto-refresh Dashboard
- 🎨 Modern UI (Bootstrap + Chart.js)
- 🔐 Role-based UI (Admin-only sections)

---

## 🧱 Tech Stack

- ASP.NET MVC 5 (.NET Framework 4.8)
- Entity Framework 6
- SQL Server Express
- Bootstrap
- Chart.js (Offline)
- Forms Authentication

---

## 🗂 Project Structure

CrudOperation/
│
├── Controllers/
│ ├── AccountController.cs
│ ├── EntriesController.cs
│ ├── DashboardController.cs
│ ├── AuditController.cs
│ └── UsersController.cs
│
├── Models/
│ ├── User.cs
│ ├── Entry.cs
│ └── AuditLog.cs
│
├── Data/
│ └── AppDbContext.cs
│
├── Helpers/
│ ├── PasswordHelper.cs
│ └── AuthHelper.cs
│
├── Views/
│ ├── Account/
│ ├── Entries/
│ ├── Dashboard/
│ ├── Audit/
│ ├── Users/
│ └── Shared/_Layout.cshtml
│
├── Scripts/
│ └── chart.min.js (offline Chart.js)
│
├── DB/
│ └── DBFile.sql (Database creation script)
│
└── Web.config

## 🗄 Database Setup

1. Open SQL Server Management Studio (SSMS)
2. Create a database (e.g. `CrudOperationDb`)
3. Execute:

DB/DBFile.sql


4. Update connection string in `Web.config`:

```xml
<connectionStrings>
  <add name="DefaultConnection"
       connectionString="Data Source=.\SQLEXPRESS;Initial Catalog=CrudOperationDb;Integrated Security=True;Encrypt=True;TrustServerCertificate=True;MultipleActiveResultSets=True;"
       providerName="System.Data.SqlClient" />
</connectionStrings>

🔑 Default Admin Setup

After DB creation:

UPDATE Users SET Role = 'Admin' WHERE Username = 'admin';

▶ Run the App

Open solution in Visual Studio

Restore NuGet packages

Build & Run

Navigate to:
http://localhost:xxxx/Account/Login

📌 Notes

Charts are loaded from /Scripts/chart.min.js (offline)

Only Admin can access Users section

Logged-in user cannot delete their own account


---

## 📄 2️⃣ Project Report (Examiner-Friendly)

> Create: **`Project-Report.md`** (or PDF if required)

```md
# Project Report – CrudOperation

## 1. Objective
The objective of this project is to develop a web-based financial records management system that allows users to manage credit/debit entries, visualize business data through dashboards, maintain audit logs, and manage users with role-based access.

---

## 2. System Overview
The application is built using ASP.NET MVC with SQL Server as backend storage. It follows MVC architecture with separation of concerns across Controllers, Models, Views, and Data access layers.

---

## 3. Functional Modules

### 3.1 Authentication Module
- Login
- Register
- Forgot Password
- Reset Password
- Forms Authentication

### 3.2 Entries Management
- Create financial entries (Account, Narration, Currency, Credit, Debit)
- Edit existing entries
- Delete entries
- List entries with timestamps

### 3.3 Dashboard
- Account-wise Credit vs Debit bar chart
- Monthly Credit vs Debit trend line chart
- Credit vs Debit ratio pie chart
- Filter by date range
- Auto refresh
- Export dashboard data to CSV

### 3.4 Audit Logs
- Automatically captures Edit/Delete actions on Entries
- Stores old value and new value
- Filter by entity, date range, field name
- Export logs to CSV

### 3.5 User Management (Admin Only)
- Create users
- Edit users
- Delete users
- Prevent self-deletion
- Role-based visibility

---

## 4. Architecture

- Controllers handle HTTP requests
- Entity Framework manages DB operations
- Razor Views render UI
- Helpers handle hashing and role parsing
- Web.config enforces authentication and HTTP hardening

---

## 5. UI Design

- Responsive Bootstrap layout
- Modern Home page with feature cards
- Login/Register forms with centered layout
- Navigation bar with role-based links

---

## 6. Conclusion

The application demonstrates full-stack development with backend CRUD operations, authentication, role-based access control, dashboards, and a clean user interface. It is suitable as a sample enterprise CRUD application.

---

## 🗂 Project Structure
