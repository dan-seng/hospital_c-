using HospitalMS.Data;
using HospitalMS.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace HospitalMS.Pages.Admissions;

public class IndexModel : PageModel
{
    private readonly AppDbContext _db;
    public IndexModel(AppDbContext db) => _db = db;

    public List<Admission> Admissions { get; set; } = new();

    [BindProperty(SupportsGet = true)]
    public string? Search { get; set; }

    [BindProperty(SupportsGet = true)]
    public string? Status { get; set; }

    public async Task OnGetAsync()
    {
        var query = _db.Admissions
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
                a.WardRoom.ToLower().Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(Status))
        {
            query = query.Where(a => a.Status == Status);
        }

        Admissions = await query
            .OrderByDescending(a => a.AdmissionDate)
            .ToListAsync();
    }

    public async Task<IActionResult> OnPostDischargeAsync(int id)
    {
        var admission = await _db.Admissions.FindAsync(id);
        if (admission is not null)
        {
            admission.Status = "Discharged";
            admission.DischargeDate ??= DateTime.Today;
            await _db.SaveChangesAsync();
            TempData["SuccessMessage"] = "Patient discharged.";
        }
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostDeleteAsync(int id)
    {
        var admission = await _db.Admissions.FindAsync(id);
        if (admission is not null)
        {
            _db.Admissions.Remove(admission);
            await _db.SaveChangesAsync();
            TempData["SuccessMessage"] = "Admission record deleted.";
        }
        return RedirectToPage();
    }
}
