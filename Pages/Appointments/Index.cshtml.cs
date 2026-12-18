using HospitalMS.Data;
using HospitalMS.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace HospitalMS.Pages.Appointments;

public class IndexModel : PageModel
{
    private readonly AppDbContext _db;
    public IndexModel(AppDbContext db) => _db = db;

    public List<Appointment> Appointments { get; set; } = new();

    [BindProperty(SupportsGet = true)]
    public string? Search { get; set; }

    [BindProperty(SupportsGet = true)]
    public string? Status { get; set; }

    public async Task OnGetAsync()
    {
        var query = _db.Appointments
            .Include(a => a.Patient)
            .Include(a => a.Doctor)
            .AsQueryable();

        var deptId = User.GetDepartmentId();
        if (!User.IsAdmin() && deptId.HasValue)
        {
            query = query.Where(a => a.Doctor != null && a.Doctor.DepartmentId == deptId.Value);
        }

        if (!string.IsNullOrWhiteSpace(Search))
        {
            var term = Search.Trim().ToLower();
            query = query.Where(a =>
                a.Patient!.FullName.ToLower().Contains(term) ||
                a.Doctor!.FullName.ToLower().Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(Status))
        {
            query = query.Where(a => a.Status == Status);
        }

        Appointments = await query
            .OrderByDescending(a => a.AppointmentDate)
            .ToListAsync();
    }

    public async Task<IActionResult> OnPostCancelAsync(int id)
    {
        var appt = await _db.Appointments.FindAsync(id);
        if (appt is not null)
        {
            appt.Status = "Cancelled";
            await _db.SaveChangesAsync();
            TempData["SuccessMessage"] = "Appointment cancelled.";
        }
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostDeleteAsync(int id)
    {
        var appt = await _db.Appointments.FindAsync(id);
        if (appt is not null)
        {
            _db.Appointments.Remove(appt);
            await _db.SaveChangesAsync();
            TempData["SuccessMessage"] = "Appointment deleted.";
        }
        return RedirectToPage();
    }
}
