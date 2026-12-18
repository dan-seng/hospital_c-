using HospitalMS.Models;
using Microsoft.AspNetCore.Identity;

namespace HospitalMS.Data;

public static class DbInitializer
{
    public static void Seed(AppDbContext db)
    {
        var hasher = new PasswordHasher<User>();
        EnsureUser(db, hasher, "admin", "admin123", "System Admin", AppRoles.Admin, null);

        NormalizeLegacyRoles(db);
        UpdateLegacySampleData(db);

        if (!db.Departments.Any())
        {
            var departments = new List<Department>
            {
                new() { Name = "Pediatrics", Description = "Child and infant medical care", Location = "Block A, Ground Floor" },
                new() { Name = "Internal Medicine", Description = "Adult general medicine and chronic care", Location = "Block A, 2nd Floor" },
                new() { Name = "Surgery", Description = "General and specialized surgical procedures", Location = "Block B, 3rd Floor" },
                new() { Name = "Obstetrics & Gynecology", Description = "Maternal care, delivery, and women's health", Location = "Block C, 1st Floor" },
                new() { Name = "Laboratory & Diagnostics", Description = "Clinical pathology, blood work, and imaging", Location = "Block D, Ground Floor" }
            };
            db.Departments.AddRange(departments);
            db.SaveChanges();
        }

        SeedDepartmentUsers(db, hasher);

        if (!db.Doctors.Any())
        {
            var pediatrics = db.Departments.First(d => d.Name == "Pediatrics");
            var internalMed = db.Departments.First(d => d.Name == "Internal Medicine");
            var surgery = db.Departments.First(d => d.Name == "Surgery");
            var obgyn = db.Departments.First(d => d.Name == "Obstetrics & Gynecology");

            var doctors = new List<Doctor>
            {
                new() { FullName = "Dr. Selamawit Tadesse", Specialization = "Pediatrician", Phone = "+251 912 345 678", Email = "s.tadesse@hospital.et", DepartmentId = pediatrics.Id },
                new() { FullName = "Dr. Dawit Bekele", Specialization = "General Surgeon", Phone = "+251 911 234 567", Email = "d.bekele@hospital.et", DepartmentId = surgery.Id },
                new() { FullName = "Dr. Yohannes Alemu", Specialization = "Internist", Phone = "+251 913 456 789", Email = "y.alemu@hospital.et", DepartmentId = internalMed.Id },
                new() { FullName = "Dr. Tigist Haile", Specialization = "OB/GYN Specialist", Phone = "+251 914 567 890", Email = "t.haile@hospital.et", DepartmentId = obgyn.Id }
            };
            db.Doctors.AddRange(doctors);
            db.SaveChanges();
        }

        if (!db.Patients.Any())
        {
            var patients = new List<Patient>
            {
                new() { FullName = "Mekonnen Desta", DateOfBirth = new DateTime(1985, 4, 12), Gender = "Male", Phone = "+251 911 450 112", Email = "mekonnen.desta@example.et", Address = "Bole Sub-City, Woreda 03, Addis Ababa", BloodGroup = "O+" },
                new() { FullName = "Meron Girma", DateOfBirth = new DateTime(1992, 9, 23), Gender = "Female", Phone = "+251 922 781 304", Email = "meron.girma@example.et", Address = "Yeka Sub-City, Woreda 08, Addis Ababa", BloodGroup = "A+" },
                new() { FullName = "Bereket Tesfaye", DateOfBirth = new DateTime(2016, 1, 15), Gender = "Male", Phone = "+251 933 612 890", Address = "Kirkos Sub-City, Woreda 05, Addis Ababa", BloodGroup = "B+" },
                new() { FullName = "Hanna Kebede", DateOfBirth = new DateTime(1996, 11, 4), Gender = "Female", Phone = "+251 910 339 421", Email = "hanna.kebede@example.et", Address = "Lideta Sub-City, Woreda 02, Addis Ababa", BloodGroup = "AB+" }
            };
            db.Patients.AddRange(patients);
            db.SaveChanges();
        }

        if (!db.Appointments.Any())
        {
            var mekonnen = db.Patients.First(p => p.FullName == "Mekonnen Desta");
            var meron = db.Patients.First(p => p.FullName == "Meron Girma");
            var bereket = db.Patients.First(p => p.FullName == "Bereket Tesfaye");
            var hanna = db.Patients.First(p => p.FullName == "Hanna Kebede");

            var drDawit = db.Doctors.First(d => d.FullName == "Dr. Dawit Bekele");
            var drYohannes = db.Doctors.First(d => d.FullName == "Dr. Yohannes Alemu");
            var drSelamawit = db.Doctors.First(d => d.FullName == "Dr. Selamawit Tadesse");
            var drTigist = db.Doctors.First(d => d.FullName == "Dr. Tigist Haile");

            db.Appointments.AddRange(
                new Appointment { PatientId = mekonnen.Id, DoctorId = drYohannes.Id, AppointmentDate = DateTime.Today.AddDays(1).AddHours(10), Status = "Scheduled", Reason = "Blood pressure & routine lab checkup" },
                new Appointment { PatientId = meron.Id, DoctorId = drDawit.Id, AppointmentDate = DateTime.Today.AddDays(2).AddHours(14), Status = "Scheduled", Reason = "Post-operative surgical follow-up" },
                new Appointment { PatientId = hanna.Id, DoctorId = drTigist.Id, AppointmentDate = DateTime.Today.AddDays(3).AddHours(9), Status = "Scheduled", Reason = "Antenatal consultation" },
                new Appointment { PatientId = bereket.Id, DoctorId = drSelamawit.Id, AppointmentDate = DateTime.Today.AddDays(-2).AddHours(11), Status = "Completed", Reason = "Pediatric immunization & checkup" }
            );
            db.SaveChanges();
        }

        if (!db.Admissions.Any())
        {
            var mekonnen = db.Patients.First(p => p.FullName == "Mekonnen Desta");
            var meron = db.Patients.First(p => p.FullName == "Meron Girma");
            var drYohannes = db.Doctors.First(d => d.FullName == "Dr. Yohannes Alemu");
            var drDawit = db.Doctors.First(d => d.FullName == "Dr. Dawit Bekele");

            db.Admissions.AddRange(
                new Admission { PatientId = mekonnen.Id, DoctorId = drYohannes.Id, AdmissionDate = DateTime.Today.AddDays(-1), WardRoom = "Medical Ward - Bed 12", Diagnosis = "Observation for hypertension", Status = "Admitted" },
                new Admission { PatientId = meron.Id, DoctorId = drDawit.Id, AdmissionDate = DateTime.Today.AddDays(-7), DischargeDate = DateTime.Today.AddDays(-4), WardRoom = "Surgical Ward - Room 204", Diagnosis = "Appendectomy recovery", Status = "Discharged" }
            );
            db.SaveChanges();
        }

        if (!db.Payments.Any())
        {
            var mekonnen = db.Patients.First(p => p.FullName == "Mekonnen Desta");
            var meron = db.Patients.First(p => p.FullName == "Meron Girma");
            var hanna = db.Patients.First(p => p.FullName == "Hanna Kebede");
            var mekonnenAdmission = db.Admissions.FirstOrDefault(a => a.PatientId == mekonnen.Id);
            var meronAdmission = db.Admissions.FirstOrDefault(a => a.PatientId == meron.Id);

            db.Payments.AddRange(
                new Payment { PatientId = mekonnen.Id, AdmissionId = mekonnenAdmission?.Id, ServiceDescription = "Inpatient Ward Stay & Lab Diagnostics", TotalAmount = 2450.00m, AmountPaid = 1500.00m, PaymentDate = DateTime.Today },
                new Payment { PatientId = meron.Id, AdmissionId = meronAdmission?.Id, ServiceDescription = "Surgical Procedure & Ward Stay", TotalAmount = 6800.00m, AmountPaid = 6800.00m, PaymentDate = DateTime.Today.AddDays(-4) },
                new Payment { PatientId = hanna.Id, AdmissionId = null, ServiceDescription = "Outpatient Consultation & CBC Lab Test", TotalAmount = 950.00m, AmountPaid = 0.00m, PaymentDate = DateTime.Today }
            );
            db.SaveChanges();
        }

        SeedLabTests(db);
        EnsureRoleDemoData(db);
    }


