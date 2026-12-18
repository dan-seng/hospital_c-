# HospitalMS Database Schema & Relationships

**HospitalMS** uses **SQLite** (`hospital.db`) managed by **Entity Framework Core 11** (`AppDbContext` in [Data/AppDbContext.cs](file:///home/dan-seng/Tutorial/Hospital_MS/Data/AppDbContext.cs)).

## 1. Entity-Relationship Diagram

```mermaid
erDiagram
    Departments ||--o{ Doctors : "has"
    Departments ||--o{ Users : "assigned"
    Patients ||--o{ Appointments : "books"
    Doctors ||--o{ Appointments : "attends"
    Patients ||--o{ Admissions : "admitted"
    Doctors ||--o{ Admissions : "supervises"
    Patients ||--o{ LabTests : "tested"
    Doctors ||--o{ LabTests : "orders"
    Patients ||--o{ Payments : "billed"
    Admissions ||--o{ Payments : "generates"

    Departments {
        int Id PK
        string Name "Required, max 100"
        string Description "Nullable, max 255"
        string Location "Nullable, max 100"
    }

    Users {
        int Id PK
        string Username "Required, max 50"
        string PasswordHash "Required"
        string FullName "max 100"
        string Role "max 30 (default Staff)"
        int DepartmentId FK "Nullable"
    }

    Doctors {
        int Id PK
        string FullName "Required, max 100"
        string Specialization "Required, max 100"
        string Phone "Required, max 30"
        string Email "Nullable, max 100"
        int DepartmentId FK "Required"
    }

    Patients {
        int Id PK
        string FullName "Required, max 100"
        datetime DateOfBirth "Required"
        string Gender "Required, max 20"
        string Phone "Required, max 30"
        string Email "Nullable, max 100"
        string Address "Nullable, max 255"
        string BloodGroup "Nullable, max 10"
        datetime CreatedAt "Default UtcNow"
    }

    Appointments {
        int Id PK
        int PatientId FK "Required"
        int DoctorId FK "Required"
        datetime AppointmentDate "Required"
        string Status "Required, max 20"
        string Reason "Nullable, max 255"
    }

    Admissions {
        int Id PK
        int PatientId FK "Required"
        int DoctorId FK "Nullable"
        datetime AdmissionDate "Required"
        datetime DischargeDate "Nullable"
        string WardRoom "Required, max 50"
        string Diagnosis "Nullable, max 255"
        string Status "Required, max 20"
    }

    LabTests {
        int Id PK
        int PatientId FK "Required"
        int RequestedByDoctorId FK "Nullable"
        string TestName "Required, max 120"
        string Category "Required, max 50"
        string Status "Required, max 20"
        string ResultSummary "Nullable, max 500"
        string Notes "Nullable, max 500"
        datetime RequestedAt "Default Today"
        datetime CompletedAt "Nullable"
    }

    Payments {
        int Id PK
        int PatientId FK "Required"
        int AdmissionId FK "Nullable"
        string ServiceDescription "Required, max 200"
        decimal TotalAmount "Required, decimal(18,2)"
        decimal AmountPaid "Required, decimal(18,2)"
        datetime PaymentDate "Required"
    }
```

## 2. Relationships & Delete Behaviors

Configured in `AppDbContext.OnModelCreating`:

| Parent Entity | Child Entity | Foreign Key | Cardinality | On Delete Behavior |
| :--- | :--- | :--- | :--- | :--- |
| `Department` | `Doctor` | `Doctors.DepartmentId` | One-to-Many (Required) | `Restrict` (prevents deleting a department with doctors) |
| `Department` | `User` | `Users.DepartmentId` | One-to-Many (Optional) | `SetNull` (unassigns user if department is deleted) |
| `Patient` | `Appointment` | `Appointments.PatientId` | One-to-Many (Required) | `Restrict` |
| `Doctor` | `Appointment` | `Appointments.DoctorId` | One-to-Many (Required) | `Restrict` |
| `Patient` | `Admission` | `Admissions.PatientId` | One-to-Many (Required) | `Restrict` |
| `Doctor` | `Admission` | `Admissions.DoctorId` | One-to-Many (Optional) | `SetNull` |
| `Patient` | `LabTest` | `LabTests.PatientId` | One-to-Many (Required) | `Restrict` |
| `Doctor` | `LabTest` | `LabTests.RequestedByDoctorId` | One-to-Many (Optional) | `SetNull` |
| `Patient` | `Payment` | `Payments.PatientId` | One-to-Many (Required) | `Restrict` |
| `Admission` | `Payment` | `Payments.AdmissionId` | One-to-Many (Optional) | `SetNull` |

## 3. Computed (NotMapped) Fields

- **`Payment.Balance`**: `Math.Max(0, TotalAmount - AmountPaid)`
- **`Payment.Status`**: `"Unpaid"` (`AmountPaid <= 0`), `"Paid"` (`AmountPaid >= TotalAmount`), or `"Partial"`

## 4. Migrations

1. `20261202083231_InitialCreate` — Creates `Users` and `Departments`.
2. `20261202135626_AddHospitalModules` — Creates `Doctors`, `Patients`, `Admissions`, `Appointments`, and `Payments`.
3. `20261218080800_AddUserDepartment` — Adds `Users.DepartmentId` and index `IX_Users_DepartmentId`.
4. `20261218083200_AddLabTests` — Creates `LabTests` with indexes on `PatientId` and `RequestedByDoctorId`.
