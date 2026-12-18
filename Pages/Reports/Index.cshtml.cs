using HospitalMS.Data;
using HospitalMS.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace HospitalMS.Pages.Reports;

public class IndexModel : PageModel
{
    private readonly AppDbContext _db;
    public IndexModel(AppDbContext db) => _db = db;

    public List<Patient> Patients { get; set; } = new();
    public List<Appointment> Appointments { get; set; } = new();
    public List<Admission> Admissions { get; set; } = new();
    public List<Payment> Payments { get; set; } = new();

    public decimal TotalBilled { get; set; }
    public decimal TotalPaid { get; set; }
    public decimal TotalOutstanding { get; set; }

    public async Task OnGetAsync()
    {
        var isAdmin = User.IsInRole(HospitalMS.Models.AppRoles.Admin);
        var isLab = User.IsLabUser();
        var deptId = User.GetDepartmentId();

        var patientsQ = _db.Patients.AsQueryable();
        var apptsQ = _db.Appointments.Include(a => a.Patient).Include(a => a.Doctor).AsQueryable();
        var admissionsQ = _db.Admissions.Include(a => a.Patient).Include(a => a.Doctor).AsQueryable();
        var paymentsQ = _db.Payments.Include(p => p.Patient).AsQueryable();

        if (!isAdmin && deptId.HasValue)
        {
            // Department head: scope to their department
            apptsQ = apptsQ.Where(a => a.Doctor != null && a.Doctor.DepartmentId == deptId.Value);
            admissionsQ = admissionsQ.Where(a => a.Doctor != null && a.Doctor.DepartmentId == deptId.Value);
            var patientIds = apptsQ.Select(a => a.PatientId).Union(admissionsQ.Select(a => a.PatientId));
            patientsQ = patientsQ.Where(p => patientIds.Contains(p.Id));
            // payments are org-wide finance; hide from dept heads by emptying unless admin
            paymentsQ = paymentsQ.Where(p => false);
        }

        if (isLab && !isAdmin)
        {
            // Lab users see lab-relevant patient counts and lab report context only; keep finance hidden.
            paymentsQ = _db.Payments.Include(p => p.Patient).Where(p => false);
        }

        Patients = await patientsQ.OrderBy(p => p.FullName).ToListAsync();
        Appointments = await apptsQ.OrderByDescending(a => a.AppointmentDate).ToListAsync();
        Admissions = await admissionsQ.OrderByDescending(a => a.AdmissionDate).ToListAsync();
        Payments = await paymentsQ.OrderByDescending(p => p.PaymentDate).ToListAsync();

        TotalBilled = Payments.Sum(p => p.TotalAmount);
        TotalPaid = Payments.Sum(p => p.AmountPaid);
        TotalOutstanding = Payments.Sum(p => p.Balance);
    }
}
