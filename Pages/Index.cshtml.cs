using HospitalMS.Data;
using HospitalMS.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace HospitalMS.Pages;

public class IndexModel : PageModel
{
    private readonly AppDbContext _db;

    public IndexModel(AppDbContext db)
    {
        _db = db;
    }

    public bool IsAdminView { get; set; }
    public bool IsLabView { get; set; }
    public bool IsDoctorView { get; set; }
    public bool IsNurseView { get; set; }
    public bool IsReceptionistView { get; set; }
    public bool IsDepartmentHeadView { get; set; }
    public int? CurrentDepartmentId { get; set; }
    public string CurrentDepartmentName { get; set; } = "";
    public string CurrentRole { get; set; } = "";

    public int PatientCount { get; set; }
    public int DoctorCount { get; set; }
    public int DepartmentCount { get; set; }
    public int ScheduledAppointmentsCount { get; set; }
    public int ActiveAdmissionsCount { get; set; }
    public decimal OutstandingBalance { get; set; }
    public decimal TotalCollected { get; set; }
    public int AppointmentsTodayCount { get; set; }
    public int PendingBillsCount { get; set; }
    public int PaidBillsCount { get; set; }
    public List<Appointment> UpcomingAppointments { get; set; } = new();
    public List<Admission> ActiveAdmissions { get; set; } = new();

    // Admin chart data
    public List<string> DepartmentLabels { get; set; } = new();
    public List<int> DoctorsByDepartment { get; set; } = new();
    public List<int> AppointmentsByDepartment { get; set; } = new();

    // Department chart data
    public List<string> DoctorChartLabels { get; set; } = new();
    public List<int> AppointmentsPerDoctor { get; set; } = new();
    public List<string> AppointmentStatusLabels { get; set; } = new();
    public List<int> AppointmentStatusCounts { get; set; } = new();

    // Lab view data
    public List<LabTest> LabTests { get; set; } = new();
    public int LabTotalCount { get; set; }
    public int LabCompletedCount { get; set; }
    public int LabInProgressCount { get; set; }
    public int LabPendingCount { get; set; }
    public List<string> LabCategoryLabels { get; set; } = new();
    public List<int> LabCategoryCounts { get; set; } = new();
    public List<string> BloodGroupLabels { get; set; } = new();
    public List<int> BloodGroupCounts { get; set; } = new();

    public int CollectionRatePercent => (TotalCollected + OutstandingBalance) > 0
        ? (int)Math.Round(TotalCollected / (TotalCollected + OutstandingBalance) * 100)
        : 0;

    public async Task OnGetAsync()
    {
        var today = DateTime.Today;
        var tomorrow = today.AddDays(1);

        CurrentDepartmentId = User.GetDepartmentId();
        CurrentDepartmentName = User.GetDepartmentName() ?? "";
        CurrentRole = User.GetRole() ?? "";

        if (User.IsAdmin())
        {
            IsAdminView = true;
            await LoadAdminDashboardAsync(today, tomorrow);
            return;
        }

        if (User.IsLabUser())
        {
            IsLabView = true;
            await LoadLabDashboardAsync();
            return;
        }

        if (User.IsDoctor())
        {
            IsDoctorView = true;
            await LoadDoctorDashboardAsync(today, tomorrow);
            return;
        }

        if (User.IsNurse())
        {
            IsNurseView = true;
            await LoadNurseDashboardAsync(today, tomorrow);
            return;
        }

        if (User.IsReceptionist())
        {
            IsReceptionistView = true;
            await LoadReceptionistDashboardAsync(today, tomorrow);
            return;
        }

        if (User.IsDepartmentHead() && CurrentDepartmentId.HasValue)
        {
            IsDepartmentHeadView = true;
            await LoadDepartmentDashboardAsync(CurrentDepartmentId.Value, today, tomorrow);
            return;
        }

        // Fallback: show a safe limited dashboard
        IsReceptionistView = true;
        await LoadReceptionistDashboardAsync(today, tomorrow);
    }

