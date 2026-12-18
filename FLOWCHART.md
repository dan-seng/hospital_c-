# HospitalMS Application Flowchart

This document illustrates the authentication flow, role-based access control (RBAC) routing, and core clinical, laboratory, and billing workflows in **HospitalMS**.

## 1. Authentication & Role-Based Workspace Routing

```mermaid
flowchart TD
    Start(["User visits HospitalMS"]) --> AuthCheck{"Authenticated cookie?"}
    AuthCheck -- "No" --> LoginPage["Redirect to /Login"]
    LoginPage --> SubmitCreds["Submit Username & Password"]
    SubmitCreds --> VerifyHash{"Valid PasswordHasher check?"}
    VerifyHash -- "No" --> LoginError["Show invalid credentials error"]
    LoginError --> LoginPage
    VerifyHash -- "Yes" --> IssueClaims["Issue Cookie Claims: Name, Role, DepartmentId, DepartmentName"]
    IssueClaims --> Dashboard["Navigate to /Index"]
    AuthCheck -- "Yes" --> Dashboard

    Dashboard --> RoleBranch{"Check User Role"}
    RoleBranch -- "Admin" --> AdminDash["Admin Dashboard: Hospital-wide KPIs, Charts & All Modules"]
    RoleBranch -- "Lab Supervisor" --> LabDash["Lab Workspace: Pending/Active Tests, Blood Groups & Lab Queue"]
    RoleBranch -- "Department Head / Doctor / Nurse / Staff" --> DeptDash["Department Workspace: Unit Doctors, Visits & Admissions"]
```

## 2. RBAC Authorization Gate

```mermaid
flowchart LR
    Req["Incoming Page Request"] --> Policy{"Check Razor Pages Policy"}
    Policy -- "/Users, /Departments/Create|Edit, /Doctors/Create|Edit" --> IsAdmin{"Role == Admin?"}
    IsAdmin -- "Yes" --> Allow["Render Page"]
    IsAdmin -- "No" --> Deny["403 -> /AccessDenied"]

    Policy -- "/Appointments, /Admissions" --> IsClinical{"Role in Admin, Dept Head, Doctor, Nurse, Staff?"}
    IsClinical -- "Yes" --> ScopeDept["Scope data by DepartmentId if non-Admin"]
    ScopeDept --> Allow
    IsClinical -- "No" --> Deny

    Policy -- "/LabTests/Edit" --> IsLabProcess{"Role in Admin, Lab Supervisor?"}
    IsLabProcess -- "Yes" --> Allow
    IsLabProcess -- "No" --> Deny

    Policy -- "/Billing" --> IsFinance{"Role in Admin, Dept Head, Staff?"}
    IsFinance -- "Yes" --> Allow
    IsFinance -- "No" --> Deny
```

## 3. Clinical, Laboratory & Billing Workflow

```mermaid
flowchart TD
    Reg["Register Patient (/Patients/Create)"] --> VisitType{"Care Pathway"}

    VisitType -- "Outpatient" --> Appt["Schedule Appointment (/Appointments/Create)"]
    Appt --> ApptStatus{"Appointment Outcome"}
    ApptStatus -- "Completed" --> LabOrder
    ApptStatus -- "Cancelled" --> ApptEnd(["Closed"])

    VisitType -- "Inpatient" --> Admit["Admit Patient to Ward (/Admissions/Create)"]
    Admit --> LabOrder["Order Lab Test (/LabTests/Create)"]
    Admit --> Discharge["Discharge Patient (/Admissions/Index)"]

    LabOrder --> LabPending["Status: Pending"]
    LabPending --> LabProcess["Lab Supervisor Processes Sample (/LabTests/Edit)"]
    LabProcess --> LabInProg["Status: In Progress"]
    LabInProg --> LabDone["Enter ResultSummary & Mark Completed"]

    Discharge --> Billing["Record Charge / Payment (/Billing/Create)"]
    LabDone --> Billing
    Billing --> PayStatus{"AmountPaid vs TotalAmount"}
    PayStatus -- "0" --> Unpaid["Status: Unpaid"]
    PayStatus -- "Partial" --> Partial["Status: Partial"]
    PayStatus -- ">= TotalAmount" --> Paid["Status: Paid"]
```