    private static void EnsureRoleDemoData(AppDbContext db)
    {
        // Ensure there is representative data for each role's workspace.
        var patients = db.Patients.ToList();
        Patient EnsurePatient(string name, DateTime dob, string gender, string phone, string? email, string address, string? blood)
        {
            var p = patients.FirstOrDefault(x => x.FullName == name);
            if (p != null) return p;
            p = new Patient { FullName = name, DateOfBirth = dob, Gender = gender, Phone = phone, Email = email, Address = address, BloodGroup = blood, CreatedAt = DateTime.UtcNow };
            db.Patients.Add(p);
            db.SaveChanges();
            patients.Add(p);
            return p;
        }

        var pAlem = EnsurePatient("Alem Hailu", new DateTime(1988, 6, 2), "Male", "+251 911 700 101", "alem.hailu@example.et", "Arada Sub-City, Woreda 01, Addis Ababa", "O+");
        var pSara = EnsurePatient("Sara Mekonnen", new DateTime(1994, 2, 18), "Female", "+251 922 700 202", "sara.mekonnen@example.et", "Bole Sub-City, Woreda 04, Addis Ababa", "A-");
        var pLiya = EnsurePatient("Liya Gebre", new DateTime(2001, 11, 9), "Female", "+251 933 700 303", "liya.gebre@example.et", "Kirkos Sub-City, Woreda 07, Addis Ababa", "B+");
        var pKidus = EnsurePatient("Kidus Asfaw", new DateTime(2018, 5, 25), "Male", "+251 910 700 404", null, "Yeka Sub-City, Woreda 06, Addis Ababa", "AB-");

        var doctors = db.Doctors.ToList();
        Doctor? FindDoctor(string name) => doctors.FirstOrDefault(d => d.FullName == name);
        var drYohannes = FindDoctor("Dr. Yohannes Alemu") ?? doctors.FirstOrDefault();
        var drSelamawit = FindDoctor("Dr. Selamawit Tadesse") ?? doctors.FirstOrDefault();
        var drTigist = FindDoctor("Dr. Tigist Haile") ?? doctors.FirstOrDefault();
        var drDawit = FindDoctor("Dr. Dawit Bekele") ?? doctors.FirstOrDefault();

        // Appointments (gives Doctor/Nurse/Reception/DeptHead workspaces data)
        if (!db.Appointments.Any(a => a.Reason != null && a.Reason.Contains("Seed:")))
        {
            db.Appointments.AddRange(
                new Appointment { PatientId = pAlem.Id, DoctorId = drYohannes?.Id ?? 0, AppointmentDate = DateTime.Today.AddHours(9), Status = "Scheduled", Reason = "Seed: Hypertension follow-up" },
                new Appointment { PatientId = pSara.Id, DoctorId = drYohannes?.Id ?? 0, AppointmentDate = DateTime.Today.AddHours(11).AddMinutes(30), Status = "Scheduled", Reason = "Seed: Diabetes review" },
                new Appointment { PatientId = pLiya.Id, DoctorId = drTigist?.Id ?? drYohannes?.Id ?? 0, AppointmentDate = DateTime.Today.AddDays(1).AddHours(10), Status = "Scheduled", Reason = "Seed: Antenatal check" },
                new Appointment { PatientId = pKidus.Id, DoctorId = drSelamawit?.Id ?? drYohannes?.Id ?? 0, AppointmentDate = DateTime.Today.AddDays(-1).AddHours(13), Status = "Completed", Reason = "Seed: Pediatric fever consult" },
                new Appointment { PatientId = pSara.Id, DoctorId = drDawit?.Id ?? drYohannes?.Id ?? 0, AppointmentDate = DateTime.Today.AddDays(-3).AddHours(15), Status = "Cancelled", Reason = "Seed: Pre-op assessment (rescheduled)" }
            );
            db.SaveChanges();
        }

        // Admissions (Doctor/Nurse/DeptHead)
        if (!db.Admissions.Any(a => a.Diagnosis != null && a.Diagnosis.Contains("Seed:")))
        {
            db.Admissions.AddRange(
                new Admission { PatientId = pAlem.Id, DoctorId = drYohannes?.Id, AdmissionDate = DateTime.Today.AddDays(-2), WardRoom = "Internal Med Ward - Bed 03", Diagnosis = "Seed: Hypertensive urgency observation", Status = "Admitted" },
                new Admission { PatientId = pLiya.Id, DoctorId = drTigist?.Id, AdmissionDate = DateTime.Today.AddDays(-1), WardRoom = "Maternity Ward - Bed 07", Diagnosis = "Seed: Antenatal monitoring", Status = "Admitted" },
                new Admission { PatientId = pKidus.Id, DoctorId = drSelamawit?.Id, AdmissionDate = DateTime.Today.AddDays(-5), DischargeDate = DateTime.Today.AddDays(-2), WardRoom = "Pediatrics Ward - Bed 02", Diagnosis = "Seed: Pneumonia recovery", Status = "Discharged" }
            );
            db.SaveChanges();
        }

        // Billing (Receptionist/Admin)
        if (!db.Payments.Any(p => p.ServiceDescription.Contains("Seed:")))
        {
            var alemAdmission = db.Admissions.FirstOrDefault(a => a.PatientId == pAlem.Id && a.Status == "Admitted");
            var kidusAdmission = db.Admissions.FirstOrDefault(a => a.PatientId == pKidus.Id && a.Status == "Discharged");
            db.Payments.AddRange(
                new Payment { PatientId = pAlem.Id, AdmissionId = alemAdmission?.Id, ServiceDescription = "Seed: Inpatient monitoring & labs", TotalAmount = 3200.00m, AmountPaid = 1200.00m, PaymentDate = DateTime.Today },
                new Payment { PatientId = pSara.Id, AdmissionId = null, ServiceDescription = "Seed: Outpatient consultation", TotalAmount = 500.00m, AmountPaid = 500.00m, PaymentDate = DateTime.Today.AddDays(-1) },
                new Payment { PatientId = pKidus.Id, AdmissionId = kidusAdmission?.Id, ServiceDescription = "Seed: Pediatric admission package", TotalAmount = 4500.00m, AmountPaid = 3000.00m, PaymentDate = DateTime.Today.AddDays(-2) }
            );
            db.SaveChanges();
        }

        // Extra lab tests (Lab Technician/Doctor)
        if (!db.LabTests.Any(t => t.Notes != null && t.Notes.Contains("Seed:")))
        {
            var yohannesId = drYohannes?.Id;
            var selamawitId = drSelamawit?.Id;
            db.LabTests.AddRange(
                new LabTest { PatientId = pAlem.Id, RequestedByDoctorId = yohannesId, TestName = "Basic Metabolic Panel", Category = "Biochemistry", Status = "Pending", Notes = "Seed: Admission baseline labs", RequestedAt = DateTime.Today },
                new LabTest { PatientId = pSara.Id, RequestedByDoctorId = yohannesId, TestName = "HbA1c", Category = "Biochemistry", Status = "In Progress", Notes = "Seed: Diabetes monitoring", RequestedAt = DateTime.Today.AddDays(-1) },
                new LabTest { PatientId = pKidus.Id, RequestedByDoctorId = selamawitId, TestName = "Chest X-Ray", Category = "Imaging", Status = "Completed", ResultSummary = "Seed: No acute infiltrate; resolved", Notes = "Seed: Post-treatment check", RequestedAt = DateTime.Today.AddDays(-3), CompletedAt = DateTime.Today.AddDays(-2) }
            );
            db.SaveChanges();
        }
    }
    private static void SeedLabTests(AppDbContext db)
    {
        if (db.LabTests.Any()) return;

        var patients = db.Patients.OrderBy(p => p.Id).ToList();
        if (!patients.Any()) return;

        var doctors = db.Doctors.OrderBy(d => d.Id).ToList();
        var doc1 = doctors.ElementAtOrDefault(0)?.Id;
        var doc2 = doctors.ElementAtOrDefault(1)?.Id ?? doc1;
        var doc3 = doctors.ElementAtOrDefault(2)?.Id ?? doc1;

        var p1 = patients[0].Id;
        var p2 = patients.ElementAtOrDefault(1)?.Id ?? p1;
        var p3 = patients.ElementAtOrDefault(2)?.Id ?? p1;
        var p4 = patients.ElementAtOrDefault(3)?.Id ?? p2;

        db.LabTests.AddRange(
            new LabTest
            {
                PatientId = p1,
                RequestedByDoctorId = doc3,
                TestName = "Lipid Panel & Fasting Glucose",
                Category = "Biochemistry",
                Status = "Pending",
                Notes = "Fasting sample requested for hypertension follow-up",
                RequestedAt = DateTime.Today
            },
            new LabTest
            {
                PatientId = p2,
                RequestedByDoctorId = doc2,
                TestName = "Complete Blood Count (CBC)",
                Category = "Hematology",
                Status = "In Progress",
                Notes = "Post-operative hemoglobin and WBC check",
                RequestedAt = DateTime.Today
            },
            new LabTest
            {
                PatientId = p3,
                RequestedByDoctorId = doc1,
                TestName = "Malaria Rapid Antigen Test",
                Category = "Microbiology",
                Status = "Completed",
                ResultSummary = "Negative for P. falciparum and P. vivax",
                RequestedAt = DateTime.Today.AddDays(-2),
                CompletedAt = DateTime.Today.AddDays(-1)
            },
            new LabTest
            {
                PatientId = p4,
                RequestedByDoctorId = doc1,
                TestName = "Urinalysis & Blood Grouping",
                Category = "Pathology",
                Status = "Completed",
                ResultSummary = "Normal urinalysis; Blood Group AB+ confirmed",
                RequestedAt = DateTime.Today.AddDays(-1),
                CompletedAt = DateTime.Today
            }
        );
        db.SaveChanges();
    }