    private async Task LoadAdminDashboardAsync(DateTime today, DateTime tomorrow)
    {
        PatientCount = await _db.Patients.CountAsync();
        DoctorCount = await _db.Doctors.CountAsync();
        DepartmentCount = await _db.Departments.CountAsync();
        ScheduledAppointmentsCount = await _db.Appointments.CountAsync(a => a.Status == "Scheduled");
        ActiveAdmissionsCount = await _db.Admissions.CountAsync(a => a.Status == "Admitted");
        AppointmentsTodayCount = await _db.Appointments.CountAsync(a => a.AppointmentDate >= today && a.AppointmentDate < tomorrow && a.Status == "Scheduled");

        var payments = await _db.Payments.ToListAsync();
        OutstandingBalance = payments.Sum(p => p.Balance);
        TotalCollected = payments.Sum(p => p.AmountPaid);
        PendingBillsCount = payments.Count(p => p.Balance > 0);
        PaidBillsCount = payments.Count(p => p.Balance <= 0 && p.TotalAmount > 0);

        var departmentStats = await _db.Departments
            .OrderBy(d => d.Name)
            .Select(d => new
            {
                d.Name,
                DoctorCount = d.Doctors.Count,
                AppointmentCount = d.Doctors.SelectMany(doc => doc.Appointments).Count()
            })
            .ToListAsync();

        DepartmentLabels = departmentStats.Select(d => d.Name).ToList();
        DoctorsByDepartment = departmentStats.Select(d => d.DoctorCount).ToList();
        AppointmentsByDepartment = departmentStats.Select(d => d.AppointmentCount).ToList();

        UpcomingAppointments = await _db.Appointments
            .Include(a => a.Patient)
            .Include(a => a.Doctor)
            .Where(a => a.Status == "Scheduled" && a.AppointmentDate >= today)
            .OrderBy(a => a.AppointmentDate)
            .Take(5)
            .ToListAsync();

        ActiveAdmissions = await _db.Admissions
            .Include(a => a.Patient)
            .Include(a => a.Doctor)
            .Where(a => a.Status == "Admitted")
            .OrderByDescending(a => a.AdmissionDate)
            .Take(4)
            .ToListAsync();
    }

    private async Task LoadDepartmentDashboardAsync(int departmentId, DateTime today, DateTime tomorrow)
    {
        if (string.IsNullOrWhiteSpace(CurrentDepartmentName))
        {
            CurrentDepartmentName = await _db.Departments
                .Where(d => d.Id == departmentId)
                .Select(d => d.Name)
                .FirstOrDefaultAsync() ?? "Department";
        }

        var deptDoctors = await _db.Doctors
            .Where(d => d.DepartmentId == departmentId)
            .OrderBy(d => d.FullName)
            .ToListAsync();

        var doctorIds = deptDoctors.Select(d => d.Id).ToList();
        DoctorCount = deptDoctors.Count;

        var deptAppointments = await _db.Appointments
            .Include(a => a.Patient)
            .Include(a => a.Doctor)
            .Where(a => doctorIds.Contains(a.DoctorId))
            .ToListAsync();

        var deptAdmissions = await _db.Admissions
            .Include(a => a.Patient)
            .Include(a => a.Doctor)
            .Where(a => a.DoctorId.HasValue && doctorIds.Contains(a.DoctorId.Value))
            .ToListAsync();

        ScheduledAppointmentsCount = deptAppointments.Count(a => a.Status == "Scheduled");
        AppointmentsTodayCount = deptAppointments.Count(a => a.Status == "Scheduled" && a.AppointmentDate >= today && a.AppointmentDate < tomorrow);
        ActiveAdmissionsCount = deptAdmissions.Count(a => a.Status == "Admitted");

        PatientCount = deptAppointments.Select(a => a.PatientId)
            .Union(deptAdmissions.Select(a => a.PatientId))
            .Distinct()
            .Count();

        UpcomingAppointments = deptAppointments
            .Where(a => a.Status == "Scheduled" && a.AppointmentDate >= today)
            .OrderBy(a => a.AppointmentDate)
            .Take(5)
            .ToList();

        ActiveAdmissions = deptAdmissions
            .Where(a => a.Status == "Admitted")
            .OrderByDescending(a => a.AdmissionDate)
            .Take(4)
            .ToList();

        DoctorChartLabels = deptDoctors.Select(d => d.FullName).ToList();
        AppointmentsPerDoctor = deptDoctors
            .Select(d => deptAppointments.Count(a => a.DoctorId == d.Id))
            .ToList();

        var statusGroups = deptAppointments
            .GroupBy(a => a.Status)
            .OrderBy(g => g.Key)
            .ToList();
        AppointmentStatusLabels = statusGroups.Select(g => g.Key).ToList();
        AppointmentStatusCounts = statusGroups.Select(g => g.Count()).ToList();
    }

