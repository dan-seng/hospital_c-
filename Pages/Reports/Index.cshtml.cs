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
        Patients = await _db.Patients.OrderBy(p => p.FullName).ToListAsync();
        Appointments = await _db.Appointments
            .Include(a => a.Patient)
            .Include(a => a.Doctor)
            .OrderByDescending(a => a.AppointmentDate)
            .ToListAsync();
        Admissions = await _db.Admissions
            .Include(a => a.Patient)
            .OrderByDescending(a => a.AdmissionDate)
            .ToListAsync();
        Payments = await _db.Payments
            .Include(p => p.Patient)
            .OrderByDescending(p => p.PaymentDate)
            .ToListAsync();

        TotalBilled = Payments.Sum(p => p.TotalAmount);
        TotalPaid = Payments.Sum(p => p.AmountPaid);
        TotalOutstanding = Payments.Sum(p => p.Balance);
    }
}