    private static void UpdateLegacySampleData(AppDbContext db)
    {
        var changed = false;

        var legacyDoctors = new Dictionary<string, (string Name, string Specialization, string Phone, string Email)>
        {
            ["Dr. Sarah Jenkins"] = ("Dr. Selamawit Tadesse", "Pediatrician", "+251 912 345 678", "s.tadesse@hospital.et"),
            ["Dr. Marcus Chen"] = ("Dr. Dawit Bekele", "General Surgeon", "+251 911 234 567", "d.bekele@hospital.et"),
            ["Dr. Amina Patel"] = ("Dr. Yohannes Alemu", "Cardiologist", "+251 913 456 789", "y.alemu@hospital.et")
        };

        foreach (var doctor in db.Doctors.ToList())
        {
            if (legacyDoctors.TryGetValue(doctor.FullName, out var updated))
            {
                doctor.FullName = updated.Name;
                doctor.Specialization = updated.Specialization;
                doctor.Phone = updated.Phone;
                doctor.Email = updated.Email;
                changed = true;
            }
        }

        var legacyPatients = new Dictionary<string, (string Name, string Phone, string? Email, string Address)>
        {
            ["John Miller"] = ("Mekonnen Desta", "+251 911 450 112", "mekonnen.desta@example.et", "Bole Sub-City, Woreda 03, Addis Ababa"),
            ["Elena Rodriguez"] = ("Meron Girma", "+251 922 781 304", "meron.girma@example.et", "Yeka Sub-City, Woreda 08, Addis Ababa"),
            ["Liam O'Connor"] = ("Bereket Tesfaye", "+251 933 612 890", null, "Kirkos Sub-City, Woreda 05, Addis Ababa"),
            ["Abebe Bikila"] = ("Mekonnen Desta", "+251 911 450 112", "mekonnen.desta@example.et", "Bole Sub-City, Woreda 03, Addis Ababa")
        };

        foreach (var patient in db.Patients.ToList())
        {
            if (legacyPatients.TryGetValue(patient.FullName, out var updated))
            {
                patient.FullName = updated.Name;
                patient.Phone = updated.Phone;
                patient.Email = updated.Email;
                patient.Address = updated.Address;
                changed = true;
            }
        }

        var legacyWard = db.Admissions.FirstOrDefault(a => a.WardRoom == "Ward C - Room 302");
        if (legacyWard is not null)
        {
            legacyWard.WardRoom = "Medical Ward - Bed 12";
            changed = true;
        }

        if (changed)
        {
            db.SaveChanges();
        }
    }

