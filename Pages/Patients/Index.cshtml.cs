using HospitalMS.Data;
using HospitalMS.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace HospitalMS.Pages.Patients;

public class IndexModel : PageModel
{
    private readonly AppDbContext _db;
    public IndexModel(AppDbContext db) => _db = db;

    public List<Patient> Patients { get; set; } = new();

    [BindProperty(SupportsGet = true)]
    public string? Search { get; set; }

    public async Task OnGetAsync()
    {
        var query = _db.Patients.AsQueryable();

        if (!string.IsNullOrWhiteSpace(Search))
        {
            var term = Search.Trim().ToLower();
            query = query.Where(p =>
                p.FullName.ToLower().Contains(term) ||
                p.Phone.ToLower().Contains(term));
        }

        Patients = await query.OrderBy(p => p.FullName).ToListAsync();
    }

    public async Task<IActionResult> OnPostDeleteAsync(int id)
    {
        var patient = await _db.Patients
            .Include(p => p.Appointments)
            .Include(p => p.Admissions)
            .Include(p => p.Payments)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (patient is null)
        {
            TempData["ErrorMessage"] = "Patient not found.";
            return RedirectToPage();
        }

        if (patient.Appointments.Any() || patient.Admissions.Any() || patient.Payments.Any())
        {
            TempData["ErrorMessage"] = $"Cannot delete '{patient.FullName}' because they have existing appointments, admissions, or billing records.";
            return RedirectToPage();
        }

        _db.Patients.Remove(patient);
        await _db.SaveChangesAsync();
        TempData["SuccessMessage"] = $"Patient '{patient.FullName}' deleted.";
        return RedirectToPage();
    }
}