    private async Task LoadLabDashboardAsync()
    {
        if (string.IsNullOrWhiteSpace(CurrentDepartmentName))
        {
            CurrentDepartmentName = "Laboratory";
        }

        PatientCount = await _db.Patients.CountAsync();

        LabTests = await _db.LabTests
            .Include(l => l.Patient)
            .Include(l => l.RequestedByDoctor)
            .OrderByDescending(l => l.RequestedAt)
            .ThenByDescending(l => l.Id)
            .ToListAsync();

        LabTotalCount = LabTests.Count;
        LabCompletedCount = LabTests.Count(t => t.Status == "Completed");
        LabInProgressCount = LabTests.Count(t => t.Status == "In Progress");
        LabPendingCount = LabTests.Count(t => t.Status == "Pending");

        var categoryGroups = LabTests
            .GroupBy(t => t.Category)
            .OrderBy(g => g.Key)
            .ToList();
        LabCategoryLabels = categoryGroups.Select(g => g.Key).ToList();
        LabCategoryCounts = categoryGroups.Select(g => g.Count()).ToList();

        var bloodGroups = await _db.Patients
            .Where(p => !string.IsNullOrWhiteSpace(p.BloodGroup))
            .GroupBy(p => p.BloodGroup!)
            .Select(g => new { Group = g.Key, Count = g.Count() })
            .OrderBy(g => g.Group)
            .ToListAsync();

        BloodGroupLabels = bloodGroups.Select(b => b.Group).ToList();
        BloodGroupCounts = bloodGroups.Select(b => b.Count).ToList();
    }

    private async Task LoadDoctorDashboardAsync(DateTime today, DateTime tomorrow)
    {
        if (string.IsNullOrWhiteSpace(CurrentDepartmentName))
            CurrentDepartmentName = "Clinical";

        var doctor = await ResolveCurrentDoctorAsync();
        var doctorId = doctor?.Id;

        var apptQuery = _db.Appointments
            .Include(a => a.Patient)
            .Include(a => a.Doctor)
            .AsQueryable();
        var admissionQuery = _db.Admissions
            .Include(a => a.Patient)
            .Include(a => a.Doctor)
            .AsQueryable();

        if (doctorId.HasValue)
        {
            apptQuery = apptQuery.Where(a => a.DoctorId == doctorId.Value);
            admissionQuery = admissionQuery.Where(a => a.DoctorId == doctorId.Value);
        }
        else if (CurrentDepartmentId.HasValue)
        {
            apptQuery = apptQuery.Where(a => a.Doctor != null && a.Doctor.DepartmentId == CurrentDepartmentId.Value);
            admissionQuery = admissionQuery.Where(a => a.Doctor != null && a.Doctor.DepartmentId == CurrentDepartmentId.Value);
        }

        var appts = await apptQuery.ToListAsync();
        var admissions = await admissionQuery.ToListAsync();

        AppointmentsTodayCount = appts.Count(a => a.Status == "Scheduled" && a.AppointmentDate >= today && a.AppointmentDate < tomorrow);
        ScheduledAppointmentsCount = appts.Count(a => a.Status == "Scheduled");
        ActiveAdmissionsCount = admissions.Count(a => a.Status == "Admitted");
        PatientCount = appts.Select(a => a.PatientId).Union(admissions.Select(a => a.PatientId)).Distinct().Count();

        UpcomingAppointments = appts
            .Where(a => a.Status == "Scheduled" && a.AppointmentDate >= today)
            .OrderBy(a => a.AppointmentDate)
            .Take(6)
            .ToList();

        ActiveAdmissions = admissions
            .Where(a => a.Status == "Admitted")
            .OrderByDescending(a => a.AdmissionDate)
            .Take(5)
            .ToList();

        // Lab tests for doctor's patients (read-only visibility)
        var patientIds = appts.Select(a => a.PatientId).Union(admissions.Select(a => a.PatientId)).Distinct().ToList();
        LabTests = await _db.LabTests
            .Include(l => l.Patient)
            .Include(l => l.RequestedByDoctor)
            .Where(l => (doctorId.HasValue && l.RequestedByDoctorId == doctorId.Value) || patientIds.Contains(l.PatientId))
            .OrderByDescending(l => l.RequestedAt)
            .Take(8)
            .ToListAsync();
        LabTotalCount = LabTests.Count;
        LabPendingCount = LabTests.Count(t => t.Status == "Pending");
        LabInProgressCount = LabTests.Count(t => t.Status == "In Progress");
        LabCompletedCount = LabTests.Count(t => t.Status == "Completed");
    }