    private static void SeedDepartmentUsers(AppDbContext db, PasswordHasher<User> hasher)
    {
        var departments = db.Departments.ToList();

        int? FindDept(params string[] names)
        {
            foreach (var name in names)
            {
                var match = departments.FirstOrDefault(d => string.Equals(d.Name, name, StringComparison.OrdinalIgnoreCase));
                if (match is not null) return match.Id;
            }
            return null;
        }

        // Department heads
        EnsureUser(db, hasher, "pediatrics", "pediatrics123", "Dr. Selamawit Tadesse", AppRoles.DepartmentHead, FindDept("Pediatrics"));
        EnsureUser(db, hasher, "surgery", "surgery123", "Dr. Dawit Bekele", AppRoles.DepartmentHead, FindDept("Surgery"));
        EnsureUser(db, hasher, "internalmed", "internalmed123", "Dr. Yohannes Alemu", AppRoles.DepartmentHead, FindDept("Internal Medicine", "Cardiology"));
        var obgynId = FindDept("Obstetrics & Gynecology");
        if (obgynId.HasValue)
        {
            EnsureUser(db, hasher, "obgyn", "obgyn123", "Dr. Tigist Haile", AppRoles.DepartmentHead, obgynId);
        }

        // Role-based sample users (one per role) so each role has its own screen.
        EnsureUser(db, hasher, "doctor", "doctor123", "Dr. Yohannes Alemu", AppRoles.Doctor, FindDept("Internal Medicine", "Cardiology"));
        EnsureUser(db, hasher, "nurse", "nurse123", "Sister Almaz Bekele", AppRoles.Nurse, FindDept("Internal Medicine", "Cardiology"));
        EnsureUser(db, hasher, "labtech", "lab123", "Dawit Tesfaye", AppRoles.LabTechnician, FindDept("Laboratory & Diagnostics", "Laboratory"));
        EnsureUser(db, hasher, "reception", "reception123", "Hanna Worku", AppRoles.Receptionist, null);
    }

