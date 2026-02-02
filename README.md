# 🎓 EduSys – Education Management System

EduSys is a **full-featured Education Management System** built with **ASP.NET MVC**, designed to manage trainees, instructors, departments, courses, and academic results in a secure and scalable way.

> Built with a real-world mindset — authentication, authorization, clean architecture, and a modern responsive UI.

---

## 🚀 Features

### 🔐 Authentication & Authorization

- Email & password authentication using **ASP.NET Identity**
- Role-based access control:
  - Admin
  - Manager
  - Instructor
  - Trainee
  - User
- Protected routes using `[Authorize]`
- Secure password hashing
- Anti-forgery tokens enabled
- No access without registration

---

### 🧑‍🏫 Academic System

- Manage:
  - Trainees
  - Instructors
  - Departments
  - Courses
  - Course Results
- Instructors can **assign grades/results** to trainees
- **Grade modification is restricted**:
  - Only **Manager** or **Admin** can update existing grades
- Strong relational mapping between entities

---

### 🛠️ CRUD Operations

- Full **Create / Read / Update / Delete** for all models
- Implemented using:
  - MVC Controllers
  - Repository Pattern
  - ViewModels
- CRUD actions handled via **Bootstrap Modals**
- Toast notifications & alerts for better UX

---

### 🧪 Validation & Security

- Custom **server-side validation** using DataAnnotations
- Model-level validation attributes
- Role-based authorization on sensitive operations

---

### 📊 Admin Dashboard

- Dedicated Admin dashboard
- Centralized system control
- Role-based visibility of actions and pages

---

### 🎨 UI / UX

- Modern UI built with **Bootstrap**
- Fully responsive design:
  - 📱 Mobile
  - 📟 Tablet
  - 💻 Desktop
- Clean layout and smooth user interactions

---

## 🧠 Architecture

- ASP.NET MVC (Clean MVC)
- Repository Pattern
- ViewModels for separation of concerns
- Entity Framework with **SQLLite**
- Database migrations enabled
- Seeded roles and initial data

---

## 🧰 Tech Stack

- ASP.NET MVC
- Entity Framework
- SQLLite
- ASP.NET Identity
- Bootstrap
- Razor Views

---

## 📸 Screenshots

![Home Page](MVC_Krestine/wwwroot/screenshots/home.png)
![Admin Dashboard](MVC_Krestine/wwwroot/screenshots/admin-dashboard.png)
![Courses](MVC_Krestine/wwwroot/screenshots/Courses.png)
![Trainee](MVC_Krestine/wwwroot/screenshots/trainee-profile.png)
![Trainees](MVC_Krestine/wwwroot/screenshots/trainees.png)
![Edit and Add Forms](MVC_Krestine/wwwroot/screenshots/Edit.png)