    private async Task LoadNurseDashboardAsync(DateTime today, DateTime tomorrow)
    {
        if (string.IsNullOrWhiteSpace(CurrentDepartmentName))
            CurrentDepartmentName = "Ward";

        var deptId = CurrentDepartmentId;
        var apptQuery = _db.Appointments.Include(a => a.Patient).Include(a => a.Doctor).AsQueryable();
        var admissionQuery = _db.Admissions.Include(a => a.Patient).Include(a => a.Doctor).AsQueryable();

        if (deptId.HasValue)
        {
            apptQuery = apptQuery.Where(a => a.Doctor != null && a.Doctor.DepartmentId == deptId.Value);
            admissionQuery = admissionQuery.Where(a => a.Doctor != null && a.Doctor.DepartmentId == deptId.Value);
        }

        var appts = await apptQuery.ToListAsync();
        var admissions = await admissionQuery.ToListAsync();

        ActiveAdmissionsCount = admissions.Count(a => a.Status == "Admitted");
        ScheduledAppointmentsCount = appts.Count(a => a.Status == "Scheduled");
        AppointmentsTodayCount = appts.Count(a => a.Status == "Scheduled" && a.AppointmentDate >= today && a.AppointmentDate < tomorrow);
        PatientCount = appts.Select(a => a.PatientId).Union(admissions.Select(a => a.PatientId)).Distinct().Count();

        UpcomingAppointments = appts
            .Where(a => a.Status == "Scheduled" && a.AppointmentDate >= today)
            .OrderBy(a => a.AppointmentDate)
            .Take(6)
            .ToList();

        ActiveAdmissions = admissions
            .Where(a => a.Status == "Admitted")
            .OrderByDescending(a => a.AdmissionDate)
            .Take(8)
            .ToList();
    }

    private async Task LoadReceptionistDashboardAsync(DateTime today, DateTime tomorrow)
    {
        CurrentDepartmentName = string.IsNullOrWhiteSpace(CurrentDepartmentName) ? "Front Desk" : CurrentDepartmentName;

        PatientCount = await _db.Patients.CountAsync();
        ScheduledAppointmentsCount = await _db.Appointments.CountAsync(a => a.Status == "Scheduled");
        AppointmentsTodayCount = await _db.Appointments.CountAsync(a => a.AppointmentDate >= today && a.AppointmentDate < tomorrow && a.Status == "Scheduled");
        ActiveAdmissionsCount = await _db.Admissions.CountAsync(a => a.Status == "Admitted");

        var payments = await _db.Payments.ToListAsync();
        OutstandingBalance = payments.Sum(p => p.Balance);
        TotalCollected = payments.Sum(p => p.AmountPaid);
        PendingBillsCount = payments.Count(p => p.Balance > 0);
        PaidBillsCount = payments.Count(p => p.Balance <= 0 && p.TotalAmount > 0);

        UpcomingAppointments = await _db.Appointments
            .Include(a => a.Patient)
            .Include(a => a.Doctor)
            .Where(a => a.Status == "Scheduled" && a.AppointmentDate >= today)
            .OrderBy(a => a.AppointmentDate)
            .Take(6)
            .ToListAsync();

        ActiveAdmissions = await _db.Admissions
            .Include(a => a.Patient)
            .Include(a => a.Doctor)
            .Where(a => a.Status == "Admitted")
            .OrderByDescending(a => a.AdmissionDate)
            .Take(5)
            .ToListAsync();
    }

    private async Task<Doctor?> ResolveCurrentDoctorAsync()
    {
        // Best-effort mapping: match logged-in user's full name to a Doctor record.
        var name = User.FindFirst(System.Security.Claims.ClaimTypes.GivenName)?.Value;
        if (string.IsNullOrWhiteSpace(name)) return null;

        var doctor = await _db.Doctors.FirstOrDefaultAsync(d => d.FullName.ToLower() == name.ToLower());
        if (doctor != null) return doctor;

        // fallback: contains match within department
        if (CurrentDepartmentId.HasValue)
        {
            return await _db.Doctors
                .Where(d => d.DepartmentId == CurrentDepartmentId.Value && d.FullName.ToLower().Contains(name.ToLower()))
                .FirstOrDefaultAsync();
        }

        return null;
    }
}