    private static void NormalizeLegacyRoles(AppDbContext db)
    {
        var users = db.Users.ToList();
        var changed = false;
        foreach (var u in users)
        {
            var normalized = u.Role switch
            {
                "Lab Supervisor" => AppRoles.LabTechnician,
                "Staff" => AppRoles.Receptionist,
                _ => AppRoles.Normalize(u.Role)
            };

            // Rename legacy cardiology head account to internalmed (keep credentials aligned with department)
            if (string.Equals(u.Username, "cardiology", StringComparison.OrdinalIgnoreCase))
            {
                u.Username = "internalmed";
                if (string.IsNullOrWhiteSpace(u.FullName)) u.FullName = "Dr. Yohannes Alemu";
                changed = true;
            }

            if (!string.Equals(u.Role, normalized, StringComparison.Ordinal))
            {
                u.Role = normalized;
                changed = true;
            }
        }

        if (changed) db.SaveChanges();
    }

    private static void EnsureUser(
        AppDbContext db,
        PasswordHasher<User> hasher,
        string username,
        string password,
        string fullName,
        string role,
        int? departmentId)
    {
        var existing = db.Users.FirstOrDefault(u => u.Username == username);
        if (existing is not null)
        {
            if (!existing.DepartmentId.HasValue && departmentId.HasValue)
            {
                existing.DepartmentId = departmentId;
                db.SaveChanges();
            }
            return;
        }

        var user = new User
        {
            Username = username,
            FullName = fullName,
            Role = role,
            DepartmentId = departmentId
        };
        user.PasswordHash = hasher.HashPassword(user, password);
        db.Users.Add(user);
        db.SaveChanges();
    }
}
