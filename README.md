# School Management System

A RESTful Web API for managing a school: users and roles, students and teachers, academic years and terms, enrollment with document verification, fees, installments and payments.

Built with **ASP.NET Core (.NET 8)**, **Entity Framework Core** and **SQL Server**, using a layered architecture. A web front end is planned.

> This is a personal learning and portfolio project, built step by step.

---

## Table of contents

- [Features](#features)
- [Tech stack](#tech-stack)
- [Architecture](#architecture)
- [Business rules](#business-rules)
- [Getting started](#getting-started)
- [Configuration](#configuration)
- [API overview](#api-overview)
- [Security](#security)
- [Project status and roadmap](#project-status-and-roadmap)
- [Known limitations](#known-limitations)

---

## Features

**Implemented**

- Authentication with JWT, roles (Admin, Teacher, Student), forced password change on first login
- User accounts, linked to students and teachers
- Teachers, students, stages, classes and sections
- Academic years and academic terms (with overlap and uniqueness validation)
- Document types and per-stage registration document requirements
- Enrollment workflow (`Pending` -> `Completed`)
- Student document upload and review (verify / reject)
- Fee structures per class and academic year
- Automatic fee and installment generation when an enrollment is created
- Payments against installments, with automatic installment status and enrollment completion
- Activity log written by database triggers (the acting user is passed through `SESSION_CONTEXT`)

**Planned**

- Courses, course offerings and teacher assignments
- Weekly schedule
- Attendance
- Exams, exam schedules and results
- Notifications
- Web front end

---

## Tech stack

| Area | Technology |
|---|---|
| Runtime | .NET 8 |
| API | ASP.NET Core Web API (controllers) |
| Data access | Entity Framework Core (SQL Server), database-first scaffolding |
| Database | SQL Server (Express), 33 tables |
| Authentication | JWT Bearer |
| Password hashing | PBKDF2 |
| API docs | Swagger (Swashbuckle) |

---

## Architecture

The solution is split into three projects. Each layer depends only on the one below it.

```
SchoolManagementAPI        Controllers, middleware, JWT setup, Swagger, DI registration
        |
        v
SchoolManagement.BL        Services, DTOs, enums, business rules, AppException
        |
        v
SchoolManagement.DAL       DbContext (SchoolDbContext) and scaffolded entities
        |
        v
SQL Server
```

Conventions used across the code base:

- **Thin controllers.** Controllers only receive the request, call a service and return the result. They contain no business logic and no `try/catch`.
- **Services throw `AppException`** (`NotFound`, `Conflict`, `BadRequest`). A global exception handler converts them to RFC 7807 `ProblemDetails` responses with the right status code.
- **DTOs everywhere.** Entities are never returned from the API. DTOs expose `Projection` expressions so that queries select only the needed columns.
- **The BL layer is independent of HTTP.** File uploads reach the services as plain `Stream` objects; `IFormFile` stays in the API project.
- **Enums use an `en` prefix** (for example `enStudentDocumentStatus`).
- **All timestamps are stored in UTC.**
- **The current user** comes from `ICurrentUser`, and is used for `CreatedByUserId` and similar audit columns.

---

## Business rules

### Enrollment

1. An enrollment starts as `Pending`.
2. It becomes `Completed` automatically when **both** conditions are true:
   - all required registration documents of the student's stage are `Verified`
   - the **first installment** of the enrollment's fee is fully paid
3. The completion check runs whenever a document is verified and whenever a payment is registered, so the order of the two steps does not matter.
4. A student cannot have two non-cancelled enrollments in the same academic year.

### Documents

- Required documents are defined per stage (`RegistrationDocumentRequirements`).
- Allowed types: PDF, PNG, JPG/JPEG, maximum 5 MB.
- The file content is checked against its extension (file signature check), not only the extension.
- Files are stored outside the project folder under a random GUID name.
- A verified document cannot be replaced. A rejection requires a reason.
- Uploading a replacement for a rejected document resets its review data.

### Fees and installments

- A `FeeStructure` defines the total amount and the number of installments for one class in one academic year (unique per class and year).
- When an enrollment is created, a `Fee` and all its installments are created in the same save operation. If no fee structure exists for the section's class and academic year, the enrollment is not created.
- The fee copies the total amount from the structure, so later changes to the structure do not affect existing enrollments.
- The total is split in cents; the rounding remainder goes to the last installment, so the installments always add up exactly to the total.
- Due dates are monthly, starting from the registration date.

### Payments

- A payment belongs to exactly one installment.
- Payments are **append-only**: there is no update or delete.
- A payment cannot exceed the remaining amount of its installment, and amounts are limited to two decimal places.
- Payments are not accepted for inactive fees or cancelled enrollments.
- Registering a payment runs in a single **serializable transaction**: it adds the payment, updates the installment status (`Unpaid` / `PartiallyPaid` / `Paid`) and re-checks enrollment completion.

---

## Getting started

### Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download)
- SQL Server or SQL Server Express
- A tool to run SQL scripts (SSMS, Azure Data Studio, or `sqlcmd`)

### 1. Create the database

Run the database script to create `SchoolManagementDB`, then run the patch scripts in order.

<!-- TODO: add the real script paths, for example: database/01_schema.sql, database/02_fix_1_3_4.sql -->

### 2. Configure the application

Set the connection string in `SchoolManagementAPI/appsettings.json`, then store secrets with user-secrets (do not commit them):

```bash
cd SchoolManagementAPI
dotnet user-secrets set "Jwt:Key" "<a random string of at least 32 bytes>"
dotnet user-secrets set "Seed:AdminPassword" "<initial admin password>"
```

See [Configuration](#configuration) for all settings.

### 3. Run

```bash
dotnet run --project SchoolManagementAPI
```

In the Development environment, Swagger UI is available at `/swagger`.

### 4. First login

If the database has no users and `Seed:AdminPassword` is set, the app creates an `admin` user with the `Admin` role on startup. That account must change its password on first login (`/api/auth/change-password`); every other endpoint returns 403 until it does.

---

## Configuration

| Key | Purpose | Where to keep it |
|---|---|---|
| `ConnectionStrings:DefaultConnection` | SQL Server connection string | `appsettings.json` / user-secrets |
| `Jwt:Issuer`, `Jwt:Audience` | Token issuer and audience | `appsettings.json` |
| `Jwt:Key` | Token signing key (at least 32 bytes) | **user-secrets / environment variable** |
| `Cors:Origins` | Allowed front-end origins (array) | `appsettings.json` |
| `DocumentStorage:RootPath` | Folder for uploaded documents | `appsettings.json` (a path **outside** the repository) |
| `Seed:AdminPassword` | Creates the first admin when there are no users | **user-secrets / environment variable** |

The application refuses to start if `Jwt` or `DocumentStorage` settings are missing or invalid.

---

## API overview

Every endpoint requires authentication unless stated otherwise (a fallback authorization policy is applied). Most management endpoints are restricted to the `Admin` role. The full, up-to-date list is in Swagger.

| Area | Example endpoints |
|---|---|
| Auth | `POST /api/auth/login`, `POST /api/auth/change-password` |
| Teachers | `GET /api/teachers`, `GET /api/teachers/{id}`, `POST`, `PUT`, `DELETE` |
| Enrollments | `POST /api/enrollments`, `GET /api/enrollments/{id}`, `GET /api/enrollments/{id}/readiness` |
| Enrollment documents | `GET /api/enrollments/{id}/documents/...` (required / uploaded / checklist) |
| Student documents | `GET`, `POST /api/students/{studentId}/documents`, `PUT .../{documentId}/review`, `GET .../{documentId}/file` |
| Fee structures | `GET`, `POST`, `PUT`, `DELETE /api/fee-structures` |
| Fees | `GET /api/enrollments/{enrollmentId}/fee` (fee with its installments, paid and remaining amounts) |
| Payments | `GET`, `POST /api/installments/{installmentId}/payments` |

Errors are returned as `ProblemDetails` (`application/problem+json`):

```json
{
  "status": 409,
  "title": "Payment exceeds the remaining amount (250.00)."
}
```

---

## Security

- JWT validation checks issuer, audience, lifetime and signing key, and only accepts HMAC-SHA256.
- On every request the user is re-checked in the database (active flag and role), so deactivating a user or changing their role takes effect immediately, not when the token expires.
- Login is rate limited per IP address.
- Passwords are hashed with PBKDF2; the signing key and the seed password are kept in user-secrets.
- Users flagged `MustChangePassword` are blocked from all endpoints except the change-password endpoint.
- Uploaded files are validated by size, extension and file signature, stored under random names, and served only through an authorized endpoint.
- The activity log is written by database triggers, so it cannot be skipped by application code.

---

## Project status and roadmap

- [x] Roles, authentication, user accounts
- [x] Students, teachers, stages, classes, sections
- [x] Academic years and terms
- [x] Enrollment and document verification
- [x] Fee structures, fees, installments, payments
- [ ] Courses, course offerings, teacher assignments
- [ ] Weekly schedule
- [ ] Attendance
- [ ] Exams and results
- [ ] Notifications
- [ ] Resource ownership (students and teachers see only their own data)
- [ ] Automated tests
- [ ] Web front end

---

## Known limitations

- **Student documents are linked to the student, not to a specific enrollment.** A new enrollment for the same student reuses documents from earlier enrollments. Planned fix: link documents to the enrollment, or split document types into permanent and per-year.
- Payments can only be added; a reversal or refund workflow does not exist yet.
- Only the `Admin` role is authorized on most endpoints so far.
